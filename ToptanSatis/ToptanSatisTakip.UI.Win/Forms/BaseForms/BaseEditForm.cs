// =============================================================================
// DOSYA   : BaseEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / BaseForms
// AMAÇ    : Tüm EditForm'ların türediği temel form sınıfı.
//           Ribbon buton yönetimi, kayıt/güncelleme/silme işlemleri,
//           kontrol event bağlama ve buton durum yönetimini içerir.
//
// DEĞİŞİKLİK GÜNLÜĞÜ:
//   v2 — EventsLoad() içine Control_EditValueChanged + Control_IdChanged
//         event bağlama eklendi (referans proje OgrenciTakip ile hizalandı).
//         Böylece kullanıcı herhangi bir alanı değiştirince GuncelNesneOlustur()
//         otomatik tetiklenir → ButonEnabledDurumu() doğru çalışır.
// =============================================================================

using System;
using System.Windows.Forms;
using DevExpress.Utils.Extensions;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using DevExpress.XtraVerticalGrid;
using ToptanSatisTakip.Bll.Interfaces;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.Entities.Base;
using ToptanSatisTakip.Model.Entities.Base.Interfaces;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Interfaces;
using ToptanSatisTakip.UI.Win.UserControls.Controls;
using ToptanSatisTakip.UI.Win.UserControls.Grid;

namespace ToptanSatisTakip.UI.Win.Forms.BaseForms
{
    public partial class BaseEditForm : RibbonForm
    {
        private bool _formSablonKayitEdilecek;

        #region Variables
        protected IBaseBll bll;
        protected KartTuru kartTuru;
        protected BaseEntity oldEntity;
        protected BaseEntity currentEntity;
        protected MyDataLayoutControl dataLayoutControl;
        protected MyDataLayoutControl[] dataLayoutControls;
        protected bool isLoaded;
        protected bool kayitSonrasiFormuKapat = true;
        protected BarItem[] ShowItems;
        protected BarItem[] HideItems;

        protected internal IslemTuru BaseIslemTuru;
        protected internal long id;
        protected internal bool refreshYapilacak;
        protected bool FarkliSubeIslemi;

        /// <summary>
        /// true ise ButonEnabledDurumu() dirty-check'i (oldEntity/currentEntity
        /// karşılaştırması) sonucunu ne olursa olsun Kaydet/GeriAl'ı aktif
        /// bırakır. Sipariş → İrsaliye/Fatura gibi dönüştürme akışlarında,
        /// hedef belge zaten oluşturulup kaydedilmiş olsa da kullanıcının
        /// herhangi bir alanı "kirletmeden" doğrudan Kaydet'e basabilmesi
        /// için kullanılır — BaseUpdate() gerçek bir alan farkı yoksa zaten
        /// hiçbir şey yapmadan true döner, yani bu buton tıklaması güvenli
        /// bir no-op'tur.
        /// </summary>
        protected bool KaydetBaslangictaAktif;
        #endregion

        /// <summary>
        /// KaydetBaslangictaAktif true ise Kaydet/GeriAl'ı zorla aktif eder.
        /// Alt sınıfların kendi ButonEnabledDurumu() override'larının SONUNDA
        /// (varsa kilit/salt-okunur kontrollerinden ÖNCE) çağrılması gerekir.
        /// </summary>
        protected void ZorlaKaydetAktifUygula()
        {
            if (!KaydetBaslangictaAktif) return;
            btnKaydet.Enabled = true;
            btnGeriAl.Enabled = true;
        }

        public BaseEditForm()
        {
            InitializeComponent();
        }

        // ── Temel virtual metodlar ────────────────────────────────────────────

        /// <summary>
        /// Yeni / güncelleme modunda entity yükleme.
        /// Alt sınıflar override eder.
        /// </summary>
        protected internal virtual void Yukle() { }

        /// <summary>
        /// ShowDialogEditForm'dan seçilen entity'yi döndürür.
        /// </summary>
        protected internal virtual IBaseEntity ReturnEntity() => null;

        /// <summary>
        /// oldEntity alanlarını formdaki kontrollere yazar.
        /// EntityUpdate modunda Yukle() tarafından çağrılır.
        /// </summary>
        protected virtual void NesneyiKontrollereBagla() { }

        /// <summary>
        /// Form kontrollerinden yeni bir entity oluşturur ve currentEntity'ye atar.
        /// Her alan değişiminde otomatik tetiklenir → ButonEnabledDurumu() çağrılır.
        /// </summary>
        protected virtual void GuncelNesneOlustur() { }

        /// <summary>
        /// Taksit ödeme planı oluşturma — ilgili formlarda override edilir.
        /// </summary>
        protected virtual void TaksitOlustur() { }

