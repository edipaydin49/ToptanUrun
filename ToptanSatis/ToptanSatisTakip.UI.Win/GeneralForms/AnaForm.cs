using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraBars.Ribbon.Gallery;
using DevExpress.XtraTabbedMdi;
using System.Collections.Generic;
using System.Windows.Forms;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BolgeForms;
using ToptanSatisTakip.UI.Win.Forms.MarkaForms;
using ToptanSatisTakip.UI.Win.Forms.BirimForms;
using ToptanSatisTakip.UI.Win.Forms.UrunGrubuForms;
using ToptanSatisTakip.UI.Win.Forms.UrunKategorisiForms;
using ToptanSatisTakip.UI.Win.Forms.VaryantForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;
using ToptanSatisTakip.UI.Win.Forms.BankaForms;
using ToptanSatisTakip.UI.Win.Forms.DepartmanForms;
using ToptanSatisTakip.UI.Win.Forms.DepoForms;
using ToptanSatisTakip.UI.Win.Forms.PersonelForms;
using ToptanSatisTakip.UI.Win.Forms.SubeForms;
using ToptanSatisTakip.UI.Win.Forms.OzelKodForms;
using ToptanSatisTakip.UI.Win.Forms.IndirimTuruForms;
using ToptanSatisTakip.UI.Win.Forms.PlasiyerForms;
using ToptanSatisTakip.UI.Win.Forms.BankaSubeForms;
using ToptanSatisTakip.UI.Win.Forms.IlForms;
using ToptanSatisTakip.UI.Win.Forms.IlceForms;
using ToptanSatisTakip.UI.Win.Forms.PromosyonForms;
using ToptanSatisTakip.UI.Win.Forms.BankaHesapForms;
using ToptanSatisTakip.UI.Win.Forms.KasaForms;
using ToptanSatisTakip.UI.Win.Forms.HesapPlaniForms;
using ToptanSatisTakip.UI.Win.Forms.OdemeTuruForms;
using ToptanSatisTakip.UI.Win.Forms.IndirimForms;
using ToptanSatisTakip.UI.Win.Forms.CariForms;
using ToptanSatisTakip.UI.Win.Forms.StokForms;
using ToptanSatisTakip.UI.Win.Forms.FiltreForms;
using ToptanSatisTakip.UI.Win.Forms.KullaniciForms;
using ToptanSatisTakip.UI.Win.Forms.RolForms;
using ToptanSatisTakip.UI.Win.Forms.SiparisForms;
using ToptanSatisTakip.UI.Win.Forms.SatinAlmaSiparisForms;
using ToptanSatisTakip.UI.Win.Forms.SatinAlmaIrsaliyeForms;
using ToptanSatisTakip.UI.Win.Forms.SatinAlmaFaturaForms;
using ToptanSatisTakip.UI.Win.Forms.MakbuzForms;
using ToptanSatisTakip.UI.Win.Forms.IrsaliyeForms;
using ToptanSatisTakip.UI.Win.Forms.SatisFaturaForms;
using ToptanSatisTakip.UI.Win.Forms.StokHareketForms;
using ToptanSatisTakip.UI.Win.Forms.GecikmeAciklamalariForms;
using ToptanSatisTakip.UI.Win.Forms.BankaHareketleriForms;
using ToptanSatisTakip.UI.Win.Forms.KasaHareketleriForms;
using ToptanSatisTakip.UI.Win.Forms.KullaniciBirimYetkileriForms;
using ToptanSatisTakip.UI.Win.Forms.MuhasebeFisiForms;
using ToptanSatisTakip.UI.Win.Forms.OdemeBilgileriForms;
using ToptanSatisTakip.UI.Win.Forms.MasrafHareketiForms;
using ToptanSatisTakip.UI.Win.Forms.MasrafMerkeziForms;
using ToptanSatisTakip.UI.Win.Forms.FiyatListesiForms;
using ToptanSatisTakip.UI.Win.Forms.CekSenetPortfoyForms;
using ToptanSatisTakip.UI.Win.Forms.DashboardForms;
using ToptanSatisTakip.UI.Win.Forms.EFaturaForms;
using ToptanSatisTakip.UI.Win.Forms.RaporForms;
using ToptanSatisTakip.UI.Win.Forms.SistemForms;
using ToptanSatisTakip.UI.Win.Forms.YonetimPaneliForms;

