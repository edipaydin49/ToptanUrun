using System.ComponentModel;

namespace ToptanSatisTakip.Common.Enums
{
    /// <summary>
    /// Toptan satıştaki ana ürün kategorileri.
    /// </summary>
    public enum UrunTuru : byte
    {
        [Description("Tayt")]
        Tayt = 1,
        [Description("Pijama")]
        Pijama = 2,
        [Description("Diğer")]
        Diger = 3
    }
}
