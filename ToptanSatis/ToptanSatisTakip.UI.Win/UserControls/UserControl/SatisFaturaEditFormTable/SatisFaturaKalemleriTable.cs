// =============================================================================
// DOSYA   : SatisFaturaKalemleriTable.cs
// KATMAN  : ToptanSatisTakip.UI.Win / UserControls / UserControl / SatisFaturaEditFormTable
// AMAÇ    : SatisFaturaEditForm içine gömülen kalem alt tablosu (BaseTablo
//           türevi). SiparisKalemleriTable ile aynı desende ("Hareket Ekle"
//           boş satır ekler, Stok F4 ile seçilir), farkı: KDV Dahil/Hariç
//           ayrımı satır bazında KdvHaricTutar/KdvTutari alanlarına ayrıştırılır
//           (SiparisKalemleri'nde tek bir SatirToplami yeterliydi, faturada
//           muhasebe fişi için KDV tutarının ayrı tutulması gerekir).
// =============================================================================

using DevExpress.XtraGrid.Views.Base;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.SatisFaturaForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.UserControls.UserControl.Base;

namespace ToptanSatisTakip.UI.Win.UserControls.UserControl.SatisFaturaEditFormTable
{
    public partial class SatisFaturaKalemleriTable : BaseTablo
    {
        private bool _hesaplaniyor;

        public SatisFaturaKalemleriTable()
        {
            InitializeComponent();

            Bll = new SatisFaturaKalemleriiBll();
            Tablo = tablo;
            EventsLoad();

            colStokAdi.Sec(tablo, insUptNavigator.Navigator, repositoryStok, colStokId);
        }

        protected internal override void Listele()
        {
            tablo.GridControl.DataSource = ((SatisFaturaKalemleriiBll)Bll)
                .List(x => x.FaturaId == OwnerForm.id)
                .ToBindingList<SatisFaturaKalemleriS>();

            ((SatisFaturaEditForm)OwnerForm).ToplamlariGuncelle();
        }

        protected override void HareketEkle()
        {
            var source = tablo.DataController.ListSource;
            var row = new SatisFaturaKalemleriS
            {
                FaturaId = OwnerForm.id,
                KdvSekli = ((SatisFaturaEditForm)OwnerForm).FaturaKdvSekli(),
                Insert = true
            };
            source.Add(row);

            tablo.Focus();
            tablo.RefleshDataSource();
            tablo.FocusedRowHandle = tablo.DataRowCount - 1;
            tablo.FocusedColumn = colStokAdi;
            ButtonEnabledDurumu(true);
        }

        protected override void HareketSil()
        {
            if (Tablo.DataRowCount == 0) return;
            if (Messages.SilMesaj("Fatura Kalemi") != DialogResult.Yes) return;

            Tablo.GetRow<SatisFaturaKalemleriS>().Delete = true;
            Tablo.RefleshDataSource();
            ButtonEnabledDurumu(true);
            ((SatisFaturaEditForm)OwnerForm).ToplamlariGuncelle();
        }

        protected override void Tablo_CellValueChanged(object sender, CellValueChangedEventArgs e)
        {
            base.Tablo_CellValueChanged(sender, e);

            if (_hesaplaniyor) return;
            var satir = tablo.GetRow<SatisFaturaKalemleriS>();
            if (satir == null) return;

            _hesaplaniyor = true;
            try
            {
                if (e.Column == colStokId && satir.StokId > 0)
                {
                    var stok = new StokBll().Single(FilterFunctions.Filter<Stok>(satir.StokId)) as StokS;
                    if (stok != null)
                    {
                        satir.BirimId = stok.BirimId;
                        satir.BirimFiyat = stok.SatisFiyati;
                        satir.KdvOrani = stok.KdvOrani;
                        tablo.SetRowCellValue(tablo.FocusedRowHandle, colBirimAdi, stok.BirimAdi);
                        tablo.SetRowCellValue(tablo.FocusedRowHandle, colBirimFiyat, stok.SatisFiyati);
                        tablo.SetRowCellValue(tablo.FocusedRowHandle, colKdvOrani, stok.KdvOrani);
                    }
                }

                SatirHesapla(satir);
                tablo.SetRowCellValue(tablo.FocusedRowHandle, colSatirToplami, satir.SatirToplami);
            }
            finally
            {
                _hesaplaniyor = false;
            }

            ((SatisFaturaEditForm)OwnerForm).ToplamlariGuncelle();
        }

