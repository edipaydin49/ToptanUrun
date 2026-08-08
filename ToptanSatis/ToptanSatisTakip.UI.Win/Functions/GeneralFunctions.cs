// =============================================================================
// DOSYA   : GeneralFunctions.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Functions
// AMAÇ    : Tüm UI katmanında kullanılan genel yardımcı fonksiyonlar.
//           Referans proje (OgrenciTakip) birebir baz alınarak
//           ToptanSatiş'e uyarlanmıştır.
//
//           İçerdiği işlevler:
//             1. Grid işlemleri       — GetRowId, GetRow<T>, RowFocus
//             2. Yetki kontrolü       — YetkiKontrolu, EditFormYetkiKontrolu
//             3. Buton yönetimi       — ButtonEnabledDurumu (5 overload)
//             4. Id oluşturma         — IdOlustur (tarih tabanlı benzersiz)
//             5. Kontrol yönetimi     — ControlEnabledChange, LayoutControlInsert
//             6. Resim işlemleri      — ResimYukle
//             7. Alt tablo yönetimi   — RefleshDataSource, ToBindingList, AddTable
//             8. Rapor işlemleri      — StreamToReport, ByteToStream, ReportToStream
//             9. Bağlantı yönetimi    — BaglantiKontrolu, CreateConnectionString
//            10. Menü işlemleri       — SagMenuGoster, ShowPopUpMenu, CreateDropDownMenu
//            11. Yazıcı              — YazicilariListele, DefaultYazici
//            12. Şifre               — Md5Sifrele
//            13. Config              — AppSettingsWrite, EncryptConfigFile
//            14. Combo              — CheckedComboBoxList<T>
//
// ÖNEMLİ : AnaForm.KullaniciId == 0 ise yetki kontrolü bypass edilir.
//           RolYetkileri.Gorebilir/Ekleyebilir/Degistirebilir/Silebilir → byte tipinde.
//           Karşılaştırma == 1 şeklinde yapılır (referans projede de böyle).
// =============================================================================

using DevExpress.Utils.Extensions;
using DevExpress.XtraBars;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout;
using DevExpress.XtraReports.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Security;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using ToptanSatisTakip.Bll.Functions;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;
using ToptanSatisTakip.Model.Entities.Base.Interfaces;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.GeneralForms;
using ToptanSatisTakip.UI.Win.UserControls.Controls;
using ToptanSatisTakip.UI.Win.UserControls.UserControl.Base;

namespace ToptanSatisTakip.UI.Win.Functions
{
    /// <summary>
    /// Tüm UI katmanında kullanılan statik yardımcı metodlar.
    /// Extension method olarak tasarlanmıştır — ilgili nesneler üzerinde doğrudan çağrılır.
    /// </summary>
    public static class GeneralFunctions
    {
        // ── 1. Grid İşlemleri ────────────────────────────────────────────────

        /// <summary>
        /// Odaklanmış grid satırının Id değerini döndürür.
        /// Satır seçili değilse kullanıcıya uyarı mesajı gösterilir ve -1 döner.
        /// Kullanım: var id = tablo.GetRowId();
        /// </summary>
        public static long GetRowId(this GridView tablo)
        {
            if (tablo.FocusedRowHandle > -1)
            {
                // ÖNEMLİ: (long) direkt cast KULLANILMAZ!
                // Ana tablolarda Id = long, hareket tablolarında Id = int (identity).
                // Boxed int → (long) unboxing InvalidCastException fırlatır.
                // Convert.ToInt64 her iki tipte de güvenli çalışır.
                var value = tablo.GetFocusedRowCellValue("Id");
                return value == null ? -1 : System.Convert.ToInt64(value);
            }

            Messages.KartSecmemeUyariMesaji();
            return -1;
        }

        /// <summary>
        /// Odaklanmış grid satırının belirtilen kolon Id değerini döndürür.
        /// Alt tablolarda (kalem grid) farklı id kolonları için kullanılır.
        /// Kullanım: var stokId = tablo.GetRowCellId(colStokId);
        /// </summary>
        public static long GetRowCellId(this GridView tablo, GridColumn idColumn)
        {
            // (long?) boxed cast da aynı tuzağa düşer — Convert.ToInt64 güvenli.
            // Kolon int (hareket tablosu FK) veya long (ana tablo FK) olabilir.
            var value = tablo.GetRowCellValue(tablo.FocusedRowHandle, idColumn);
            return value == null || value == System.DBNull.Value
                ? -1
                : System.Convert.ToInt64(value);
        }

        /// <summary>
        /// Odaklanmış grid satırını belirtilen DTO tipiyle döndürür.
        /// Kullanım: var entity = tablo.GetRow&lt;CariL&gt;();
        /// </summary>
        /// <typeparam name="T">Grid'in DataSource DTO tipi (CariL, StokL vb.)</typeparam>
        /// <param name="mesajVer">Seçili satır yoksa uyarı gösterilsin mi?</param>
        public static T GetRow<T>(this GridView tablo, bool mesajVer = true)
        {
            if (tablo.FocusedRowHandle > -1)
                return (T)tablo.GetRow(tablo.FocusedRowHandle);

            if (mesajVer)
                Messages.KartSecmemeUyariMesaji();

            return default(T);
        }

        /// <summary>
        /// Belirtilen rowHandle'a göre DTO döndürür.
        /// Kullanım: var entity = tablo.GetRow&lt;SiparisKalemleriS&gt;(rowHandle);
        /// </summary>
        public static T GetRow<T>(this GridView tablo, int rowHandle)
        {
            if (tablo.FocusedRowHandle > -1)
                return (T)tablo.GetRow(rowHandle);

            Messages.KartSecmemeUyariMesaji();
            return default(T);
        }