        /// <summary>
        /// Embedded BaseTablo alt tablolarını yükler (OwnerForm ataması + Yukle() çağrısı).
        /// Alt tablo içeren formlar (Rol/Sipariş gibi) Yukle() içinden bunu çağırır.
        /// </summary>
        protected virtual void TabloYukle() { }

        /// <summary>
        /// MyButtonEdit tıklama / F4 ile ilgili ListForm'u açar.
        /// Alt sınıflar override ederek seçim işlemini tanımlar.
        /// </summary>
        protected virtual void SecimYap(object sender) { }

        // ── Event Bağlama ─────────────────────────────────────────────────────

        /// <summary>
        /// Constructor'ın sonunda çağrılır.
        /// Ribbon butonları, form eventleri ve tüm kontrol eventlerini bağlar.
        ///
        /// DÜZELTME (v2): Referans proje (OgrenciTakip) ile hizalandı.
        ///   — MyButtonEdit → IdChanged event'i eklendi.
        ///   — BaseEdit    → EditValueChanged event'i eklendi.
        ///   — Her iki event da GuncelNesneOlustur() → ButonEnabledDurumu() zincirini tetikler.
        ///   — Bu olmadan kullanıcı bir alanı düzenleyince Kaydet/GeriAl butonları
        ///     aktif olmuyordu; yalnızca btnKaydet tıklanınca tetikleniyordu.
        /// </summary>
        protected void EventsLoad()
        {
            // ── Ribbon buton event'leri ────────────────────────────────────
            foreach (BarItem button in ribbonControl.Items)
                button.ItemClick += Button_ItemClick;

            // ── Özel buton görünürlüğü (BaseListForm.ButonGizleGoster ile aynı
            //    desen) — HideItems/ShowItems alanları daha önce burada hiç
            //    UYGULANMIYORDU; MailParametreEditForm/KurumBilgileriEditForm
            //    gibi formlar bu alanı set etmesine rağmen btnYeni/btnSil hiç
            //    gizlenmiyordu (ölü kod). Artık BaseListForm ile birebir aynı
            //    şekilde uygulanıyor.
            ShowItems?.ForEach(x => x.Visibility = BarItemVisibility.Always);
            HideItems?.ForEach(x => x.Visibility = BarItemVisibility.Never);

            // ── Form event'leri ───────────────────────────────────────────
            LocationChanged += BaseEditForm_LocationChanged;
            SizeChanged += BaseEditForm_SizeChanged;
            Load += BaseEditForm_Load;
            FormClosing += BaseEditForm_FormClosing;

            // ── Kontrol event'lerini bağla ────────────────────────────────
            // dataLayoutControls dizisi varsa hepsini tara; yoksa tekil dataLayoutControl'ü kullan.
            if (dataLayoutControls != null)
            {
                foreach (var layout in dataLayoutControls)
                    BindControlEvents(layout);
            }
            else
            {
                if (dataLayoutControl == null) return;
                BindControlEvents(dataLayoutControl);
            }
        }

        /// <summary>
        /// Verilen container içindeki tüm kontrollere recursive olarak event bağlar.
        ///
        ///   MyButtonEdit → IdChanged   : Id değişince (seçim yapılınca / temizlenince)
        ///                  ButtonClick : butona tıklanınca → SecimYap
        ///                  DoubleClick : çift tıklanınca  → SecimYap
        ///                  KeyDown     : F4, Alt+Down     → SecimYap
        ///                               Ctrl+Shift+Del   → Id ve EditValue temizle
        ///                               Escape           → formu kapat
        ///
        ///   BaseEdit     → EditValueChanged : herhangi bir metin/combo/toggle
        ///                                     değişince → GuncelNesneOlustur
        ///                  KeyDown         : Escape → formu kapat
        ///
        /// NOT: MyButtonEdit, BaseEdit'ten türer.
        ///      switch-case sırası önemlidir: MyButtonEdit önce yakalanmalı,
        ///      aksi halde BaseEdit dalına düşer ve IdChanged bağlanmaz.
        /// </summary>
        private void BindControlEvents(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                switch (ctrl)
                {
                    case MyButtonEdit btn:
                        // Seçim popup event'leri
                        btn.ButtonClick += (s, e) => SecimYap(s);
                        btn.DoubleClick += (s, e) => SecimYap(s);

                        // Id değişince (seçim / temizleme) entity güncelle
                        btn.IdChanged += Control_IdChanged;

                        // Klavye event'leri
                        btn.KeyDown += Control_KeyDown;
                        break;

                    case BaseEdit edt:
                        // Değer değişince entity güncelle
                        edt.EditValueChanged += Control_EditValueChanged;

                        // Escape → kapat
                        edt.KeyDown += Control_KeyDown;
                        break;
                }

                // İç container'ları da tara (GroupBox, Panel, DataLayoutControl vb.)
                if (ctrl.Controls.Count > 0)
                    BindControlEvents(ctrl);
            }
        }

