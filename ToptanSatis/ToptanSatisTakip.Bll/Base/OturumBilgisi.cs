namespace ToptanSatisTakip.Bll.Base
{
    /// <summary>
    /// Oturum açan kullanıcının kimliğini Bll katmanına taşıyan basit statik
    /// depo. UI.Win.GeneralForms.AnaForm.KullaniciId ile eş zamanlı (GirisForm
    /// başarılı girişte ikisini birden atar) — BaseBll gibi UI katmanına
    /// bağımlı olamayan sınıfların "işlemi yapan kullanıcı kim" bilgisine
    /// parametre eklemeden erişebilmesi için var (bkz. BaseBll.
    /// IslemGunluguKaydet).
    /// </summary>
    public static class OturumBilgisi
    {
        public static long KullaniciId { get; set; }

        /// <summary>
        /// Oturum açan kullanıcının atandığı şube — null ise kullanıcı TÜM
        /// şubelerin verisini görebilir (yönetici). Değer atanmışsa, işlem
        /// listeleyen Bll.List() metodları (Sipariş/İrsaliye/Fatura/Makbuz/
        /// KasaHareketleri/CariEkstre/StokHareketleri) sonucu bu şubeyle
        /// sınırlar — bkz. Kullanici.SubeId, GirisForm.
        /// </summary>
        public static long? SubeId { get; set; }

        /// <summary>
        /// Şubeye kilitli kullanıcının (SubeId dolu), sadece kendi şubesi
        /// adına kayıt oluşturup/güncelleyebilmesini SUNUCU (Bll) tarafında
        /// da garanti eder — arayüzdeki alan kilidi (bkz. SiparisEditForm,
        /// SatinAlmaSiparisEditForm vb.) tek başına yeterli değildir, çünkü
        /// arayüz atlanıp doğrudan Bll çağrılırsa hiçbir engel kalmaz.
        /// Yönetici (SubeId == null) için her zaman true döner.
        /// </summary>
        public static bool SubeUyumluMu(long kayitSubeId)
        {
            return !SubeId.HasValue || SubeId.Value == kayitSubeId;
        }
    }
}