        /// <summary>
        /// Grid üzerinde belirli bir kolon değerine göre satıra odaklanır.
        /// Kaydet/Güncelle sonrasında eski satıra geri dönmek için kullanılır.
        /// Kullanım: tablo.RowFocus("CariAdi", "Ahmet Tekstil");
        /// </summary>
        public static void RowFocus(this GridView tablo, string aranacakKolon, object aranacakDeger)
        {
            var rowHandle = 0;

            for (int i = 0; i < tablo.RowCount; i++)
            {
                var bulunanDeger = tablo.GetRowCellValue(i, aranacakKolon);
                if (aranacakDeger.Equals(bulunanDeger))
                    rowHandle = i;
            }

            tablo.Focus();
            tablo.FocusedRowHandle = rowHandle;
        }

        /// <summary>
        /// Grid'i belirtilen rowHandle'a göre odaklar.
        /// Son satırda isek, aynı satırda; değilse bir öncekinde kalır (silme sonrası için).
        /// </summary>
        public static void RowFocus(this GridView tablo, int rowHandle)
        {
            if (rowHandle <= 0) return;

            if (rowHandle == tablo.RowCount - 1)
                tablo.FocusedRowHandle = rowHandle;
            else
                tablo.FocusedRowHandle = rowHandle - 1;
        }

        /// <summary>
        /// Alt tablo grid'ini yeniler, Delete flag'i true olan satırları gizler.
        /// SiparisKalemleriiBll ile çalışan kalem grid'lerinde kullanılır.
        /// </summary>
        public static void RefleshDataSource(this GridView tablo)
        {
            var source = tablo.DataController.ListSource.Cast<IBaseHareketEntity>().ToList();

            // Silinecek satır yoksa yenilemeye gerek yok
            if (!source.Any(x => x.Delete)) return;

            var rowHandle = tablo.FocusedRowHandle;

            // Delete flag'i true olan satırları filtreleyerek gizle
            tablo.CustomRowFilter += Tablo_CustomRowFilter;
            tablo.RefreshData();
            tablo.CustomRowFilter -= Tablo_CustomRowFilter;

            // Odak konumunu koru
            tablo.RowFocus(rowHandle);

            // Yerel event handler — silinmiş satırları gizler
            void Tablo_CustomRowFilter(object sender, DevExpress.XtraGrid.Views.Base.RowFilterEventArgs e)
            {
                var entity = source[e.ListSourceRow];
                if (entity == null) return;
                if (!entity.Delete) return;

                e.Visible = false;
                e.Handled = true;
            }
        }

        /// <summary>
        /// IEnumerable hareket entity listesini BindingList'e dönüştürür.
        /// DevExpress grid DataSource olarak BindingList gerektirir.
        /// Kullanım: tablo.DataSource = bll.List(...).ToBindingList&lt;SiparisKalemleriS&gt;();
        /// </summary>
        public static BindingList<T> ToBindingList<T>(this IEnumerable<BaseHareketEntity> list)
        {
            return new BindingList<T>((IList<T>)list);
        }

        /// <summary>
        /// RowCellEnabled — grid hücre odak sorununu çözer.
        /// Satır değişiminde hücre seçim durumunu sıfırlar.
        /// </summary>
        public static void RowCellEnabled(this GridView tablo)
        {
            var rowHandle = tablo.FocusedRowHandle;
            tablo.FocusedRowHandle = 0;
            tablo.ClearSelection();
            tablo.FocusedRowHandle = rowHandle;
        }

        // ── 2. Yetki Kontrolü ────────────────────────────────────────────────

        /// <summary>
        /// Aktif kullanıcının belirtilen kart türü için yetkisini kontrol eder.
        /// AnaForm.KullaniciId == 0 ise (geliştirici modu) her zaman true döner.
        ///
        /// Öncelik sırası:
        ///  1. KullaniciYetkileri — bu kullanıcı için bu KartTuru'da KİŞİYE ÖZEL
        ///     bir satır varsa (bkz. KullaniciEditForm'daki yetki matrisi),
        ///     kullanıcının Rol'üne hiç bakılmadan DOĞRUDAN bu satır kullanılır.
        ///     Böylece bir şube yöneticisi, oluşturduğu kullanıcıya yönetici
        ///     onayı beklemeden ekran bazında ince taneli yetki verebilir.
        ///  2. RolYetkileri — KullaniciYetkileri'nde satır yoksa eskisi gibi
        ///     kullanıcının Rol'üne düşülür (fallback, davranış değişmedi).
        ///
        /// RolYetkileri/KullaniciYetkileri.Gorebilir/Ekleyebilir/Degistirebilir/
        /// Silebilir byte tipindedir — karşılaştırma == 1 ile yapılır.
        /// Kullanım: KartTuru.Cari.YetkiKontrolu(YetkiTuru.Ekleyebilir)
        /// </summary>
        public static bool YetkiKontrolu(this KartTuru kartTuru, YetkiTuru yetkiTuru)
        {
            // KullaniciId == 0 ise geliştirici/test modu — yetki atla
            if (AnaForm.KullaniciId == 0) return true;

            byte? gorebilir = null, ekleyebilir = null, degistirebilir = null, silebilir = null;

            using (var kullaniciBll = new KullaniciYetkileriBll())
            {
                var kisiyeOzel = kullaniciBll.KullaniciYetkisi(AnaForm.KullaniciId, kartTuru);
                if (kisiyeOzel != null)
                {
                    gorebilir = kisiyeOzel.Gorebilir;
                    ekleyebilir = kisiyeOzel.Ekleyebilir;
                    degistirebilir = kisiyeOzel.Degistirebilir;
                    silebilir = kisiyeOzel.Silebilir;
                }
            }

            if (gorebilir == null)
            {
                using (var rolBll = new RolYetkileriBll())
                {
                    var rolYetkisi = rolBll.RolYetkisi(AnaForm.KullaniciRolId, kartTuru)
                                            ?.EntityConvert<RolYetkileri>();
                    gorebilir = rolYetkisi?.Gorebilir;
                    ekleyebilir = rolYetkisi?.Ekleyebilir;
                    degistirebilir = rolYetkisi?.Degistirebilir;
                    silebilir = rolYetkisi?.Silebilir;
                }
            }

            var result = false;

            // Yetki alanları byte tipindedir: 1 = yetkili, 0 = yetkisiz
            switch (yetkiTuru)
            {
                case YetkiTuru.Gorebilir:
                    result = gorebilir == 1;
                    break;
                case YetkiTuru.Ekleyebilir:
                    result = ekleyebilir == 1;
                    break;
                case YetkiTuru.Degistirebilir:
                    result = degistirebilir == 1;
                    break;
                case YetkiTuru.Silebilir:
                    result = silebilir == 1;
                    break;
                default:
                    break;
            }

            if (!result)
                Messages.UyariMesaji("Bu İşlem İçin Yetkiniz Bulunmamaktadır.");

            return result;
        }

