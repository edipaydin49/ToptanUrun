using System.ComponentModel;

namespace ToptanSatisTakip.Common.Enums
{
    public enum CariTuru : byte
    {
        [Description("Müşteri")]
        Musteri = 1,
        [Description("Tedarikçi")]
        Tedarikci = 2,
        [Description("Müşteri / Tedarikçi")]
        MusteriTedarikci = 3,
        [Description("Acente")]
        Acente = 4,
        [Description("Diğer")]
        Diger = 5
    }
}
