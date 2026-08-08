// =============================================================================
// DOSYA   : RolYetkileriTable.cs
// KATMAN  : ToptanSatisTakip.UI.Win / UserControls / UserControl / GenelEditFormTable
// AMAÇ    : RolEditForm içine gömülen yetki matrisi alt tablosu (BaseTablo türevi).
//           Her satır: bir KartTuru + Görebilir/Ekleyebilir/Değiştirebilir/
//           Silebilir (0/1, rapor türleri için 2=sabit) yetki kombinasyonu.
//           "Hareket Ekle" popup'ı (RolYetkiKartlariListForm) henüz eklenmemiş
//           KartTuru değerlerini listeler, çoklu seçime izin verir.
// =============================================================================

using DevExpress.XtraBars;
using System;
using System.Linq;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.RolForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;
using ToptanSatisTakip.UI.Win.UserControls.UserControl.Base;

namespace ToptanSatisTakip.UI.Win.UserControls.UserControl.GenelEditFormTable
{
    public partial class RolYetkileriTable : BaseTablo
    {
        public RolYetkileriTable()
        {
            InitializeComponent();

            Bll = new RolYetkileriBll();
            Tablo = tablo;
            EventsLoad();
            ShowItems = new BarItem[] { btnTumunuSec, btnTumSecimleriKaldir };
        }

        protected internal override void Listele()
        {
            tablo.GridControl.DataSource = ((RolYetkileriBll)Bll)
                .List(x => x.RolId == OwnerForm.id)
                .ToBindingList<RolYetkileriL>();
        }

        protected override void HareketEkle()
        {
            byte CheckBoxValue(KartTuru kartTuru)
            {
                switch (kartTuru)
                {
                    case KartTuru.StokDurumRaporu:
                    case KartTuru.StokHareketRaporu:
                    case KartTuru.SatisRaporu:
                    case KartTuru.SatinAlmaRaporu:
                    case KartTuru.CariHesapRaporu:
                    case KartTuru.YaslandirmaRaporu:
                    case KartTuru.TahsilatRaporu:
                    case KartTuru.KarZararRaporu:
                    case KartTuru.DepoBazliStokRaporu:
                    case KartTuru.PlasiyerSatisRaporu:
                    case KartTuru.FaturaIcmalRaporu:
                    case KartTuru.KullaniciTanimliRapor:
                    case KartTuru.RaporTasarim:
                        return 2;
                    default:
                        return 0;
                }
            }

            var source = tablo.DataController.ListSource;
            ListeDisiTutulacakKayitlar = source.Cast<RolYetkileriL>().Where(x => !x.Delete).Select(x => (long)x.KartTuru).ToList();

            var entities = ShowListForms<RolYetkiKartlariListForm>.ShowDialogListForm(ListeDisiTutulacakKayitlar, true);
            if (entities == null) return;

            foreach (RolYetki entity in entities)
            {
                var row = new RolYetkileriL
                {
                    RolId = OwnerForm.id,
                    KartTuru = entity.KartTuru,
                    KartTuruAdi = entity.KartTuru.ToName(),
                    Ekleyebilir = CheckBoxValue(entity.KartTuru),
                    Degistirebilir = CheckBoxValue(entity.KartTuru),
                    Silebilir = CheckBoxValue(entity.KartTuru),
                    Insert = true
                };
                source.Add(row);
            }
            tablo.Focus();
            tablo.RefleshDataSource();
            tablo.FocusedRowHandle = tablo.DataRowCount - 1;
            ButtonEnabledDurumu(true);
        }

        protected override void RowCellAllowEdit()
        {
            if (tablo.DataRowCount == 0) return;
            var entity = tablo.GetRow<RolYetkileriL>();
            if (entity == null) return;

            colEkleyebilir.OptionsColumn.AllowEdit = entity.Ekleyebilir != 2;
            colDegistirebilir.OptionsColumn.AllowEdit = entity.Degistirebilir != 2;
            colSilebilir.OptionsColumn.AllowEdit = entity.Silebilir != 2;
        }

        protected override void TumunuSec()
        {
            var source = tablo.DataController.ListSource.Cast<RolYetkileriL>().ToList();

            for (int i = 0; i < source.Count; i++)
            {
                if (tablo.FocusedColumn == colGorebilir && source[i].Gorebilir == 0)
                    source[i].Gorebilir = 1;

                else if (tablo.FocusedColumn == colEkleyebilir && source[i].Ekleyebilir == 0)
                    source[i].Ekleyebilir = 1;

                else if (tablo.FocusedColumn == colDegistirebilir && source[i].Degistirebilir == 0)
                    source[i].Degistirebilir = 1;

                else if (tablo.FocusedColumn == colSilebilir && source[i].Silebilir == 0)
                    source[i].Silebilir = 1;

                else if (tablo.FocusedColumn == colKartTuruAdi)
                {
                    if (source[i].Gorebilir == 0)
                        source[i].Gorebilir = 1;

                    if (source[i].Ekleyebilir == 0)
                        source[i].Ekleyebilir = 1;

                    if (source[i].Degistirebilir == 0)
                        source[i].Degistirebilir = 1;

                    if (source[i].Silebilir == 0)
                        source[i].Silebilir = 1;
                }

                if (!source[i].Insert)
                    source[i].Update = true;

                tablo.RefreshRow(i);
            }
            ButtonEnabledDurumu(true);
        }

        protected override void TumSecimleriKaldir()
        {
            var source = tablo.DataController.ListSource.Cast<RolYetkileriL>().ToList();

            for (int i = 0; i < source.Count; i++)
            {
                if (tablo.FocusedColumn == colGorebilir && source[i].Gorebilir == 1)
                    source[i].Gorebilir = 0;

                else if (tablo.FocusedColumn == colEkleyebilir && source[i].Ekleyebilir == 1)
                    source[i].Ekleyebilir = 0;

                else if (tablo.FocusedColumn == colDegistirebilir && source[i].Degistirebilir == 1)
                    source[i].Degistirebilir = 0;

                else if (tablo.FocusedColumn == colSilebilir && source[i].Silebilir == 1)
                    source[i].Silebilir = 0;

                else if (tablo.FocusedColumn == colKartTuruAdi)
                {
                    if (source[i].Gorebilir == 1)
                        source[i].Gorebilir = 0;

                    if (source[i].Ekleyebilir == 1)
                        source[i].Ekleyebilir = 0;

                    if (source[i].Degistirebilir == 1)
                        source[i].Degistirebilir = 0;

                    if (source[i].Silebilir == 1)
                        source[i].Silebilir = 0;
                }

                if (!source[i].Insert)
                    source[i].Update = true;

                tablo.RefreshRow(i);
            }
            ButtonEnabledDurumu(true);
        }

        protected override void CheckEdit_CheckedChanged(object sender, EventArgs e)
        {
            insUptNavigator.Navigator.Buttons.DoClick(insUptNavigator.Navigator.Buttons.EndEdit);
        }
    }
}
