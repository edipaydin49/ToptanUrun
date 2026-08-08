using System;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// Belge eki grid listesi DTO'su — BelgeEkleriForm tarafından kullanılır.
    /// </summary>
    public class BelgeEkiL
    {
        public long Id { get; set; }
        public string DosyaAdi { get; set; }
        public string DosyaYolu { get; set; }
        public DateTime YuklemeTarihi { get; set; }
        public string KullaniciAdi { get; set; }
    }
}