namespace ToptanSatisTakip.UI.Win.GeneralForms
{
    public partial class AnaForm : RibbonForm
    {
        #region Static Değişkenler

        public static long KullaniciId;
        public static string KullaniciAdi;
        public static long KullaniciRolId;
        public static string KullaniciRolAdi;

        /// <summary>
        /// Giriş yapan kullanıcının atandığı şube — null ise yönetici, tüm
        /// şubeleri görebilir. GirisForm'da OturumBilgisi.SubeId ile eş zamanlı
        /// atanır (bkz. Kullanici.SubeId).
        /// </summary>
        public static long? KullaniciSubeId;

        /// <summary>KullaniciSubeId doluysa o şubenin adı — KullaniciEditForm'da
        /// yeni kullanıcıya şube alanını otomatik/salt-okunur doldurmak için.</summary>
        public static string KullaniciSubeAdi;

        public static string SubeAdi = "Merkez Şube";
        public static string KurumAdi;

        public static KullaniciParametreS KullaniciParametreleri = new KullaniciParametreS();
        public static IEnumerable<RolYetkileri> RolYetkileri;

        #endregion

        public AnaForm()
        {
            InitializeComponent();
            EventsLoad();
        }

        private void EventsLoad()
        {
            Load += AnaForm_Load;
            FormClosing += AnaForm_FormClosing;

            foreach (var item in ribbonControl.Items)
            {
                switch (item)
                {
                    //case SkinRibbonGalleryBarItem btn:
                    //    btn.GalleryItemClick += GalleryItem_GalleryItemClick;
                    //    break;
                    //case SkinPaletteRibbonGalleryBarItem btn:
                    //    btn.GalleryItemClick += GalleryItem_GalleryItemClick;
                    //    break;
                    case BarButtonItem btn:
                        btn.ItemClick += Butonlar_ItemClick;
                        break;
                }
            }

            if (xtraTabbedMdiManager != null)
            {
                //xtraTabbedMdiManager.PageAdded += XtraTabbedMdiManager_PageAdded;
                //xtraTabbedMdiManager.PageRemoved += XtraTabbedMdiManager_PageRemoved;
            }
        }

        private void AnaForm_Load(object sender, System.EventArgs e)
        {
            //if (barKullanici != null)
            //    barKullanici.Caption = $"{KullaniciAdi} ( {KullaniciRolAdi} )";

            KullaniciParametreleriYukle();
        }

        /// <summary>
        /// AnaForm.KullaniciParametreleri'ni (grid renkleri, varsayılan kasa/hesap,
        /// arka plan resmi) KullaniciId'ye ait kayıttan yükler. Kayıt yoksa
        /// (henüz hiç kaydedilmemişse) entity'nin varsayılan değerleriyle
        /// boş bir KullaniciParametreS kullanılır — Bll.KullaniciParametreEditForm
        /// açıldığında otomatik oluşturulur.
        /// </summary>
        private static void KullaniciParametreleriYukle()
        {
            using (var bll = new KullaniciParametreBll())
            {
                KullaniciParametreleri = (KullaniciParametreS)bll.Single(x => x.KullaniciId == KullaniciId)
                    ?? new KullaniciParametreS();
            }
        }

        private void AnaForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (Messages.HayirSeciliEvetHayir(
                    "Programdan Çıkmak İstiyor Musunuz?", "Çıkış Onay") == DialogResult.Yes)
                Application.ExitThread();
            else
                e.Cancel = true;
        }

