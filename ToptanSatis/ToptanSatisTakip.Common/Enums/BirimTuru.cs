using System.ComponentModel;

namespace ToptanSatisTakip.Common.Enums
{
    /// <summary>
    /// Stok birim türleri. İlk 5 değer Tayt/Pijama toptan satışına özel
    /// (Adet, 12/15/50'li paket, çuval); 6'dan itibaren genel amaçlı birimler
    /// eklendi — ürün yelpazesi genişledikçe kullanılabilir.
    /// YENİ BİRİM EKLENECEKSE: mevcut değerleri değiştirme, sona ekle
    /// (byte olarak DB'de saklanıyor, mevcut kayıtlar bozulmasın).
    /// </summary>
    public enum BirimTuru : byte
    {
        [Description("Adet")]
        Adet = 1,
        [Description("Paket (12'li - Pijama)")]
        PaketOnIki = 2,
        [Description("Paket (15'li - Pijama)")]
        PaketOnBes = 3,
        [Description("Paket (50'li - Tayt)")]
        PaketElli = 4,
        [Description("Çuval (~45 Paket - Pijama)")]
        Cuval = 5,
        [Description("Koli")]
        Koli = 6,
        [Description("Kilogram")]
        Kilogram = 7,
        [Description("Metre")]
        Metre = 8,
        [Description("Çift")]
        Cift = 9

    }
}