        /// <summary>
        /// Aktif kullanıcının belirtilen kart türü için belirtilen şubeye
        /// erişimi olup olmadığını kontrol eder. AnaForm.KullaniciId == 0 ise
        /// (geliştirici modu) her zaman true döner. Kullanıcının o kart türü
        /// için hiç KullaniciBirimYetkileri kaydı yoksa kısıtlama YOK sayılır
        /// (tüm şubeler serbest) — yalnızca en az bir kayıt varsa, kullanıcı
        /// SADECE o kayıtlardaki şubelere erişebilir.
        ///
        /// NOT: Bu metod altyapı olarak hazırdır (KullaniciBirimYetkileriListForm
        /// ile kayıtlar oluşturulabilir) ancak henüz hiçbir List()/Listele()
        /// çağrısına bağlanmamıştır — uygulamada gerçek bir giriş (login) ekranı
        /// olmadığından (AnaForm.KullaniciId her zaman 0) şu an etkin bir
        /// kullanımı yok, bkz. YetkiKontrolu() ile aynı bypass deseni. Gerçek
        /// giriş eklendiğinde, şube bazlı kısıtlama gereken listelerde
        /// (örn. CariListForm.Listele()) filtre olarak eklenmesi gerekir.
        /// </summary>
        public static bool SubeYetkiKontrolu(this KartTuru kartTuru, long subeId)
        {
            if (AnaForm.KullaniciId == 0) return true;

            using (var bll = new KullaniciBirimYetkileriBll())
            {
                var izinliSubeler = bll.KullaniciSubeleri(AnaForm.KullaniciId, kartTuru).ToList();
                return !izinliSubeler.Any() || izinliSubeler.Contains(subeId);
            }
        }

        /// <summary>
        /// EditForm açılmadan önce Ekle/Değiştir yetkisini kontrol eder.
        /// ShowEditForms.ShowDialogEditForms() içinden otomatik çağrılır.
        /// id = 0 → Ekleme yetkisi, id > 0 → Değiştirme yetkisi kontrol edilir.
        /// </summary>
        public static bool EditFormYetkiKontrolu(long id, KartTuru kartTuru)
        {
            var islemTuru = id > 0 ? IslemTuru.EntityUpdate : IslemTuru.EntityInsert;

            switch (islemTuru)
            {
                case IslemTuru.EntityInsert when !kartTuru.YetkiKontrolu(YetkiTuru.Ekleyebilir):
                    return false;
                case IslemTuru.EntityUpdate when !kartTuru.YetkiKontrolu(YetkiTuru.Degistirebilir):
                    return false;
            }

            return true;
        }

        // ── 3. Buton Durum Yönetimi ───────────────────────────────────────────

        /// <summary>
        /// oldEntity ile currentEntity karşılaştırarak hangi alanda değişim olduğunu bulur.
        /// byte[] alanlar boyut, SecureString alanlar içerik, diğerleri değer eşitliği ile karşılaştırılır.
        /// Navigation property koleksiyonları (ICollection&lt;&gt;) atlanır.
        /// </summary>
        private static VeriDegisimYeri VeriDegisimYeriGetir<T>(T oldEntity, T currentEntity)
        {
            foreach (var prop in currentEntity.GetType().GetProperties())
            {
                // Navigation property koleksiyonlarını atla
                if (prop.PropertyType.Namespace == "System.Collections.Generic") continue;

                var currentValue = prop.GetValue(currentEntity) ?? string.Empty;
                var oldValue = prop.GetValue(oldEntity) ?? string.Empty;

                if (prop.PropertyType == typeof(byte[]))
                {
                    // byte[] karşılaştırması — resim ve şablon alanları için
                    if (string.IsNullOrEmpty(oldValue.ToString()))
                        oldValue = new byte[] { 0 };
                    if (string.IsNullOrEmpty(currentValue.ToString()))
                        currentValue = new byte[] { 0 };

                    if (((byte[])oldValue).Length != ((byte[])currentValue).Length)
                        return VeriDegisimYeri.Alan;
                }
                else if (prop.PropertyType == typeof(SecureString))
                {
                    // SecureString içerik karşılaştırması — şifre alanları için
                    var oldStr = ((SecureString)oldValue).ConvertToUnSecureString();
                    var curStr = ((SecureString)currentValue).ConvertToUnSecureString();

                    if (!oldStr.Equals(curStr))
                        return VeriDegisimYeri.Alan;
                }
                else if (!currentValue.Equals(oldValue))
                {
                    return VeriDegisimYeri.Alan;
                }
            }

            return VeriDegisimYeri.VeriDegisimiYok;
        }

