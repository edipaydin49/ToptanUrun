// =============================================================================
// DOSYA   : KullaniciYetkileriTable.cs
// KATMAN  : ToptanSatisTakip.UI.Win / UserControls / UserControl / GenelEditFormTable
// AMAÇ    : KullaniciEditForm içine gömülen KİŞİYE ÖZEL yetki matrisi alt
//           tablosu (BaseTablo türevi) — RolYetkileriTable ile birebir aynı
//           desen, sadece RolId yerine KullaniciId kullanır. Burada bir
//           kullanıcı için hangi KartTuru satırı varsa, o kullanıcının Rol'ü
//           ne olursa olsun bu satır geçerli olur (bkz. GeneralFunctions.
//           YetkiKontrolu). "Hareket Ekle" popup'ı RolYetkiKartlariListForm'u
//           (KartTuru enum'unun genel amaçlı, Rol'e özgü olmayan seçici
//           listesini) doğrudan yeniden kullanır — kod tekrarına gerek yok.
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
    public partial class KullaniciYetkileriTable : BaseTablo
    {
        public KullaniciYetkileriTable()
        {
            InitializeComponent();

            Bll = new KullaniciYetkileriBll();
            Tablo = tablo;
            EventsLoad();
            ShowItems = new BarItem[] { btnTumunuSec, btnTumSecimleriKaldir };
        }

        protected internal override void Listele()
        {
            tablo.GridControl.DataSource = ((KullaniciYetkileriBll)Bll)
                .List(x => x.KullaniciId == OwnerForm.id)
                .ToBindingList<KullaniciYetkileriL>();
        }

        protected override void HareketEkle()
        {
            var source = tablo.DataController.ListSource;
            ListeDisiTutulacakKayitlar = source.Cast<KullaniciYetkileriL>().Where(x => !x.Delete).Select(x => (long)x.KartTuru).ToList();

            var entities = ShowListForms<RolYetkiKartlariListForm>.ShowDialogListForm(ListeDisiTutulacakKayitlar, true);
            if (entities == null) return;

            foreach (RolYetki entity in entities)
            {
                var row = new KullaniciYetkileriL
                {
                    KullaniciId = OwnerForm.id,
                    KartTuru = entity.KartTuru,
                    KartTuruAdi = entity.KartTuru.ToName(),
                    Insert = true
                };
                source.Add(row);
            }
            tablo.Focus();
            tablo.RefleshDataSource();
            tablo.FocusedRowHandle = tablo.DataRowCount - 1;
            ButtonEnabledDurumu(true);
        }

        protected override void TumunuSec()
        {
            var source = tablo.DataController.ListSource.Cast<KullaniciYetkileriL>().ToList();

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
            var source = tablo.DataController.ListSource.Cast<KullaniciYetkileriL>().ToList();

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
