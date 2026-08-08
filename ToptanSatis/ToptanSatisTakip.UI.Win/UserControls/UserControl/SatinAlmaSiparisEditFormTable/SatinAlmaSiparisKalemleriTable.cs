// =============================================================================
// DOSYA   : SatinAlmaSiparisKalemleriTable.cs
// KATMAN  : ToptanSatisTakip.UI.Win / UserControls / UserControl / SatinAlmaSiparisEditFormTable
// AMAÇ    : SatinAlmaSiparisEditForm içine gömülen kalem alt tablosu
//           (BaseTablo türevi). "Hareket Ekle" boş yeni satır ekler;
//           kullanıcı satırdaki Stok kolonunda F4 ile
//           (SelectRepositoryFunctions.Sec) ürün seçer. Stok seçilince
//           Birim ve Birim Fiyat (Stok.AlisFiyati — satış tarafındaki
//           SiparisKalemleriTable'ın aksine burada SATIŞ değil ALIŞ fiyatı
//           esas alınır) otomatik doldurulur; Miktar/Fiyat değişince satır
//           toplamı (Miktar × Birim Fiyat — indirim/KDV yok) yeniden
//           hesaplanır ve SatinAlmaSiparisEditForm'daki GenelToplam güncellenir.
// =============================================================================

using DevExpress.XtraGrid.Views.Base;
using System.Linq;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.SatinAlmaSiparisForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.UserControls.UserControl.Base;
using System.Windows.Forms;

namespace ToptanSatisTakip.UI.Win.UserControls.UserControl.SatinAlmaSiparisEditFormTable
{
    public partial class SatinAlmaSiparisKalemleriTable : BaseTablo
    {
        private bool _hesaplaniyor;

        public SatinAlmaSiparisKalemleriTable()
        {
            InitializeComponent();

            Bll = new SatinAlmaSiparisKalemleriBll();
            Tablo = tablo;
            EventsLoad();

            colStokAdi.Sec(tablo, insUptNavigator.Navigator, repositoryStok, colStokId);
        }

        protected internal override void Listele()
        {
            tablo.GridControl.DataSource = ((SatinAlmaSiparisKalemleriBll)Bll)
                .List(x => x.SatinAlmaSiparisId == OwnerForm.id)
                .ToBindingList<SatinAlmaSiparisKalemleriS>();

            ((SatinAlmaSiparisEditForm)OwnerForm).ToplamGuncelle();
        }

        protected override void HareketEkle()
        {
            var source = tablo.DataController.ListSource;
            var row = new SatinAlmaSiparisKalemleriS
            {
                SatinAlmaSiparisId = OwnerForm.id,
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
            if (Messages.SilMesaj("Satın Alma Sipariş Kalemi") != DialogResult.Yes) return;

            Tablo.GetRow<SatinAlmaSiparisKalemleriS>().Delete = true;
            Tablo.RefleshDataSource();
            ButtonEnabledDurumu(true);
            ((SatinAlmaSiparisEditForm)OwnerForm).ToplamGuncelle();
        }

        protected override void Tablo_CellValueChanged(object sender, CellValueChangedEventArgs e)
        {
            base.Tablo_CellValueChanged(sender, e);

            if (_hesaplaniyor) return;
            var satir = tablo.GetRow<SatinAlmaSiparisKalemleriS>();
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
                        tablo.SetRowCellValue(tablo.FocusedRowHandle, colBirimAdi, stok.BirimAdi);
                        tablo.SetRowCellValue(tablo.FocusedRowHandle, colBirimFiyat, stok.AlisFiyati);
                    }
                }

                satir.SatirToplami = satir.Miktar * satir.BirimFiyat;
                tablo.SetRowCellValue(tablo.FocusedRowHandle, colSatirToplami, satir.SatirToplami);
            }
            finally
            {
                _hesaplaniyor = false;
            }

            ((SatinAlmaSiparisEditForm)OwnerForm).ToplamGuncelle();
        }

        /// <summary>Silinmemiş kalemlerin toplamı — SatinAlmaSiparisEditForm.ToplamGuncelle() tarafından okunur.</summary>
        public decimal GenelToplam()
            => tablo.DataController.ListSource.Cast<SatinAlmaSiparisKalemleriS>().Where(x => !x.Delete).Sum(x => x.SatirToplami);
    }
}
