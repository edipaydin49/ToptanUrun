// =============================================================================
// DOSYA   : IrsaliyeKalemleriTable.cs
// KATMAN  : ToptanSatisTakip.UI.Win / UserControls / UserControl / IrsaliyeEditFormTable
// AMAÇ    : IrsaliyeEditForm içine gömülen sevk kalemi alt tablosu (BaseTablo
//           türevi). Sipariş kalem tablosundan farkı: İrsaliye başlığında
//           toplam alanı yok (AraToplam/GenelToplam), bu yüzden başlığa geri
//           bildirim gerekmez — sadece Stok seçilince Birim/Fiyat varsayılanı
//           doldurulur.
// =============================================================================

using DevExpress.XtraGrid.Views.Base;
using System.Windows.Forms;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.UserControls.UserControl.Base;

namespace ToptanSatisTakip.UI.Win.UserControls.UserControl.IrsaliyeEditFormTable
{
    public partial class IrsaliyeKalemleriTable : BaseTablo
    {
        private bool _hesaplaniyor;

        public IrsaliyeKalemleriTable()
        {
            InitializeComponent();

            Bll = new IrsaliyeKalemleriiBll();
            Tablo = tablo;
            EventsLoad();

            colStokAdi.Sec(tablo, insUptNavigator.Navigator, repositoryStok, colStokId);
        }

        protected internal override void Listele()
        {
            tablo.GridControl.DataSource = ((IrsaliyeKalemleriiBll)Bll)
                .List(x => x.IrsaliyeId == OwnerForm.id)
                .ToBindingList<IrsaliyeKalemleriS>();
        }

        protected override void HareketEkle()
        {
            var source = tablo.DataController.ListSource;
            var row = new IrsaliyeKalemleriS
            {
                IrsaliyeId = OwnerForm.id,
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
            if (Messages.SilMesaj("İrsaliye Kalemi") != DialogResult.Yes) return;

            Tablo.GetRow<IrsaliyeKalemleriS>().Delete = true;
            Tablo.RefleshDataSource();
            ButtonEnabledDurumu(true);
        }

        protected override void Tablo_CellValueChanged(object sender, CellValueChangedEventArgs e)
        {
            base.Tablo_CellValueChanged(sender, e);

            if (_hesaplaniyor) return;
            var satir = tablo.GetRow<IrsaliyeKalemleriS>();
            if (satir == null) return;
            if (e.Column != colStokId || satir.StokId <= 0) return;

            _hesaplaniyor = true;
            try
            {
                var stok = new StokBll().Single(FilterFunctions.Filter<Stok>(satir.StokId)) as StokS;
                if (stok == null) return;

                satir.BirimId = stok.BirimId;
                satir.BirimFiyat = stok.SatisFiyati;
                tablo.SetRowCellValue(tablo.FocusedRowHandle, colBirimAdi, stok.BirimAdi);
                tablo.SetRowCellValue(tablo.FocusedRowHandle, colBirimFiyat, stok.SatisFiyati);
            }
            finally
            {
                _hesaplaniyor = false;
            }
        }
    }
}