        // ── Kontrol Event Handler'ları ─────────────────────────────────────────

        /// <summary>
        /// Herhangi bir BaseEdit (TextEdit, ComboBox, Toggle vb.) değer değiştirince tetiklenir.
        /// isLoaded kontrolü: Form yüklenirken yapılan değişimleri yok sayar.
        /// </summary>
        private void Control_EditValueChanged(object sender, EventArgs e)
        {
            if (!isLoaded) return;
            GuncelNesneOlustur();
        }

        /// <summary>
        /// MyButtonEdit.Id değişince tetiklenir (seçim yapıldı veya temizlendi).
        /// isLoaded kontrolü: Form yüklenirken yapılan Id atamalarını yok sayar.
        /// </summary>
        private void Control_IdChanged(object sender, IdChangedEventArgs e)
        {
            if (!isLoaded) return;
            GuncelNesneOlustur();
        }

        /// <summary>
        /// Tüm kontrollerde klavye event'lerini yönetir.
        ///   Escape              → formu kapat
        ///   F4 / Alt+Down       → SecimYap (MyButtonEdit)
        ///   Ctrl+Shift+Delete   → Id ve EditValue temizle (MyButtonEdit)
        /// </summary>
        private void Control_KeyDown(object sender, KeyEventArgs e)
        {
            // Escape → formu kapat
            if (e.KeyCode == Keys.Escape)
            {
                Close();
                return;
            }

            // MyButtonEdit'e özgü kısayollar
            if (!(sender is MyButtonEdit btn)) return;

            switch (e.KeyCode)
            {
                case Keys.F4:
                case Keys.Down when e.Modifiers == Keys.Alt:
                    SecimYap(btn);
                    break;

                case Keys.Delete when e.Control && e.Shift:
                    btn.Id = null;
                    btn.EditValue = null;
                    break;
            }
        }

        // ── Form Event'leri ───────────────────────────────────────────────────

        /// <summary>
        /// Form yüklenince:
        ///   1. isLoaded = true  → event handler'lar artık GuncelNesneOlustur tetikleyebilir.
        ///   2. EntityUpdate ise NesneyiKontrollereBagla() — kontrolleri doldur.
        ///      (Insert modunda çağırma: txtKod sıfırlanır)
        ///   3. GuncelNesneOlustur() → ilk currentEntity oluşturulur → ButonEnabledDurumu.
        /// </summary>
        private void BaseEditForm_Load(object sender, EventArgs e)
        {
            isLoaded = true;

            if (BaseIslemTuru == IslemTuru.EntityUpdate)
                NesneyiKontrollereBagla();

            GuncelNesneOlustur();
        }

