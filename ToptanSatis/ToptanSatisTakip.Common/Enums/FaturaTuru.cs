using System.ComponentModel;

namespace ToptanSatisTakip.Common.Enums
{
    public enum FaturaTuru : byte
    {
        [Description("Satış Faturası")]
        SatisFaturasi = 1,
        [Description("Satış İade Faturası")]
        SatisIadeFaturasi = 2,
        [Description("Satın Alma Faturası")]
        SatinAlmaFaturasi = 3,
        [Description("Satın Alma İade Faturası")]
        SatinAlmaIadeFaturasi = 4,
        [Description("Proforma Fatura")]
        ProformaFatura = 5
    }
}
