// =============================================================================
// DOSYA   : FiyatListesiKalemleriTable.cs
// KATMAN  : ToptanSatisTakip.UI.Win / UserControls / UserControl / FiyatListesiEditFormTable
// AMAÇ    : FiyatListesiEditForm içine gömülen kalem alt tablosu (BaseTablo
//           türevi). "Hareket Ekle" boş yeni satır ekler; kullanıcı
//           satırdaki Stok kolonunda F4 ile (SelectRepositoryFunctions.Sec)
//           ürün seçer. Stok seçilince Birim/Fiyat varsayılanları otomatik
//           doldurulur (kullanıcı isterse değiştirebilir). Aynı stok için
//           birden çok satır (farklı MinMiktar) eklenerek kademeli
//           fiyatlandırma kurulur — SatirNo sıralamayı korur.
//           Kademeli/otomatik iskonto motoru: İskonto Oranı (%) alanına
//           0'dan büyük bir değer girilirse (ör. "500 adet üstü %5"), o
//           satırın efektif fiyatı artık sabit BirimFiyat değil, kayıt
//           anındaki Stok.SatisFiyati üzerinden hesaplanan yüzdesel indirim
//           olur (bkz. FiyatListesiKalemleriBll.FiyatBul). Birim Fiyat
//           kolonu bu durumda sadece önizleme amaçlı güncellenir.
// =============================================================================

using DevExpress.XtraGrid.Views.Base;
using System.Windows.Forms;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.UserControls.UserControl.Base;

namespace ToptanSatisTakip.UI.Win.UserControls.UserControl.FiyatListesiEditFormTable
{
    public partial class FiyatListesiKalemleriTable : BaseTablo
    {
        public FiyatListesiKalemleriTable()
        {
            InitializeComponent();

            Bll = new FiyatListesiKalemleriBll();
            Tablo = tablo;
            EventsLoad();

            colStokAdi.Sec(tablo, insUptNavigator.Navigator, repositoryStok, colStokId);
        }

        protected internal override void Listele()
        {
            tablo.GridControl.DataSource = ((FiyatListesiKalemleriBll)Bll)
                .List(x => x.FiyatListesiId == OwnerForm.id)
                .ToBindingList<FiyatListesiKalemleriS>();
        }

        protected override void HareketEkle()
        {
            var source = tablo.DataController.ListSource;
            var row = new FiyatListesiKalemleriS
            {
                FiyatListesiId = OwnerForm.id,
                MinMiktar = 1,
                SatirNo = tablo.DataRowCount,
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
            if (Messages.SilMesaj("Fiyat Listesi Kalemi") != DialogResult.Yes) return;

            Tablo.GetRow<FiyatListesiKalemleriS>().Delete = true;
            Tablo.RefleshDataSource();
            ButtonEnabledDurumu(true);
        }

        protected override void Tablo_CellValueChanged(object sender, CellValueChangedEventArgs e)
        {
            base.Tablo_CellValueChanged(sender, e);

            var satir = tablo.GetRow<FiyatListesiKalemleriS>();
            if (satir == null) return;

            if (e.Column == colStokId && satir.StokId > 0)
            {
                var stok = new StokBll().Single(FilterFunctions.Filter<Stok>(satir.StokId)) as StokS;
                if (stok != null)
                {
                    satir.BirimId = stok.BirimId;
                    satir.BirimFiyat = satir.IndirimOrani > 0
                        ? stok.SatisFiyati * (1 - satir.IndirimOrani / 100m)
                        : stok.SatisFiyati;
                    tablo.SetRowCellValue(tablo.FocusedRowHandle, colBirimAdi, stok.BirimAdi);
                    tablo.SetRowCellValue(tablo.FocusedRowHandle, colBirimFiyat, satir.BirimFiyat);
                }
            }
            else if (e.Column == colIndirimOrani && satir.StokId > 0)
            {
                // İskonto oranı girildiğinde/değiştirildiğinde, Birim Fiyat
                // kolonu sadece bilgi amaçlı güncel maliyet önizlemesi olarak
                // gösterilir — asıl hesaplama satış anında FiyatBul() ile
                // yapılır.
                var stok = new StokBll().Single(FilterFunctions.Filter<Stok>(satir.StokId)) as StokS;
                if (stok != null && satir.IndirimOrani > 0)
                {
                    satir.BirimFiyat = stok.SatisFiyati * (1 - satir.IndirimOrani / 100m);
                    tablo.SetRowCellValue(tablo.FocusedRowHandle, colBirimFiyat, satir.BirimFiyat);
                }
            }
        }
    }
}