        /// <summary>
        /// Yeni/Kaydet/GeriAl/Sil butonlarını entity değişim durumuna göre günceller.
        /// Değişiklik varsa: Kaydet + GeriAl aktif, Yeni + Sil pasif.
        /// Değişiklik yoksa: Kaydet + GeriAl pasif, Yeni + Sil aktif.
        /// BaseEditForm.Control_Leave eventinde çağrılır.
        /// </summary>
        public static void ButtonEnabledDurumu<T>(
            BarButtonItem btnYeni,
            BarButtonItem btnKaydet,
            BarButtonItem btnGeriAl,
            BarButtonItem btnSil,
            T oldEntity,
            T currentEntity)
        {
            var veriDegisimYeri = VeriDegisimYeriGetir(oldEntity, currentEntity);
            var butonEnabledDurumu = veriDegisimYeri == VeriDegisimYeri.Alan;

            btnKaydet.Enabled = butonEnabledDurumu;
            btnGeriAl.Enabled = butonEnabledDurumu;
            btnSil.Enabled = !butonEnabledDurumu;
            btnYeni.Enabled = !butonEnabledDurumu;
        }

        /// <summary>
        /// Tüm butonları pasif yapar.
        /// Form ilk yüklenirken veya kayıt tamamlanınca çağrılır.
        /// </summary>
        public static void ButtonEnabledDurumu(
            BarButtonItem btnYeni,
            BarButtonItem btnKaydet,
            BarButtonItem btnGeriAl,
            BarButtonItem btnSil)
        {
            btnKaydet.Enabled = false;
            btnGeriAl.Enabled = false;
            btnSil.Enabled = false;
            btnYeni.Enabled = false;
        }

        /// <summary>
        /// Alt tablo değişikliğini de dikkate alarak buton durumunu günceller.
        /// tableValueChanged true ise alt tabloda değişiklik var demektir.
        /// Fatura/sipariş gibi hem üst form hem alt tablo içeren formlarda kullanılır.
        /// </summary>
        public static void ButtonEnabledDurumu<T>(
            BarButtonItem btnYeni,
            BarButtonItem btnKaydet,
            BarButtonItem btnGeriAl,
            BarButtonItem btnSil,
            T oldEntity,
            T currentEntity,
            bool tableValueChanged)
        {
            // Alt tabloda değişiklik varsa Tablo, yoksa entity karşılaştırması
            var veriDegisimYeri = tableValueChanged
                ? VeriDegisimYeri.Tablo
                : VeriDegisimYeriGetir(oldEntity, currentEntity);

            var butonEnabledDurumu = veriDegisimYeri == VeriDegisimYeri.Alan
                                  || veriDegisimYeri == VeriDegisimYeri.Tablo;

            btnKaydet.Enabled = butonEnabledDurumu;
            btnGeriAl.Enabled = butonEnabledDurumu;
            btnSil.Enabled = !butonEnabledDurumu;
            btnYeni.Enabled = !butonEnabledDurumu;
        }

        /// <summary>
        /// Kaydet/FarklıKaydet/Sil buton durumunu günceller.
        /// FarklıKaydet: yeni kayıt ekleme (Insert) modunda pasif, güncellemede aktif.
        /// </summary>
        public static void ButtonEnabledDurumu<T>(
            BarButtonItem btnKaydet,
            BarButtonItem btnFarkliKaydet,
            BarButtonItem btnSil,
            IslemTuru islemTuru,
            T oldEntity,
            T currentEntity)
        {
            var veriDegisimYeri = VeriDegisimYeriGetir(oldEntity, currentEntity);
            var butonEnabledDurumu = veriDegisimYeri == VeriDegisimYeri.Alan;

            btnKaydet.Enabled = butonEnabledDurumu;
            // FarklıKaydet sadece güncelleme modunda aktif
            btnFarkliKaydet.Enabled = islemTuru != IslemTuru.EntityInsert;
            btnSil.Enabled = !butonEnabledDurumu;
        }

        /// <summary>
        /// Alt tablo (BaseTablo türevi) için sadece Kaydet ve GeriAl buton durumunu günceller.
        /// tableValueChanged true ise her iki buton da aktif olur.
        /// </summary>
        public static void ButtonEnabledDurumu(
            BarButtonItem btnKaydet,
            BarButtonItem btnGeriAl,
            bool tableValueChanged)
        {
            btnKaydet.Enabled = tableValueChanged;
            btnGeriAl.Enabled = tableValueChanged;
        }

        // ── 4. Id Oluşturma ──────────────────────────────────────────────────

