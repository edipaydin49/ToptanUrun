using System.ComponentModel;

namespace ToptanSatisTakip.Common.Enums
{
    /// <summary>
    /// e-Belge gönderim durumu. Gerçek GİB entegratör servisine bağlanana
    /// kadar tüm gönderimler Hata durumunda kalır (bkz. IEFaturaEntegrasyonServisi).
    /// </summary>
    public enum EFaturaDurumu : byte
    {
        [Description("Taslak")]
        Taslak = 1,
        [Description("Gönderildi")]
        Gonderildi = 2,
        [Description("Onaylandı")]
        Onaylandi = 3,
        [Description("Reddedildi")]
        Reddedildi = 4,
        [Description("Hata")]
        Hata = 5,
        [Description("İptal Edildi")]
        IptalEdildi = 6
    }
}
