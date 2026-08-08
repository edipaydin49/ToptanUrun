using System.ComponentModel;

namespace ToptanSatisTakip.Common.Enums
{
    public enum RaporuKagidaSigdirmaTuru : byte
    {
        [Description("Sütunları Daraltarak Sığdır")]
        SutunlariDaraltarakSigdir = 1,
        [Description("Yazı Boyutunu Küçülterek Sığdır")]
        YaziBoyutunuKuculterekSigdir = 2,
        [Description("İşlem Yapma")]
        IslemYapma = 3
    }
}