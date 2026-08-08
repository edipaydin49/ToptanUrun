using System.ComponentModel;

namespace ToptanSatisTakip.Common.Enums
{
    public enum MakbuzTuru : byte
    {
        [Description("Tahsilat Makbuzu")]
        TahsilatMakbuzu = 1,
        [Description("Ödeme Makbuzu")]
        OdemeMakbuzu = 2,
        [Description("İade Makbuzu")]
        IadeMakbuzu = 3,
        [Description("Virman Makbuzu")]
        VirmanMakbuzu = 4,
        [Description("Mahsup Makbuzu")]
        MahsupMakbuzu = 5,
        [Description("Avansa Verme")]
        AvansaVerme = 6,
        [Description("Avans Kapatma")]
        AvansKapatma = 7
    }
}