        /// <summary>
        /// Yeni kayıt için tarih-saat tabanlı benzersiz Id üretir.
        /// Format: YYYYAAGGSSddssmmm + 2 rasgele rakam = 18 haneli long.
        /// Güncelleme modunda mevcut entity.Id döner (değişmez).
        /// Kullanım: id = BaseIslemTuru.IdOlustur(oldEntity);
        /// </summary>
        public static long IdOlustur(this IslemTuru islemTuru, BaseEntity selectedEntity)
        {
            // Güncelleme ise mevcut Id kullan
            if (islemTuru == IslemTuru.EntityUpdate)
                return selectedEntity.Id;

            // Yeni kayıt — tarih-saat tabanlı benzersiz Id üret
            string SifirEkle(string deger)
            {
                if (deger.Length == 1)
                    return "0" + deger;
                return deger;
            }

            string UcBasamakYap(string deger)
            {
                switch (deger.Length)
                {
                    case 1: return "00" + deger;
                    case 2: return "0" + deger;
                    default: return deger;
                }
            }

            var now = DateTime.Now;
            var yil = now.Year.ToString();
            var ay = SifirEkle(now.Month.ToString());
            var gun = SifirEkle(now.Day.ToString());
            var saat = SifirEkle(now.Hour.ToString());
            var dakika = SifirEkle(now.Minute.ToString());
            var saniye = SifirEkle(now.Second.ToString());
            var milisaniye = UcBasamakYap(now.Millisecond.ToString());
            var random = SifirEkle(new Random().Next(0, 99).ToString()); // Çakışmayı önler

            var idStr = yil + ay + gun + saat + dakika + saniye + milisaniye + random;
            return long.Parse(idStr);
        }

        // ── 5. Kontrol Yönetimi ───────────────────────────────────────────────

        /// <summary>
        /// MyButtonEdit'e bağlı diğer kontrolün aktif/pasif durumunu yönetir.
        /// Örn: Banka seçilmeden Banka Şubesi seçilemesin.
        /// Kullanım: txtBanka.ControlEnabledChange(txtBankaSube);
        /// </summary>
        public static void ControlEnabledChange(this MyButtonEdit baseEdit, Control prmEdit)
        {
            switch (prmEdit)
            {
                case MyButtonEdit edt:
                    // Kaynak seçiliyse bağlı kontrol aktif, seçili değilse pasif ve temizle
                    edt.Enabled = baseEdit.Id.HasValue && baseEdit.Id > 0;
                    edt.Id = null;
                    edt.EditValue = null;
                    break;
            }
        }

        /// <summary>
        /// LayoutGroup içine kontrol ekler — MyDataLayoutControl table layout modu için.
        /// Kullanım: grup.LayoutControlInsert(txtCari, columnIndex:1, rowIndex:0, columnSpan:1, rowSpan:1);
        /// </summary>
        public static void LayoutControlInsert(
            this LayoutGroup grup,
            Control control,
            int columnIndex,
            int rowIndex,
            int columnSpan,
            int rowSpan)
        {
            var item = new LayoutControlItem
            {
                Control = control,
                Parent = grup
            };

            item.OptionsTableLayoutItem.ColumnIndex = columnIndex;
            item.OptionsTableLayoutItem.RowIndex = rowIndex;
            item.OptionsTableLayoutItem.ColumnSpan = columnSpan;
            item.OptionsTableLayoutItem.RowSpan = rowSpan;
        }

        // ── 6. Alt Tablo Yönetimi ─────────────────────────────────────────────

        /// <summary>
        /// BaseTablo türevi UserControl'ü EditForm'a bağlar.
        /// Dock = Fill ile formu kaplar, OwnerForm referansı atar.
        /// Yalnızca lazy/sonradan oluşturulan tablolar için kullanılır
        /// (Designer'a doğrudan eklenen tablolarda gerek yoktur).
        /// Kullanım: siparisKalemleriTable.AddTable(this);
        /// </summary>
        public static BaseTablo AddTable(this BaseTablo tablo, BaseEditForm frm)
        {
            tablo.Dock = DockStyle.Fill;
            tablo.OwnerForm = frm;
            return tablo;
        }

        // ── 7. Resim İşlemleri ───────────────────────────────────────────────

        /// <summary>
        /// Dosya seçici diyalog ile kullanıcının resim seçmesini sağlar.
        /// Seçilen resim PNG formatında byte[] olarak döner.
        /// İptal edilirse null döner.
        /// </summary>
        public static byte[] ResimYukle()
        {
            var dialog = new OpenFileDialog
            {
                Title = "Resim Seç",
                Filter = "Resim Dosyaları (*.bmp,*.gif,*.jpg,*.png)" +
                                   "|*.bmp; *.gif; *.jpg; *.png" +
                                   "|Bmp Dosyaları|*.bmp" +
                                   "|Gif Dosyaları|*.gif" +
                                   "|Jpg Dosyaları|*.jpg" +
                                   "|Png Dosyaları|*.png",
                InitialDirectory = @"C:\"
            };

            if (dialog.ShowDialog() != DialogResult.OK) return null;

            // Seçilen dosyayı PNG formatında byte dizisine dönüştür
            using (var stream = new MemoryStream())
            {
                Image.FromFile(dialog.FileName).Save(stream, ImageFormat.Png);
                return stream.ToArray();
            }
        }

        // ── 8. Rapor İşlemleri ───────────────────────────────────────────────

        /// <summary>
        /// MemoryStream'den MyXtraReport nesnesi oluşturur.
        /// Veritabanından byte[] olarak yüklenen rapor şablonları için.
        /// Kullanım: var rapor = raporBytes.ByteToStream().StreamToReport();
        /// </summary>
        public static MyXtraReport StreamToReport(this MemoryStream stream)
        {
            return (MyXtraReport)XtraReport.FromStream(stream, true);
        }

