using System.ComponentModel;

namespace ToptanSatisTakip.Common.Enums
{
    /// <summary>
    /// Ürünlerin nasıl paketlendiğini tanımlar.
    /// Pijama: S-M-L-XL karışık, her bedenden 1 veya 2 adet → 12'li paket
    /// Tayt: Standart beden → minimum 50'li paket
    /// </summary>
    public enum PaketlemeTuru : byte
    {
        [Description("Tek Beden Paket (Tayt 50'li)")]
        TekBedenPaket = 1,
        [Description("Karışık Beden Paket (Pijama 12'li)")]
        KarisikBedenPaket = 2,
        [Description("Çuval (Pijama ~45 Paket)")]
        Cuval = 3,
        [Description("Çuval (Pijama 15'li Paket)")]
        CuvalOnBesli = 4
    }
}
