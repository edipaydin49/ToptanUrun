// =============================================================================
// DOSYA   : CekSenetPortfoyListForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / CekSenetPortfoyForms
// AMAÇ    : TÜM çek/senet ödeme belgelerini (vadesi geçmiş olsun olmasın)
//           mevcut durumuyla (Portföyde/Tahsilde/Tahsil Edildi vb.) listeleyen
//           salt okunur portföy ekranı. OdemeBilgileriBll.List() zaten Tahsil/
//           Tahsilde/Iade/Kalan/BelgeDurumu alanlarını hesaplıyor — bu ekran
//           OdemeBilgileriListForm'un ("Vadesi Geçen Ödemeler") aksine Vade/
//           Kalan filtresi uygulamadan TÜM çek/senet portföyünü gösterir.
//           "Hareketler" (Düzelt/çift tık) ile seçilen belgenin tüm
//           MakbuzHareketleri geçmişi (Portföyde→Tahsile Gönderme→Tahsil Etme
//           vb. durum geçişleri) ayrı bir salt okunur dialogda gösterilir.
//
//           "Yeni Makbuz" dropdown'undaki durum-değiştirme aksiyonları (Tahsil
//           Etme Kasa/Banka, Bankaya/Avukata Gönderme, Banka/Avukat Yoluyla
//           Tahsil Etme, Blokeye Alma/Çözümü, Karşılıksız/Tahsili İmkansız
//           İşaretleme) burada HareketYap() ile işlenir: her aksiyon bir
//           Makbuz başlığı + MakbuzHareketleri satırı oluşturur (bkz.
//           MakbuzHareketleriBll.HareketOlustur). Yalnızca Kasa/Banka tahsilat
//           aksiyonları gerçek para hareketi doğurur ve muhasebe otomasyonunu
//           tetikler; diğerleri salt durum işaretleyicisidir.
// =============================================================================

