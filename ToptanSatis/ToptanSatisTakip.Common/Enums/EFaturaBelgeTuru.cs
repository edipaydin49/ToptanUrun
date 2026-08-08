using System.ComponentModel;

namespace ToptanSatisTakip.Common.Enums
{
    /// <summary>e-Dönüşüm belge türü — hangi e-belge olarak gönderileceğini belirtir.</summary>
    public enum EFaturaBelgeTuru : byte
    {
        [Description("e-Fatura")]
        EFatura = 1,
        [Description("e-Arşiv Fatura")]
        EArsiv = 2,
        [Description("e-İrsaliye")]
        EIrsaliye = 3
    }
}
