// =============================================================================
// DOSYA   : SatisFaturaListForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / SatisFaturaForms
// AMAÇ    : Satış faturalarını listeleyen form.
//           Grid: Kod | Fatura Türü | Fatura Tarihi | Cari | Plasiyer | Şube |
//                 Genel Toplam | KDV Tutarı | İptal | İptal Tarihi | Açıklama
// =============================================================================

using DevExpress.XtraBars;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.SatisFaturaForms
{
    public partial class SatisFaturaListForm : BaseListForm
    {
        public SatisFaturaListForm()
        {
            InitializeComponent();
            bll = new SatisFaturaBll();
            Text = "Satış Faturası Listesi";
            EFaturaGonderButonDurumuGuncelle();
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.SatisFaturasi;
            formShow = new ShowEditForms<SatisFaturaEditForm>();
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            grid.DataSource = ((SatisFaturaBll)bll).List(x => true);
            Tablo.ViewCaption = "Satış Faturaları";
            EFaturaGonderButonDurumuGuncelle();
        }

        /// <summary>
        /// e-Fatura API ayarları girilip doğrulanmadan "e-Belge Gönder" butonunun
        /// aktif olmasına gerek yok — kullanıcı Ayarlar &gt; e-Fatura API Ayarları'ndan
        /// bilgileri girip "Bağlantıyı Test Et" ile doğrulamadan buton pasif kalır.
        /// </summary>
        private void EFaturaGonderButonDurumuGuncelle()
        {
            btnEFaturaGonder.Enabled = new EFaturaApiAyarlariBll().AyarlarGecerliMi();
        }

        protected override void Button_ItemClick(object sender, ItemClickEventArgs e)
        {
            base.Button_ItemClick(sender, e);
            if (e.Item == btnEFaturaGonder) EFaturaGonder();
            else if (e.Item == btnEkler) EklerGoster();
        }

        /// <summary>Seçili faturaya dosya/fotoğraf eki (taranmış belge vb.) yükler/gösterir.</summary>
        private void EklerGoster()
        {
            var fatura = Tablo.GetRow<SatisFaturaL>();
            if (fatura == null) return;

            using (var form = new BelgeEkleriForm(KartTuru.SatisFaturasi, fatura.Id, fatura.Kod))
                form.ShowDialog();
        }

        /// <summary>
        /// Seçili faturayı e-Fatura olarak göndermeyi dener. e-Fatura API
        /// Ayarları doğrulanmışsa EFaturaBelgesiBll gerçek (genel HTTP)
        /// servisi kullanır, aksi halde bu buton zaten pasif olduğundan
        /// buraya ulaşılmaz — bkz. EFaturaBelgesiBll.ServisSec().
        /// </summary>
        private void EFaturaGonder()
        {
            var id = Tablo.GetRowId();
            if (id <= 0) { Messages.KartSecmemeUyariMesaji(); return; }

            var sonuc = new EFaturaBelgesiBll().Gonder(id, EFaturaBelgeTuru.EFatura);
            if (sonuc.Basarili)
                Messages.BilgiMesaji("e-Fatura gönderildi. UUID: " + sonuc.Uuid);
            else
                Messages.UyariMesaji(sonuc.Mesaj);
        }

        /// <summary>Seçili faturanın Sipariş/İrsaliye zincirini gösterir.</summary>
        protected override void BelgeHareketleri()
        {
            var id = Tablo.GetRowId();
            if (id <= 0) { Messages.KartSecmemeUyariMesaji(); return; }

            using (var form = new BelgeZinciriForm(KartTuru.SatisFaturasi, id))
                form.ShowDialog();
        }
    }
}
