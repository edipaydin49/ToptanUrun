using System.ComponentModel;

namespace ToptanSatisTakip.Common.Enums
{
    public enum SiparisDurumu : byte
    {
        [Description("Beklemede")]
        Beklemede = 1,
        [Description("Onaylandı")]
        Onaylandi = 2,
        [Description("Kısmi Sevk Edildi")]
        KismiSevkEdildi = 3,
        [Description("Tamamlandı")]
        Tamamlandi = 4,
        [Description("İptal Edildi")]
        IptalEdildi = 5
    }
}