        //private void GalleryItem_GalleryItemClick(object sender, GalleryItemClickEventArgs e)
        //{
        //    var gallery = sender as InRibbonGallery;
        //    if (gallery == null) return;

        //    var key = gallery.OwnerItem is SkinRibbonGalleryBarItem ? "Skin"
        //            : gallery.OwnerItem is SkinPaletteRibbonGalleryBarItem ? "Palette"
        //            : null;

        //    if (key != null)
        //        GeneralFunctions.AppSettingsWrite(key, e.Item.Caption);
        //}

        private void Butonlar_ItemClick(object sender, ItemClickEventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;

            // ── Tanım Formları ────────────────────────────────────────────────

            if (e.Item == btnAnaSayfa)
                new DashboardForm().ShowDialog();

            else if (e.Item == btnYonetimPaneli)
                new YonetimPaneliForm().ShowDialog();

            else if (e.Item == btnIlKartlari)
                ShowListForms<IlListForm>.ShowListForm(KartTuru.Il);

            else if (e.Item == btnIlceKartlari)
                ShowListForms<IlceListForm>.ShowListForm(KartTuru.Ilce);

            else if (e.Item == btnBolgeKartlari)
                ShowListForms<BolgeListForm>.ShowListForm(KartTuru.Bolge);

            else if (e.Item == btnMarkaKartlari)
                ShowListForms<MarkaListForm>.ShowListForm(KartTuru.Marka);

            else if (e.Item == btnBirimKartlari)
                ShowListForms<BirimListForm>.ShowListForm(KartTuru.Birim);

            else if (e.Item == btnUrunGrubuKartlari)
                ShowListForms<UrunGrubuListForm>.ShowListForm(KartTuru.UrunGrubu);

            else if (e.Item == btnUrunKategorisiKartlari)
                ShowListForms<UrunKategorisiListForm>.ShowListForm(KartTuru.UrunKategorisi);

            else if (e.Item == btnVaryantKartlari)
                ShowListForms<VaryantListForm>.ShowListForm(KartTuru.Varyant);

            else if (e.Item == btnBankaKartlari)
                ShowListForms<BankaListForm>.ShowListForm(KartTuru.Banka);

            else if (e.Item == btnDepoKartlari)
                ShowListForms<DepoListForm>.ShowListForm(KartTuru.Depo);

            else if (e.Item == btnOzelKodKartlari)
                ShowListForms<OzelKodListForm>.ShowListForm(KartTuru.OzelKod);

            else if (e.Item == btnIndirimTuruKartlari)
                ShowListForms<IndirimTuruListForm>.ShowListForm(KartTuru.IndirimTuru);

            else if (e.Item == btnSubeKartlari)
                ShowListForms<SubeListForm>.ShowListForm(KartTuru.Sube);

            else if (e.Item == btnPlasiyerKartlari)
                ShowListForms<PlasiyerListForm>.ShowListForm(KartTuru.Plasiyer);

            else if (e.Item == btnBankaSubeKartlari)
                ShowListForms<BankaSubeListForm>.ShowListForm(KartTuru.BankaSube);

            else if (e.Item == btnPromosyonKartlari)
                ShowListForms<PromosyonListForm>.ShowListForm(KartTuru.Promosyon);

            else if (e.Item == btnBankaHesapKartlari)
                ShowListForms<BankaHesapListForm>.ShowListForm(KartTuru.BankaHesap);

            else if (e.Item == btnKasaKartlari)
                ShowListForms<KasaListForm>.ShowListForm(KartTuru.Kasa);

            else if (e.Item == btnHesapPlaniKartlari)
                ShowListForms<HesapPlaniListForm>.ShowListForm(KartTuru.HesapPlani);

            else if (e.Item == btnMakbuzKartlari)
                ShowListForms<MakbuzListForm>.ShowListForm(KartTuru.TahsilatMakbuzu);

            else if (e.Item == btnOdemeTuruKartlari)
                ShowListForms<OdemeTuruListForm>.ShowListForm(KartTuru.OdemeTuru);

            else if (e.Item == btnIndirimKartlari)
                ShowListForms<IndirimListForm>.ShowListForm(KartTuru.Indirim);

            else if (e.Item == btnCariKartlari)
                ShowListForms<CariListForm>.ShowListForm(KartTuru.Cari);

            else if (e.Item == btnStokKartlari)
                ShowListForms<StokListForm>.ShowListForm(KartTuru.Stok);

            else if (e.Item == btnStokHareketleriKartlari)
                ShowListForms<StokHareketleriListForm>.ShowListForm(KartTuru.StokHareketleri);

            else if (e.Item == btnSiparisOnerisi)
                ShowListForms<SiparisOnerisiForm>.ShowListForm(KartTuru.SiparisOnerisi);

            else if (e.Item == btnFiltreKartlari)
                ShowListForms<FiltreListForm>.ShowListForm(KartTuru.Filtre);

            else if (e.Item == btnGecikmeAciklamalariKartlari)
                ShowListForms<GecikmeAciklamalariListForm>.ShowListForm(KartTuru.Aciklama);

            else if (e.Item == btnMuhasebeFisiKartlari)
                ShowListForms<MuhasebeFisiListForm>.ShowListForm(KartTuru.MuhasebeFisi);

            else if (e.Item == btnOdemeBilgileriKartlari)
                ShowListForms<OdemeBilgileriListForm>.ShowListForm(KartTuru.OdemeBilgileri);

            else if (e.Item == btnKasaHareketleriKartlari)
                ShowListForms<KasaHareketleriListForm>.ShowListForm(KartTuru.KasaHareketleri);

            else if (e.Item == btnBankaHareketleriKartlari)
                ShowListForms<BankaHareketleriListForm>.ShowListForm(KartTuru.BankaHareketleri);

            else if (e.Item == btnMasrafMerkeziKartlari)
                ShowListForms<MasrafMerkeziListForm>.ShowListForm(KartTuru.MasrafMerkezi);

            else if (e.Item == btnMasrafHareketiKartlari)
                ShowListForms<MasrafHareketiListForm>.ShowListForm(KartTuru.MasrafHareketi);

            else if (e.Item == btnFiyatListesiKartlari)
                ShowListForms<FiyatListesiListForm>.ShowListForm(KartTuru.FiyatListesi);

            else if (e.Item == btnCekSenetPortfoyu)
                ShowListForms<CekSenetPortfoyListForm>.ShowListForm(KartTuru.CekSenetPortfoyu);

            // ── Raporlar ──────────────────────────────────────────────────────

            else if (e.Item == btnStokDurumRaporu)
                ShowListForms<StokDurumRaporuForm>.ShowListForm(KartTuru.StokDurumRaporu);

            else if (e.Item == btnCariHesapEkstresiRaporu)
                ShowListForms<CariHesapEkstresiForm>.ShowListForm(KartTuru.CariHesapRaporu);

            else if (e.Item == btnYaslandirmaRaporu)
                ShowListForms<YaslandirmaRaporuForm>.ShowListForm(KartTuru.YaslandirmaRaporu);

            else if (e.Item == btnSatisRaporu)
                ShowListForms<SatisRaporuForm>.ShowListForm(KartTuru.SatisRaporu);

            else if (e.Item == btnKarZararRaporu)
                ShowListForms<KarZararRaporuForm>.ShowListForm(KartTuru.KarZararRaporu);

            else if (e.Item == btnRaporTasarimKartlari)
                ShowListForms<RaporListForm>.ShowListForm(KartTuru.RaporTasarim);

            // ── Sistem / Yönetim ──────────────────────────────────────────────

            else if (e.Item == btnKullaniciKartlari)
                ShowListForms<KullaniciListForm>.ShowListForm(KartTuru.Kullanici);

            else if (e.Item == btnRolKartlari)
                ShowListForms<RolListForm>.ShowListForm(KartTuru.Rol);

            else if (e.Item == btnKullaniciBirimYetkileriKartlari)
                ShowListForms<KullaniciBirimYetkileriListForm>.ShowListForm(KartTuru.KullaniciBirimYetkileri);

            // ── Personel / İK ──────────────────────────────────────────────

            else if (e.Item == btnDepartmanKartlari)
                ShowListForms<DepartmanListForm>.ShowListForm(KartTuru.Departman);

            else if (e.Item == btnPersonelKartlari)
                ShowListForms<PersonelListForm>.ShowListForm(KartTuru.Personel);

            // ── Satış ──────────────────────────────────────────────────────

            else if (e.Item == btnSiparisKartlari)
                ShowListForms<SiparisListForm>.ShowListForm(KartTuru.Siparis);

            // ── Satın Alma ─────────────────────────────────────────────────

            else if (e.Item == btnSatinAlmaSiparisKartlari)
                ShowListForms<SatinAlmaSiparisListForm>.ShowListForm(KartTuru.SatinAlmaSiparis);

            else if (e.Item == btnSatinAlmaIrsaliyeKartlari)
                ShowListForms<SatinAlmaIrsaliyeListForm>.ShowListForm(KartTuru.SatinAlmaIrsaliyesi);

            else if (e.Item == btnSatinAlmaFaturaKartlari)
                ShowListForms<SatinAlmaFaturaListForm>.ShowListForm(KartTuru.SatinAlmaFaturasi);

            else if (e.Item == btnIrsaliyeKartlari)
                ShowListForms<IrsaliyeListForm>.ShowListForm(KartTuru.Irsaliye);

            else if (e.Item == btnSatisFaturasiKartlari)
                ShowListForms<SatisFaturaListForm>.ShowListForm(KartTuru.SatisFaturasi);

            else if (e.Item == btnEFaturaKayitlari)
                ShowListForms<EFaturaListForm>.ShowListForm(KartTuru.EFaturaBelgesi);

            // ── Ayarlar (tekil kayıt formları) ────────────────────────────────

            else if (e.Item == btnKurumBilgileriKartlari)
                ShowEditForms<KurumBilgileriEditForm>.ShowDialogEditForms((long?)null);

            else if (e.Item == btnMailParametreKartlari)
                ShowEditForms<MailParametreEditForm>.ShowDialogEditForms((long?)null);

            else if (e.Item == btnEFaturaApiAyarlariKartlari)
                ShowEditForms<EFaturaApiAyarlariEditForm>.ShowDialogEditForms((long?)null);

            else if (e.Item == btnMesajAyarlariKartlari)
                ShowEditForms<MesajAyarlariEditForm>.ShowDialogEditForms((long?)null);

            else if (e.Item == btnBulutSenkronizasyonu)
                new SenkronizasyonForm().ShowDialog();

            else if (e.Item == btnKullaniciAyarlariKartlari)
            {
                ShowEditForms<KullaniciParametreEditForm>.ShowDialogEditForms((long?)null);
                KullaniciParametreleriYukle();
            }

            // ── Diğer formlar buraya eklenecek ───────────────────────────────

            Cursor.Current = Cursors.Default;
        }

        //private void XtraTabbedMdiManager_PageAdded(object sender, MdiTabPageEventArgs e)
        //{
        //    imgArkaPlanResim?.SendToBack();
        //}

        //private void XtraTabbedMdiManager_PageRemoved(object sender, MdiTabPageEventArgs e)
        //{
        //    if (((XtraTabbedMdiManager)sender).Pages.Count == 0)
        //        imgArkaPlanResim?.BringToFront();
        //}
    }
}