// =============================================================================
// DOSYA   : SatinAlmaIrsaliyeKalemleriTable.cs
// KATMAN  : ToptanSatisTakip.UI.Win / UserControls / UserControl / SatinAlmaIrsaliyeEditFormTable
// AMAÇ    : SatinAlmaIrsaliyeEditForm içine gömülen mal giriş kalemi alt
//           tablosu (BaseTablo türevi). İrsaliye kalem tablosundan farkı
//           yoktur (başlıkta toplam alanı yok) — tek fark, Stok seçilince
//           birim fiyat satış değil ALIŞ fiyatından (Stok.AlisFiyati)
//           otomatik doldurulur.
// =============================================================================

using DevExpress.XtraGrid.Views.Base;
using System.Windows.Forms;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.UserControls.UserControl.Base;

namespace ToptanSatisTakip.UI.Win.UserControls.UserControl.SatinAlmaIrsaliyeEditFormTable
{
    public partial class SatinAlmaIrsaliyeKalemleriTable : BaseTablo
    {
        private bool _hesaplaniyor;

        public SatinAlmaIrsaliyeKalemleriTable()
        {
            InitializeComponent();

            Bll = new SatinAlmaIrsaliyeKalemleriBll();
            Tablo = tablo;
            EventsLoad();

            colStokAdi.Sec(tablo, insUptNavigator.Navigator, repositoryStok, colStokId);
        }

        protected internal override void Listele()
        {
            tablo.GridControl.DataSource = ((SatinAlmaIrsaliyeKalemleriBll)Bll)
                .List(x => x.SatinAlmaIrsaliyeId == OwnerForm.id)
                .ToBindingList<SatinAlmaIrsaliyeKalemleriS>();
        }

        protected override void HareketEkle()
        {
            var source = tablo.DataController.ListSource;
            var row = new SatinAlmaIrsaliyeKalemleriS
            {
                SatinAlmaIrsaliyeId = OwnerForm.id,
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
            if (Messages.SilMesaj("Satın Alma İrsaliye Kalemi") != DialogResult.Yes) return;

            Tablo.GetRow<SatinAlmaIrsaliyeKalemleriS>().Delete = true;
            Tablo.RefleshDataSource();
            ButtonEnabledDurumu(true);
        }

        protected override void Tablo_CellValueChanged(object sender, CellValueChangedEventArgs e)
        {
            base.Tablo_CellValueChanged(sender, e);

            if (_hesaplaniyor) return;
            var satir = tablo.GetRow<SatinAlmaIrsaliyeKalemleriS>();
            if (satir == null) return;
            if (e.Column != colStokId || satir.StokId <= 0) return;

            _hesaplaniyor = true;
            try
            {
                var stok = new StokBll().Single(FilterFunctions.Filter<Stok>(satir.StokId)) as StokS;
                if (stok == null) return;

                satir.BirimId = stok.BirimId;
                // Satın alma kalemi — satış fiyatı değil ALIŞ fiyatı esas alınır
                satir.BirimFiyat = stok.AlisFiyati;
                tablo.SetRowCellValue(tablo.FocusedRowHandle, colBirimAdi, stok.BirimAdi);
                tablo.SetRowCellValue(tablo.FocusedRowHandle, colBirimFiyat, stok.AlisFiyati);
            }
            finally
            {
                _hesaplaniyor = false;
            }
        }
    }
}
