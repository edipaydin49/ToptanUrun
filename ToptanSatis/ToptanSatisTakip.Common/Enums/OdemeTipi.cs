using System.ComponentModel;

namespace ToptanSatisTakip.Common.Enums
{
    public enum OdemeTipi : byte
    {
        [Description("Açık Hesap")]
        AcikHesap = 1,
        [Description("Çek")]
        Cek = 2,
        [Description("Elden (Nakit)")]
        EldenNakit = 3,
        [Description("Banka Havalesi")]
        BankaHavalesi = 4,
        [Description("EFT")]
        Eft = 5,
        [Description("Kredi Kartı")]
        KrediKarti = 6,
        [Description("Senet")]
        Senet = 7,
        [Description("Mahsup")]
        Mahsup = 8
    }
}