        /// <summary>
        /// byte[] rapor verisini MemoryStream'e dönüştürür.
        /// Kullanım: var stream = raporBytes.ByteToStream();
        /// </summary>
        public static MemoryStream ByteToStream(this byte[] report)
        {
            return new MemoryStream(report);
        }

        /// <summary>
        /// XtraReport nesnesini MemoryStream'e kaydeder.
        /// Tasarlanan raporu veritabanına kaydetmeden önce kullanılır.
        /// Kullanım: var stream = rapor.ReportToStream();
        /// </summary>
        public static MemoryStream ReportToStream(this XtraReport rapor)
        {
            var stream = new MemoryStream();
            rapor.SaveLayout(stream);
            return stream;
        }

        // ── 9. Menü İşlemleri ────────────────────────────────────────────────

        /// <summary>
        /// Sağ tık popup menüsünü mouse konumunda gösterir.
        /// Kullanım: e.SagMenuGoster(sagMenu);
        /// </summary>
        public static void SagMenuGoster(this MouseEventArgs e, PopupMenu sagMenu)
        {
            if (e.Button != MouseButtons.Right) return;
            sagMenu.ShowPopup(Control.MousePosition);
        }

        /// <summary>
        /// Popup menüsünü mouse konumunda gösterir.
        /// Kullanım: e.ShowPopUpMenu(popUpMenu);
        /// </summary>
        public static void ShowPopUpMenu(this MouseEventArgs e, PopupMenu popUpMenu)
        {
            if (e.Button != MouseButtons.Right) return;
            popUpMenu.ShowPopup(Control.MousePosition);
        }

        /// <summary>
        /// Ribbon butonuna dropdown menü ekler.
        /// CheckDropDown modu ile hem tıklanabilir hem dropdown özellikli olur.
        /// Kullanım: btnDosyaAktar.CreateDropDownMenu(new[] { btnExcel, btnPdf });
        /// </summary>
        public static void CreateDropDownMenu(this BarButtonItem baseButton, BarItem[] buttonItems)
        {
            baseButton.ButtonStyle = BarButtonStyle.CheckDropDown;

            var popUpMenu = new PopupMenu();

            // Tüm alt butonları her zaman görünür yap
            buttonItems.ForEach(x => x.Visibility = BarItemVisibility.Always);

            popUpMenu.ItemLinks.AddRange(buttonItems);
            baseButton.DropDownControl = popUpMenu;
        }

        // ── 10. Yazıcı İşlemleri ─────────────────────────────────────────────

        /// <summary>
        /// Bilgisayarda kurulu tüm yazıcıların isimlerini listeler.
        /// TabloDokumParametreleri formunda yazıcı seçimi için kullanılır.
        /// </summary>
        public static List<string> YazicilariListele()
        {
            return PrinterSettings.InstalledPrinters.Cast<string>().ToList();
        }

        /// <summary>
        /// Sistemin varsayılan yazıcı adını döndürür.
        /// </summary>
        public static string DefaultYazici()
        {
            var settings = new PrinterSettings();
            return settings.PrinterName;
        }

        // ── 11. CheckedComboBox ───────────────────────────────────────────────

        /// <summary>
        /// MyCheckedComboBoxEdit'te işaretlenen öğelerin değerlerini döndürür.
        /// Kullanım: var seciliturler = cmbBirimTuru.CheckedComboBoxList&lt;BirimTuru&gt;();
        /// </summary>
        public static IEnumerable<T> CheckedComboBoxList<T>(this MyCheckedComboBoxEdit comboBox)
        {
            return comboBox.Properties.Items
                .Where(x => x.CheckState == CheckState.Checked)
                .Select(x => (T)x.Value);
        }

        // ── 12. Şifre İşlemleri ───────────────────────────────────────────────

        /// <summary>
        /// Verilen metni MD5 algoritması ile şifreler.
        /// Kullanım: var hash = sifre.Md5Sifrele();
        /// </summary>
        public static string Md5Sifrele(this string value)
        {
            var md5 = new MD5CryptoServiceProvider();
            var ba = Encoding.UTF8.GetBytes(value);
            ba = md5.ComputeHash(ba);
            var md5Sifre = BitConverter.ToString(ba).Replace("-", "");
            return md5Sifre;
        }

        // ── 13. Config İşlemleri ─────────────────────────────────────────────

        /// <summary>
        /// app.config'deki appSettings bölümüne değer yazar.
        /// Kullanım: GeneralFunctions.AppSettingsWrite("Theme", "Dark");
        /// </summary>
        public static void AppSettingsWrite(string key, string value)
        {
            var configuration = System.Configuration.ConfigurationManager.OpenExeConfiguration(System.Configuration.ConfigurationUserLevel.None);
            configuration.AppSettings.Settings[key].Value = value;
            configuration.Save(System.Configuration.ConfigurationSaveMode.Modified);
            System.Configuration.ConfigurationManager.RefreshSection("appSettings");
        }

        // ── 14. Bağlantı Yönetimi ─────────────────────────────────────────────

