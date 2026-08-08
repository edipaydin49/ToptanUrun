// =============================================================================
// DOSYA   : SatinAlmaFaturaKalemleriTable.cs
// KATMAN  : ToptanSatisTakip.UI.Win / UserControls / UserControl / SatinAlmaFaturaEditFormTable
// AMAÇ    : SatinAlmaFaturaEditForm içine gömülen kalem alt tablosu (BaseTablo
//           türevi). Satıştaki SatisFaturaKalemleriTable'dan farkı: KdvSekli
//           satırda değil, faturanın başlığında tutulur (SatinAlmaFaturaKalemleri
//           entity'sinde KdvSekli alanı yok) — bu yüzden her hesaplamada
//           OwnerForm'dan güncel KdvSekli sorulur. Ayrıca satır indirimi yoktur.
//           Stok seçilince birim fiyat ALIŞ fiyatından (Stok.AlisFiyati) doldurulur.
// =============================================================================

using DevExpress.XtraGrid.Views.Base;
using System.Linq;
using System.Windows.Forms;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.SatinAlmaFaturaForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.UserControls.UserControl.Base;

namespace ToptanSatisTakip.UI.Win.UserControls.UserControl.SatinAlmaFaturaEditFormTable
{
    public partial class SatinAlmaFaturaKalemleriTable : BaseTablo
    {
        private bool _hesaplaniyor;

        public SatinAlmaFaturaKalemleriTable()
        {
            InitializeComponent();

            Bll = new SatinAlmaFaturaKalemleriBll();
            Tablo = tablo;
            EventsLoad();

            colStokAdi.Sec(tablo, insUptNavigator.Navigator, repositoryStok, colStokId);
        }

        protected internal override void Listele()
        {
            tablo.GridControl.DataSource = ((SatinAlmaFaturaKalemleriBll)Bll)
                .List(x => x.SatinAlmaFaturaId == OwnerForm.id)
                .ToBindingList<SatinAlmaFaturaKalemleriS>();

            ((SatinAlmaFaturaEditForm)OwnerForm).ToplamlariGuncelle();
        }

        protected override void HareketEkle()
        {
            var source = tablo.DataController.ListSource;
            var row = new SatinAlmaFaturaKalemleriS
            {
                SatinAlmaFaturaId = OwnerForm.id,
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
            if (Messages.SilMesaj("Satın Alma Fatura Kalemi") != DialogResult.Yes) return;

            Tablo.GetRow<SatinAlmaFaturaKalemleriS>().Delete = true;
            Tablo.RefleshDataSource();
            ButtonEnabledDurumu(true);
            ((SatinAlmaFaturaEditForm)OwnerForm).ToplamlariGuncelle();
        }

        protected override void Tablo_CellValueChanged(object sender, CellValueChangedEventArgs e)
        {
            base.Tablo_CellValueChanged(sender, e);

            if (_hesaplaniyor) return;
            var satir = tablo.GetRow<SatinAlmaFaturaKalemleriS>();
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
                        // Satın alma kalemi — satış fiyatı değil ALIŞ fiyatı esas alınır
                        satir.BirimFiyat = stok.AlisFiyati;
                        satir.KdvOrani = stok.KdvOrani;
                        tablo.SetRowCellValue(tablo.FocusedRowHandle, colBirimAdi, stok.BirimAdi);
                        tablo.SetRowCellValue(tablo.FocusedRowHandle, colBirimFiyat, stok.AlisFiyati);
                        tablo.SetRowCellValue(tablo.FocusedRowHandle, colKdvOrani, stok.KdvOrani);
                    }
                }

                SatirHesapla(satir, ((SatinAlmaFaturaEditForm)OwnerForm).FaturaKdvSekli());
                tablo.SetRowCellValue(tablo.FocusedRowHandle, colSatirToplami, satir.SatirToplami);
            }
            finally
            {
                _hesaplaniyor = false;
            }

            ((SatinAlmaFaturaEditForm)OwnerForm).ToplamlariGuncelle();
        }

        /// <summary>
        /// Satır KDV tutarını ve satır toplamını hesaplar. KdvSekli fatura
        /// başlığından gelir (satırda tutulmaz) — Haric ise girilen fiyata KDV
        /// eklenir, Dahil ise girilen fiyattan KDV geri hesaplanır.
        /// </summary>
        private static void SatirHesapla(SatinAlmaFaturaKalemleriS satir, KdvSekli kdvSekli)
        {
            var brutTutar = satir.Miktar * satir.BirimFiyat;

            if (kdvSekli == KdvSekli.Haric)
            {
                satir.KdvTutari = brutTutar * satir.KdvOrani / 100m;
                satir.SatirToplami = brutTutar + satir.KdvTutari;
            }
            else
            {
                satir.SatirToplami = brutTutar;
                var kdvHaric = brutTutar / (1 + satir.KdvOrani / 100m);
                satir.KdvTutari = brutTutar - kdvHaric;
            }
        }

        public decimal KdvHaricTutarToplam()
            => tablo.DataController.ListSource.Cast<SatinAlmaFaturaKalemleriS>().Where(x => !x.Delete).Sum(x => x.SatirToplami - x.KdvTutari);

        public decimal KdvTutariToplam()
            => tablo.DataController.ListSource.Cast<SatinAlmaFaturaKalemleriS>().Where(x => !x.Delete).Sum(x => x.KdvTutari);

        public decimal GenelToplam()
            => tablo.DataController.ListSource.Cast<SatinAlmaFaturaKalemleriS>().Where(x => !x.Delete).Sum(x => x.SatirToplami);
    }
}
