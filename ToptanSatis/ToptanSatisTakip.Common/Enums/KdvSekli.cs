using System.ComponentModel;

namespace ToptanSatisTakip.Common.Enums
{
    public enum KdvSekli : byte
    {
        [Description("Dahil")]
        Dahil = 1,
        [Description("Hariç")]
        Haric = 2
    }
}