using DevExpress.XtraBars;
using DevExpress.XtraGrid.Views.Base;
using System;
using System.Linq;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BankaHesapForms;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Forms.KasaForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.GeneralForms;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.CekSenetPortfoyForms
{
    public partial class CekSenetPortfoyListForm : BaseListForm
    {
        public CekSenetPortfoyListForm()
        {
            InitializeComponent();
            bll = new OdemeBilgileriBll();
            Text = "Çek / Senet Portföyü";

            // Ödeme belgeleri Satış Faturası kesilince otomatik oluşur —
            // bu ekrandan elle eklenip silinemez.
            HideItems = new BarItem[] { btnYeni, btnSil };

            // Belge Hareketleri dropdown'u yalnızca bu ekranda görünür —
            // BaseListForm'da varsayılan olarak gizlidir.
            ShowItems = new BarItem[] { btnYeniMakbuz };

            // Düzelt/çift-tık: belge düzenlemez, hareket geçmişini gösterir.
            btnDuzelt.Caption = "Hareketler";

            tablo.CustomColumnDisplayText += Tablo_CustomColumnDisplayText;
        }

        /// <summary>Ödeme tipi ve belge durumu enum değerlerini Türkçe açıklamayla gösterir.</summary>
        private void Tablo_CustomColumnDisplayText(object sender, CustomColumnDisplayTextEventArgs e)
        {
            if (e.Column == colBelgeDurumu && e.Value is BelgeDurumu belgeDurumu)
                e.DisplayText = belgeDurumu.ToName();
            else if (e.Column == colOdemeTipi && e.Value is OdemeTipi odemeTipi)
                e.DisplayText = odemeTipi.ToName();
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.CekSenetPortfoyu;
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            grid.DataSource = ((OdemeBilgileriBll)bll)
                .List(x => x.OdemeTipi == OdemeTipi.Cek || x.OdemeTipi == OdemeTipi.Senet)
                .Cast<OdemeBilgileriL>()
                .OrderBy(x => x.Vade)
                .ToList();
            Tablo.ViewCaption = "Çek / Senet Portföyü";
        }

        /// <summary>
        /// "Hareketler" veya çift tık: seçilen belgenin tüm MakbuzHareketleri
        /// geçmişini ayrı bir salt okunur dialogda gösterir. Bu ekranda
        /// belgenin kendisi düzenlenmez.
        /// </summary>
        protected override void ShowEditForm(long id)
        {
            var entity = Tablo.GetRow<OdemeBilgileriL>();
            if (entity == null) return;

            using (var form = new CekSenetHareketleriForm((int)entity.Id, $"{entity.CariAdi} — {entity.BelgeNo}"))
                form.ShowDialog();
        }

        protected override void Button_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            base.Button_ItemClick(sender, e);

            if (e.Item == btnTahsilEtmeKasa) HareketYap(BelgeDurumu.TahsilEtmeKasa);
            else if (e.Item == btnTahsilEtmeBanka) HareketYap(BelgeDurumu.TahsilEtmeBanka);
            else if (e.Item == btnBankayaTahsileGonderme) HareketYap(BelgeDurumu.BankayaTahsileGonderme);
            else if (e.Item == btnBankaYoluylaTahsilEtme) HareketYap(BelgeDurumu.BankaYoluylaTahsilEtme);
            else if (e.Item == btnAvukataGonderme) HareketYap(BelgeDurumu.AvukataGonderme);
            else if (e.Item == btnAvukatYoluylaTahsilEtme) HareketYap(BelgeDurumu.AvukatYoluylaTahsilEtme);
            else if (e.Item == btnBlokeyeAlma) HareketYap(BelgeDurumu.BlokeyeAlma);
            else if (e.Item == btnBlokeCozumu) HareketYap(BelgeDurumu.BlokeCozumu);
            else if (e.Item == btnKarsiliksizOlarakIsaretleme) HareketYap(BelgeDurumu.KarsiliksizOlarakIsaretleme);
            else if (e.Item == btnTahsiliImkansizHaleGelme) HareketYap(BelgeDurumu.TahsiliImkansizHaleGelme);
        }

        /// <summary>
        /// Seçili belge için yeni bir durum hareketi oluşturur. Kasa/Banka
        /// tahsilat aksiyonlarında hesap seçimi istenir; bu iki aksiyon dışında
        /// para hareketi/muhasebe fişi oluşturulmaz, yalnızca durum kaydedilir.
        /// </summary>
        private void HareketYap(BelgeDurumu yeniDurum)
        {
            var belge = Tablo.GetRow<OdemeBilgileriL>();
            if (belge == null) { Messages.KartSecmemeUyariMesaji(); return; }

            if (Messages.HayirSeciliEvetHayir(
                $"Belge \"{yeniDurum.ToName()}\" durumuna geçirilecektir. Onaylıyor musunuz?",
                "Hareket Onayı") != System.Windows.Forms.DialogResult.Yes) return;

            var muhasebeOtomasyonu = yeniDurum == BelgeDurumu.TahsilEtmeKasa
                || yeniDurum == BelgeDurumu.TahsilEtmeBanka;

            var hesapTuru = MakbuzHesapTuru.Kasa;
            long? kasaHesapId = null;
            long? bankaHesapId = null;

            if (yeniDurum == BelgeDurumu.TahsilEtmeKasa)
            {
                var entity = ShowListForms<KasaListForm>.ShowDialogListForm(KartTuru.Kasa, null);
                if (entity == null) return;
                kasaHesapId = entity.Id;
                hesapTuru = MakbuzHesapTuru.Kasa;
            }
            else if (yeniDurum == BelgeDurumu.TahsilEtmeBanka)
            {
                var entity = ShowListForms<BankaHesapListForm>.ShowDialogListForm(KartTuru.BankaHesap, null);
                if (entity == null) return;
                bankaHesapId = entity.Id;
                hesapTuru = MakbuzHesapTuru.Banka;
            }

            var makbuz = new Makbuz();
            makbuz.Id = IslemTuru.EntityInsert.IdOlustur(makbuz);
            makbuz.Kod = new MakbuzBll().YeniKodVer();
            makbuz.Tarih = DateTime.Now;
            makbuz.MakbuzTuru = MakbuzTuru.TahsilatMakbuzu;
            makbuz.HesapTuru = hesapTuru;
            makbuz.KasaHesapId = kasaHesapId;
            makbuz.BankaHesapId = bankaHesapId;
            makbuz.CariHesapId = belge.CariId;
            makbuz.MakbuzToplami = muhasebeOtomasyonu ? belge.Kalan : 0;
            makbuz.HareketSayisi = 1;
            makbuz.SubeId = belge.SubeId;
            makbuz.Aciklama = yeniDurum.ToName() + " — " + belge.BelgeNo;

            var kaydedildi = new MakbuzHareketleriBll().HareketOlustur(
                makbuz, (int)belge.Id, yeniDurum, belge.Kalan,
                muhasebeOtomasyonu ? belge.Kalan : 0,
                AnaForm.KullaniciId, belge.SubeId, null, muhasebeOtomasyonu);

            if (!kaydedildi) { Messages.UyariMesaji("Hareket kaydedilemedi."); return; }

            Listele();
        }
    }
}
