using System.ComponentModel;

namespace ToptanSatisTakip.Common.Enums
{
    public enum MakbuzHesapTuru : byte
    {
        [Description("Kasa")]
        Kasa = 1,
        [Description("Banka")]
        Banka = 2,
        [Description("Cari")]
        Cari = 3,
        [Description("Kredi Kartı")]
        KrediKarti = 4,
        [Description("İade")]
        Iade = 5,
        [Description("Mahsup")]
        Mahsup = 6,
        [Description("Transfer")]
        Transfer = 7
    }
}