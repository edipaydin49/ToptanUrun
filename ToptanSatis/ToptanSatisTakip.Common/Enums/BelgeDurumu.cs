using System.ComponentModel;

namespace ToptanSatisTakip.Common.Enums
{
    public enum BelgeDurumu : byte
    {
        [Description("Portföyde")]
        Portfoyde = 1,
        [Description("Tahsil Etme ( Kasa )")]
        TahsilEtmeKasa = 2,
        [Description("Tahsil Etme ( Banka )")]
        TahsilEtmeBanka = 3,
        [Description("Kısmi Tahsil Edildi")]
        KismiTahsilEdildi = 4,
        [Description("Bankaya Tahsile Gönderme")]
        BankayaTahsileGonderme = 5,
        [Description("Banka Yoluyla Tahsil Etme")]
        BankaYoluylaTahsilEtme = 6,
        [Description("Portföye Geri İade")]
        PortfoyeGeriIade = 7,
        [Description("Portföye Karşılıksız İade")]
        PortfoyeKarsiliksizIade = 8,
        [Description("Müşteriye Geri İade")]
        MusteriyeGeriIade = 9,
        [Description("Ciro Etme")]
        CiroEtme = 10,
        [Description("Mahsup Etme")]
        MahsupEtme = 11,
        [Description("Blokeye Alma")]
        BlokeyeAlma = 12,
        [Description("Bloke Çözümü")]
        BlokeCozumu = 13,
        [Description("Ödenmiş Olarak İşaretleme")]
        OdenmisOlarakIsaretleme = 14,
        [Description("Karşılıksız Olarak İşaretleme")]
        KarsiliksizOlarakIsaretleme = 15,
        [Description("Tahsili İmkansız Hale Gelme")]
        TahsiliImkansizHaleGelme = 16,
        [Description("Avukata Gönderme")]
        AvukataGonderme = 17,
        [Description("Avukat Yoluyla Tahsil Etme")]
        AvukatYoluylaTahsilEtme = 18
    }
}