        /// <summary>
        /// Form kapanırken kaydedilmemiş değişiklik varsa kullanıcıya sorar.
        /// btnKaydet pasifse (değişiklik yok) direkt kapanır.
        /// </summary>
        private void BaseEditForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (btnKaydet == null || !btnKaydet.Enabled) return;
            if (!Kaydet(true)) e.Cancel = true;
        }

        private void BaseEditForm_SizeChanged(object sender, EventArgs e) { }
        private void BaseEditForm_LocationChanged(object sender, EventArgs e) { }

        // ── Ribbon Buton Event'i ──────────────────────────────────────────────

        /// <summary>
        /// Ribbon butonlarına basılınca ilgili işlemi çalıştırır.
        ///
        /// NOT: btnKaydet için GuncelNesneOlustur() burada çağrılmıyor.
        ///      Artık her alan değişiminde otomatik tetiklendiği için
        ///      Kaydet'e basıldığında currentEntity zaten güncel olur.
        /// </summary>
        protected virtual void Button_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (e.Item == btnYeni) { BaseIslemTuru = IslemTuru.EntityInsert; Yukle(); }
            else if (e.Item == btnKaydet) { Kaydet(false); }          // GuncelNesneOlustur zaten tetiklendi
            else if (e.Item == btnGeriAl) { GeriAl(); }
            else if (e.Item == btnSil) { EntityDelete(); }
            else if (e.Item == btnCikis) { Close(); }
        }

        /// <summary>
        /// EntityUpdate modunda form yeniden yüklenir (değişiklikler iptal edilir).
        /// EntityInsert modunda form kapanır.
        /// </summary>
        private void GeriAl()
        {
            if (Messages.HayirSeciliEvetHayir(
                    "Değişiklikler geri alınacak. Onaylıyor musunuz?", "Geri Al")
                != DialogResult.Yes) return;

            if (BaseIslemTuru == IslemTuru.EntityUpdate)
                Yukle();
            else
                Close();
        }

        // ── Kayıt İşlemi ──────────────────────────────────────────────────────

        /// <summary>
        /// Kaydet veya kapanış onayı alarak kayıt işlemini yürütür.
        /// kapanis = true  → kapanış sorusu (Evet/Hayır/İptal)
        /// kapanis = false → normal kayıt sorusu
        /// </summary>
        private bool Kaydet(bool kapanis)
        {
            bool KayitIslemi()
            {
                Cursor.Current = Cursors.WaitCursor;

                switch (BaseIslemTuru)
                {
                    case IslemTuru.EntityInsert:
                        if (EntityInsert()) return KayitSonrasiIslemler();
                        break;

                    case IslemTuru.EntityUpdate:
                        if (EntityUpdate()) return KayitSonrasiIslemler();
                        break;
                }

                return false;

                bool KayitSonrasiIslemler()
                {
                    // oldEntity = currentEntity referans kopyası.
                    // VeriDegisimYeriGetir artık ikisini "eşit" bulur → butonlar pasif olur.
                    // Bir sonraki düzenlemede GuncelNesneOlustur yeni currentEntity oluşturur
                    // → fark bulunur → butonlar aktif olur. Beklenen davranış budur.
                    oldEntity = currentEntity;

                    // KaydetBaslangictaAktif sadece İLK kayıt için geçerlidir. Sıfırlanmazsa
                    // ButonEnabledDurumu() Kaydet'i sürekli zorla aktif bırakır; bu da Close()
                    // sırasında FormClosing'in tekrar Kaydet(true) tetiklemesine (re-entrant
                    // ikinci EntityUpdate() çağrısı, artık türü bozulmuş oldEntity ile) ve
                    // InvalidCastException'a yol açıyordu.
                    KaydetBaslangictaAktif = false;

                    refreshYapilacak = true;
                    ButonEnabledDurumu();

                    if (kayitSonrasiFormuKapat)
                        Close();
                    else
                        BaseIslemTuru = BaseIslemTuru == IslemTuru.EntityInsert
                            ? IslemTuru.EntityUpdate
                            : BaseIslemTuru;

                    return true;
                }
            }

            var result = kapanis ? Messages.KapanisMesaj() : Messages.KayitMesaj();

            switch (result)
            {
                case DialogResult.Yes: return KayitIslemi();
                case DialogResult.No:
                    if (kapanis) btnKaydet.Enabled = false;
                    return true;
                case DialogResult.Cancel: return false;
            }

            return false;
        }

        // ── Buton Durum Yönetimi ──────────────────────────────────────────────

        /// <summary>
        /// oldEntity ile currentEntity karşılaştırarak butonların aktif/pasif durumunu belirler.
        /// GuncelNesneOlustur() her çağrıldığında bu metod da çağrılır.
        ///
        /// Değişiklik VAR  → Kaydet + GeriAl aktif  | Yeni + Sil pasif
        /// Değişiklik YOK  → Kaydet + GeriAl pasif  | Yeni + Sil aktif
        ///
        /// isLoaded kontrolü: Form yüklenmeden çağrılırsa pas geç
        ///   (Designer InitializeComponent sırasında event'ler tetiklenebilir).
        /// </summary>
        protected internal virtual void ButonEnabledDurumu()
        {
            if (!isLoaded) return;

            GeneralFunctions.ButtonEnabledDurumu(
                btnYeni, btnKaydet, btnGeriAl, btnSil, oldEntity, currentEntity);

            ZorlaKaydetAktifUygula();
        }

        // ── CRUD Metodlar ─────────────────────────────────────────────────────

        /// <summary>
        /// Yeni kayıt ekler. Alt sınıflar tekil-alan kontrolü ile override eder.
        /// Örn: ((XxxBll)bll).Insert(currentEntity, x => x.Kod == currentEntity.Kod)
        /// </summary>
        protected virtual bool EntityInsert()
            => ((IBaseGenelBll)bll).Insert(currentEntity);

        /// <summary>
        /// Mevcut kaydı günceller. Alt sınıflar tekil-alan kontrolü ile override eder.
        /// </summary>
        protected virtual bool EntityUpdate()
            => ((IBaseGenelBll)bll).Update(oldEntity, currentEntity);

        /// <summary>
        /// Seçili kaydı siler ve formu kapatır.
        /// </summary>
        protected virtual void EntityDelete()
        {
            if (!((IBaseCommonBll)bll).Delete(oldEntity)) return;
            refreshYapilacak = true;
            Close();
        }
    }
}