// =============================================================================
// DOSYA   : MuhasebeFisKalemleriTable.cs
// KATMAN  : ToptanSatisTakip.UI.Win / UserControls / UserControl / MuhasebeFisiEditFormTable
// AMAÇ    : MuhasebeFisiEditForm içine gömülen, SALT OKUNUR kalem (borç/alacak
//           satırı) alt tablosu (BaseTablo türevi). Diğer kalem tablolarından
//           farkı: fişler MuhasebeOtomasyonBll tarafından otomatik ve dengeli
//           (borç=alacak) oluşturulduğundan, kalemlere elle satır eklenip
//           silinemez — HareketEkle()/HareketSil() uyarı verip hiçbir şey yapmaz.
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.UserControls.UserControl.Base;

namespace ToptanSatisTakip.UI.Win.UserControls.UserControl.MuhasebeFisiEditFormTable
{
    public partial class MuhasebeFisKalemleriTable : BaseTablo
    {
        public MuhasebeFisKalemleriTable()
        {
            InitializeComponent();

            Bll = new MuhasebeOtomasyonBll();
            Tablo = tablo;
            EventsLoad();

            // Fiş kalemleri otomatik/dengeli oluşturulur — elle ekle/sil desteklenmez.
            HideItems = new DevExpress.XtraBars.BarItem[] { btnHareketEkle, btnHareketSil };
        }

        protected internal override void Listele()
        {
            tablo.GridControl.DataSource = ((MuhasebeOtomasyonBll)Bll)
                .List(x => x.MuhasebeFisiId == OwnerForm.id)
                .ToBindingList<MuhasebeFisKalemleriL>();
        }

        protected override void HareketEkle()
            => Messages.UyariMesaji("Muhasebe fişi kalemleri otomatik oluşturulur, elle satır eklenemez.");

        protected override void HareketSil()
            => Messages.UyariMesaji("Muhasebe fişi kalemleri otomatik oluşturulur, elle satır silinemez.");
    }
}
