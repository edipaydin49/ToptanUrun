using System.ComponentModel;

namespace ToptanSatisTakip.Common.Enums
{
    /// <summary>
    /// Stok hareket tiplerini tanımlar. + giriş, - çıkış.
    /// </summary>
    public enum StokHareketTuru : byte
    {
        [Description("Satın Alma Girişi")]
        SatinAlmaGirisi = 1,
        [Description("Satış Çıkışı")]
        SatisCikisi = 2,
        [Description("İade Girişi (Müşteri)")]
        IadeGirisiMusteri = 3,
        [Description("İade Çıkışı (Tedarikçi)")]
        IadeCikisiTedarikci = 4,
        [Description("Depo Transfer Girişi")]
        DepoTransferGirisi = 5,
        [Description("Depo Transfer Çıkışı")]
        DepoTransferCikisi = 6,
        [Description("Sayım Fazlası")]
        SayimFazlasi = 7,
        [Description("Sayım Eksiği")]
        SayimEksigi = 8,
        [Description("Fire / Zayi")]
        FireZayi = 9,
        [Description("Üretim Girişi")]
        UretimGirisi = 10,
        [Description("Manuel Giriş")]
        ManuelGiris = 11,
        [Description("Manuel Çıkış")]
        ManuelCikis = 12
    }
}
