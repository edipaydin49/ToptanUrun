using System.ComponentModel;

namespace ToptanSatisTakip.Common.Enums
{
    /// <summary>
    /// Tayt ve pijama ürünleri için beden tanımları.
    /// </summary>
    public enum BedenTuru : byte
    {
        [Description("S")]
        S = 1,
        [Description("M")]
        M = 2,
        [Description("L")]
        L = 3,
        [Description("XL")]
        XL = 4,
        [Description("XXL")]
        XXL = 5,
        [Description("Standart / Tek Beden")]
        StandartTekBeden = 6,
        [Description("Karışık Beden (Paket)")]
        KarisikBeden = 7
    }
}