        /// <summary>
        /// SQL Server bağlantısını test eder.
        /// BaglantiAyarlariEditForm'da sunucu bilgilerini doğrulamak için kullanılır.
        /// genelMesajVer = true ise sadece genel hata mesajı gösterilir.
        /// </summary>
        public static bool BaglantiKontrolu(
            string server,
            SecureString kullaniciAdi,
            SecureString sifre,
            YetkilendirmeTuru yetkilendirmeTuru,
            bool genelMesajVer = false)
        {
            // Önce connection string'i oluştur ve test et
            CreateConnectionString(string.Empty, server, kullaniciAdi, sifre, yetkilendirmeTuru);

            using (var con = new SqlConnection(GetConnectionString()))
            {
                try
                {
                    if (con.ConnectionString == string.Empty) return false;
                    con.Open();
                    return true;
                }
                catch (SqlException ex)
                {
                    if (genelMesajVer)
                    {
                        Messages.HataMesaji("Server Bağlantı Ayarları Hatalıdır. Lütfen Kontrol Ediniz.");
                        return false;
                    }

                    switch (ex.Number)
                    {
                        case 18456:
                            Messages.HataMesaji("Server Kullanıcı Adı veya Şifresi Hatalıdır.");
                            break;
                        default:
                            Messages.HataMesaji(ex.Message);
                            break;
                    }
                }

                return false;
            }
        }

        /// <summary>
        /// SQL Server bağlantı dizesini oluşturur ve app.config'e yazar.
        /// Windows (IntegratedSecurity) ve SQL Server kimlik doğrulamasını destekler.
        /// </summary>
        /// <param name="initialCatalog">Veritabanı adı — boş string ile test bağlantısı yapılabilir</param>
        public static void CreateConnectionString(
            string initialCatalog,
            string server,
            SecureString kullaniciAdi,
            SecureString sifre,
            YetkilendirmeTuru yetkilendirmeTuru)
        {
            SqlConnectionStringBuilder builder = null;

            switch (yetkilendirmeTuru)
            {
                case YetkilendirmeTuru.SqlServer:
                    builder = new SqlConnectionStringBuilder
                    {
                        DataSource = server,
                        UserID = kullaniciAdi.ConvertToUnSecureString(),
                        Password = sifre.ConvertToUnSecureString(),
                        InitialCatalog = initialCatalog,
                        MultipleActiveResultSets = true
                    };
                    break;

                case YetkilendirmeTuru.Windows:
                    builder = new SqlConnectionStringBuilder
                    {
                        DataSource = server,
                        InitialCatalog = initialCatalog,
                        MultipleActiveResultSets = true,
                        IntegratedSecurity = true
                    };
                    break;
            }

            var configuration = System.Configuration.ConfigurationManager.OpenExeConfiguration(System.Configuration.ConfigurationUserLevel.None);

            // Geçersiz tür veya null gelirse boş bağlantı yaz
            if (builder == null)
            {
                builder = new SqlConnectionStringBuilder
                {
                    DataSource = string.Empty,
                    UserID = string.Empty,
                    Password = string.Empty,
                    InitialCatalog = string.Empty
                };
            }

            // ToptanSatisContext bağlantısını güncelle
            configuration.ConnectionStrings
                .ConnectionStrings["ToptanSatisContext"]
                .ConnectionString = builder.ConnectionString;

            configuration.Save(System.Configuration.ConfigurationSaveMode.Modified);
            System.Configuration.ConfigurationManager.GetSection("connectionStrings");
            System.Configuration.ConfigurationManager.RefreshSection("connectionStrings");
        }

        /// <summary>
        /// app.config'den ToptanSatisContext bağlantı dizesini okur.
        /// </summary>
        public static string GetConnectionString()
        {
            return System.Configuration.ConfigurationManager
                .ConnectionStrings["ToptanSatisContext"]
                .ConnectionString;
        }

        /// <summary>
        /// Buluta senkronizasyon için KULLANICININ KENDİSİNİN girdiği ikinci
        /// (opsiyonel) bağlantı dizesini oluşturur ve app.config'e yazar.
        /// CreateConnectionString ile aynı desen, ama "ToptanSatisContext_Bulut"
        /// anahtarına yazar — yerel bağlantıyı ASLA etkilemez.
        /// </summary>
        public static void CreateBulutConnectionString(
            string initialCatalog,
            string server,
            SecureString kullaniciAdi,
            SecureString sifre,
            YetkilendirmeTuru yetkilendirmeTuru)
        {
            SqlConnectionStringBuilder builder = null;

            switch (yetkilendirmeTuru)
            {
                case YetkilendirmeTuru.SqlServer:
                    builder = new SqlConnectionStringBuilder
                    {
                        DataSource = server,
                        UserID = kullaniciAdi.ConvertToUnSecureString(),
                        Password = sifre.ConvertToUnSecureString(),
                        InitialCatalog = initialCatalog,
                        MultipleActiveResultSets = true
                    };
                    break;

                case YetkilendirmeTuru.Windows:
                    builder = new SqlConnectionStringBuilder
                    {
                        DataSource = server,
                        InitialCatalog = initialCatalog,
                        MultipleActiveResultSets = true,
                        IntegratedSecurity = true
                    };
                    break;
            }

            var configuration = System.Configuration.ConfigurationManager.OpenExeConfiguration(System.Configuration.ConfigurationUserLevel.None);

            if (builder == null)
            {
                builder = new SqlConnectionStringBuilder
                {
                    DataSource = string.Empty,
                    UserID = string.Empty,
                    Password = string.Empty,
                    InitialCatalog = string.Empty
                };
            }

            configuration.ConnectionStrings
                .ConnectionStrings["ToptanSatisContext_Bulut"]
                .ConnectionString = builder.ConnectionString;

            configuration.Save(System.Configuration.ConfigurationSaveMode.Modified);
            System.Configuration.ConfigurationManager.RefreshSection("connectionStrings");
        }