        /// <summary>
        /// Satır net (KDV hariç) tutarını, KDV tutarını ve satır toplamını hesaplar.
        /// KdvSekli.Haric ise girilen fiyat KDV hariçtir, KDV üzerine eklenir.
        /// KdvSekli.Dahil ise girilen fiyata KDV zaten dahildir, net tutar geri hesaplanır.
        /// </summary>
        private static void SatirHesapla(SatisFaturaKalemleriS satir)
        {
            var brutTutar = satir.Miktar * satir.BirimFiyat;
            var net = brutTutar * (1 - satir.IndirimOrani / 100m);
            satir.IndirimTutari = brutTutar * satir.IndirimOrani / 100m;

            if (satir.KdvSekli == KdvSekli.Haric)
            {
                satir.KdvHaricTutar = net;
                satir.KdvTutari = net * satir.KdvOrani / 100m;
                satir.SatirToplami = satir.KdvHaricTutar + satir.KdvTutari;
            }
            else
            {
                satir.SatirToplami = net;
                satir.KdvHaricTutar = net / (1 + satir.KdvOrani / 100m);
                satir.KdvTutari = net - satir.KdvHaricTutar;
            }
        }

        /// <summary>
        /// Kâr marjı erken uyarısı — bkz. SiparisKalemleriTable.
        /// KarMarjiUyarisiOnaylandiMi (birebir aynı desen).
        /// </summary>
        public bool KarMarjiUyarisiOnaylandiMi()
        {
            var satirlar = tablo.DataController.ListSource
                .Cast<SatisFaturaKalemleriS>()
                .Where(x => !x.Delete && x.StokId > 0)
                .ToList();
            if (satirlar.Count == 0) return true;

            var stokBll = new StokBll();
            var altindaSatilanlar = new List<string>();

            foreach (var satir in satirlar)
            {
                var stok = stokBll.Single(FilterFunctions.Filter<Stok>(satir.StokId)) as StokS;
                if (stok == null || stok.AlisFiyati <= 0) continue;
                if (satir.BirimFiyat < stok.AlisFiyati)
                    altindaSatilanlar.Add(string.Format("{0} (Maliyet: {1:n2}, Satış: {2:n2})",
                        stok.StokAdi, stok.AlisFiyati, satir.BirimFiyat));
            }

            if (altindaSatilanlar.Count == 0) return true;

            return Messages.KarMarjiAltindaSatisMesaj(string.Join("\n", altindaSatilanlar)) == DialogResult.Yes;
        }

        public decimal AraToplam()
            => tablo.DataController.ListSource.Cast<SatisFaturaKalemleriS>().Where(x => !x.Delete).Sum(x => x.Miktar * x.BirimFiyat);

        public decimal IndirimTutariToplam()
            => tablo.DataController.ListSource.Cast<SatisFaturaKalemleriS>().Where(x => !x.Delete).Sum(x => x.IndirimTutari);

        public decimal KdvHaricTutarToplam()
            => tablo.DataController.ListSource.Cast<SatisFaturaKalemleriS>().Where(x => !x.Delete).Sum(x => x.KdvHaricTutar);

        public decimal KdvTutariToplam()
            => tablo.DataController.ListSource.Cast<SatisFaturaKalemleriS>().Where(x => !x.Delete).Sum(x => x.KdvTutari);

        public decimal GenelToplam()
            => tablo.DataController.ListSource.Cast<SatisFaturaKalemleriS>().Where(x => !x.Delete).Sum(x => x.SatirToplami);
    }
}
