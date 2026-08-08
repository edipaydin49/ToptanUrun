using System.ComponentModel;

namespace ToptanSatisTakip.Common.Enums
{
    public enum BankaHesapTuru : byte
    {
        [Description("Vadesiz Mevduat Hesabı")]
        VadesizMevduatHesabi = 1,
        [Description("Vadeli Mevduat Hesabı")]
        VadeliMevduatHesabi = 2,
        [Description("Kredi Hesabı")]
        KrediHesabi = 3,
        [Description("Çek Hesabı")]
        CekHesabi = 4,
        [Description("Döviz Hesabı")]
        DovizHesabi = 5,
        [Description("Bloke Hesabı")]
        BlokeHesabi = 6
    }
}
