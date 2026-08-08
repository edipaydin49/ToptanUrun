using System.ComponentModel;

namespace ToptanSatisTakip.Common.Enums
{
    public enum RaporBolumTuru : byte
    {
        [Description("Stok Raporları")]
        StokRaporlari = 1,
        [Description("Satış Raporları")]
        SatisRaporlari = 2,
        [Description("Satın Alma Raporları")]
        SatinAlmaRaporlari = 3,
        [Description("Cari Hesap Raporları")]
        CariHesapRaporlari = 4,
        [Description("Finans Raporları")]
        FinansRaporlari = 5,
        [Description("Fatura Raporları")]
        FaturaRaporlari = 6,
        [Description("Makbuz Raporları")]
        MakbuzRaporlari = 7,
        [Description("Genel Raporlar")]
        GenelRaporlar = 8
    }
}