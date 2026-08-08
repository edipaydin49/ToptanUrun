// =============================================================================
// DOSYA   : KullaniciParametre.cs
// KATMAN  : ToptanSatisTakip.Model / Entities
// AMAÇ    : Kullanıcıya özel uygulama ayar kartı.
//           Her kullanıcının tek bir parametre kaydı bulunur.
//           Varsayılan kasa/banka hesabı, DevExpress grid renkleri ve
//           arka plan resmi bu kartta saklanır.
//           Kullanıcı ilk girişinde otomatik oluşturulur.
// BAĞIMLI : Kullanici, BankaHesap, Kasa entity'lerine bağlıdır.
// =============================================================================

using System.ComponentModel.DataAnnotations.Schema;
using System.Drawing;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    /// <summary>
    /// Kullanıcı parametre kartı.
    /// Kullanıcı bazlı uygulama ayarlarını veritabanında saklar.
    /// BaseEntity türevi olduğundan her kullanıcıya ait tek kayıt bulunur.
    /// </summary>
    public class KullaniciParametre : BaseEntity
    {
        /// <summary>
        /// Parametrenin ait olduğu kullanıcı Id'si.
        /// Her kullanıcının yalnızca bir parametre kaydı olabilir.
        /// </summary>
        public long KullaniciId { get; set; }

        /// <summary>
        /// Makbuz formunda varsayılan olarak seçilecek banka hesabı Id'si.
        /// Null ise makbuz formunda hesap seçimi zorunludur.
        /// </summary>
        public long? DefaultBankaHesapId { get; set; }

        /// <summary>
        /// Makbuz formunda varsayılan olarak seçilecek kasa Id'si.
        /// Null ise makbuz formunda kasa seçimi zorunludur.
        /// </summary>
        public long? DefaultKasaHesapId { get; set; }

        /// <summary>
        /// Raporları onay almadan kapatma ayarı.
        /// true = Rapor ekranı kapatılırken onay sorulmaz.
        /// false = Rapor ekranı kapatılırken onay istenir.
        /// </summary>
        public bool RaporlariOnayAlmadanKapat { get; set; }

        /// <summary>
        /// DevExpress XtraGrid tablo başlığı (caption) yazı rengi.
        /// ARGB int değeri olarak saklanır.
        /// Varsayılan: Maroon (koyu kırmızı).
        /// </summary>
        public int TableViewCaptionForeColor { get; set; } = Color.Maroon.ToArgb();

        /// <summary>
        /// DevExpress XtraGrid kolon başlığı yazı rengi.
        /// ARGB int değeri olarak saklanır.
        /// Varsayılan: Maroon (koyu kırmızı).
        /// </summary>
        public int TableColumnHeaderForeColor { get; set; } = Color.Maroon.ToArgb();

        /// <summary>
        /// DevExpress XtraGrid band panel yazı rengi.
        /// ARGB int değeri olarak saklanır.
        /// Varsayılan: DarkBlue (koyu mavi).
        /// </summary>
        public int TableBandPanelForeColor { get; set; } = Color.DarkBlue.ToArgb();

        /// <summary>
        /// Ana form arka plan resmi.
        /// byte[] olarak veritabanında saklanır.
        /// Null ise varsayılan arka plan gösterilir.
        /// </summary>
        [Column(TypeName = "image")]
        public byte[] ArkaPlanResim { get; set; }

        // ── Navigation Property'ler ───────────────────────────────────────────────

        /// <summary>Parametrenin ait olduğu kullanıcı.</summary>
        public Kullanici Kullanici { get; set; }

        /// <summary>Varsayılan banka hesabı — null olabilir.</summary>
        public BankaHesap DefaultBankaHesap { get; set; }

        /// <summary>Varsayılan kasa hesabı — null olabilir.</summary>
        public Kasa DefaultKasaHesap { get; set; }
    }
}