        /// <summary>
        /// app.config'den bulut bağlantı dizesini okur. Kullanıcı hiç
        /// yapılandırmadıysa (varsayılan durum) boş string döner — bu, sistemin
        /// tamamen local çalışmaya devam ettiği anlamına gelir.
        /// </summary>
        public static string GetBulutConnectionString()
        {
            return System.Configuration.ConfigurationManager
                .ConnectionStrings["ToptanSatisContext_Bulut"]
                ?.ConnectionString ?? string.Empty;
        }

        /// <summary>
        /// Bulut SQL Server bağlantısını test eder — BulutBaglantiAyarlariForm'da
        /// kullanılır. BaglantiKontrolu ile aynı desen, bulut anahtarına yazar.
        /// </summary>
        public static bool BulutBaglantiKontrolu(
            string server,
            SecureString kullaniciAdi,
            SecureString sifre,
            YetkilendirmeTuru yetkilendirmeTuru,
            bool genelMesajVer = false)
        {
            CreateBulutConnectionString(string.Empty, server, kullaniciAdi, sifre, yetkilendirmeTuru);

            using (var con = new SqlConnection(GetBulutConnectionString()))
            {
                try
                {
                    if (con.ConnectionString == string.Empty) return false;
                    con.Open();
                    return true;
                }
                catch (SqlException ex)
                {
                    if (genelMesajVer)
                    {
                        Messages.HataMesaji("Bulut Sunucu Bağlantı Ayarları Hatalıdır. Lütfen Kontrol Ediniz.");
                        return false;
                    }

                    switch (ex.Number)
                    {
                        case 18456:
                            Messages.HataMesaji("Bulut Sunucu Kullanıcı Adı veya Şifresi Hatalıdır.");
                            break;
                        default:
                            Messages.HataMesaji(ex.Message);
                            break;
                    }
                }

                return false;
            }
        }

        /// <summary>
        /// app.config bölümlerini şifreler (DataProtectionConfigurationProvider).
        /// connectionStrings bölümünü şifrelemek için kullanılır.
        /// Kullanım: GeneralFunctions.EncryptConfigFile(configPath, "connectionStrings");
        /// </summary>
        public static void EncryptConfigFile(string configFileName, params string[] sectionName)
        {
            var configuration = System.Configuration.ConfigurationManager.OpenExeConfiguration(configFileName);

            foreach (var x in sectionName)
            {
                var section = configuration.GetSection(x);

                // Zaten şifreli ise tekrar şifreleme
                if (section.SectionInformation.IsProtected)
                    return;
                else
                    section.SectionInformation.ProtectSection("DataProtectionConfigurationProvider");

                section.SectionInformation.ForceSave = true;
                configuration.Save();
            }
        }

        // ── 15. Mail Gönderme ─────────────────────────────────────────────────

        /// <summary>
        /// Kullanıcı adı/şifre bilgilerini MailParametre'de kayıtlı SMTP hesabı
        /// üzerinden verilen e-postaya gönderir. MailParametre kaydı yoksa
        /// hata mesajı gösterip false döner.
        /// </summary>
        public static bool SifreMailiGonder(
            this string kullaniciAdi,
            string rol,
            string email,
            SecureString secureSifre,
            SecureString secureGizliKelime)
        {
            using (var bll = new MailParametreBll())
            {
                var entity = (MailParametre)bll.Single(null);

                if (entity == null)
                {
                    Messages.HataMesaji(
                        "E-Posta Gönderilemedi.\n" +
                        "Kurumun E-Posta Parametreleri Girilmemiş.\n" +
                        "Lütfen Kontrol Edip Tekrar Deneyiniz.");
                    return false;
                }

                // SMTP istemcisini mail parametrelerine göre yapılandır
                var client = new SmtpClient
                {
                    Port = entity.PortNo,
                    Host = entity.Host,
                    EnableSsl = entity.SslKullan == EvetHayir.Evet,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(
                        entity.Email,
                        entity.Sifre.Decrypt(entity.Id + entity.Kod))
                };

                var gizliKelimeSatiri = secureGizliKelime != null && secureGizliKelime.Length > 0
                    ? $"<b>Gizli Kelime    : </b> {secureGizliKelime.ConvertToUnSecureString()}<br/>"
                    : string.Empty;

                var messages = new MailMessage
                {
                    From = new MailAddress(entity.Email, "ToptanSatiş Programı"),
                    Subject = "ToptanSatiş Programı Kullanıcı Bilgileri",
                    IsBodyHtml = true,
                    Body =
                        "ToptanSatiş Programına Giriş İçin Gereken Kullanıcı Adı ve Şifre Bilgileri Aşağıdadır.<br/>" +
                        "Lütfen Programa Giriş Yaptıktan Sonra Bu Bilgileri Değiştiriniz.<br/><br/>" +
                        $"<b>Kullanıcı Adı   : </b> {kullaniciAdi}<br/>" +
                        $"<b>Yetki Türü      : </b> {rol}<br/>" +
                        $"<b>Şifre           : </b> {secureSifre.ConvertToUnSecureString()}<br/>" +
                        gizliKelimeSatiri
                };
                messages.To.Add(email);

                try
                {
                    Cursor.Current = Cursors.WaitCursor;
                    client.Send(messages);
                    Cursor.Current = Cursors.Default;
                    return true;
                }
                catch (Exception ex)
                {
                    Cursor.Current = Cursors.Default;
                    Messages.HataMesaji(ex.Message);
                    return false;
                }
            }
        }
    }
}