using System;
using ToptanSatisTakip.Common.Enums;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>Cari yaşlandırma raporu</summary>
    public class YaslandirmaRaporuL
    {
        public long CariId { get; set; }
        public string CariKodu { get; set; }
        public string CariAdi { get; set; }
        public string PlasiyerAdi { get; set; }
        public string BolgeAdi { get; set; }
        public decimal ToplamBorc { get; set; }
        public decimal Vadesi0_30 { get; set; }
        public decimal Vadesi31_60 { get; set; }
        public decimal Vadesi61_90 { get; set; }
        public decimal Vadesi90Ustu { get; set; }
        public decimal Tahsil { get; set; }
        public decimal Iade { get; set; }
        public decimal Kalan { get; set; }
    }

    /// <summary>Satış raporu (fatura bazlı)</summary>
    public class SatisRaporuL
    {
        public long FaturaId { get; set; }
        public string FaturaNo { get; set; }
        public FaturaTuru FaturaTuru { get; set; }
        public DateTime FaturaTarihi { get; set; }
        public string CariAdi { get; set; }
        public string CariKodu { get; set; }
        public string PlasiyerAdi { get; set; }
        public string SubeAdi { get; set; }
        public string StokAdi { get; set; }
        public string StokKodu { get; set; }
        public string UrunGrubuAdi { get; set; }
        public string BirimAdi { get; set; }
        public decimal Miktar { get; set; }
        public decimal BirimFiyat { get; set; }
        public decimal IndirimTutari { get; set; }
        public decimal KdvTutari { get; set; }
        public decimal SatirToplami { get; set; }
        public decimal GenelToplam { get; set; }
        public bool Iptal { get; set; }
        public string OzelKod1 { get; set; }
        public string OzelKod2 { get; set; }
    }

    /// <summary>Stok durum raporu (depo bazlı)</summary>
    public class StokDurumRaporuL
    {
        public string StokKodu { get; set; }
        public string StokAdi { get; set; }
        public string UrunGrubuAdi { get; set; }
        public string UrunKategorisiAdi { get; set; }
        public string MarkaAdi { get; set; }
        public string BirimAdi { get; set; }
        public UrunTuru UrunTuru { get; set; }
        public PaketlemeTuru PaketlemeTuru { get; set; }
        public int PaketAdedi { get; set; }
        public int CuvaldakiPaketAdedi { get; set; }
        public decimal MevcutMiktar { get; set; }
        public decimal AlisFiyati { get; set; }
        public decimal SatisFiyati { get; set; }
        public decimal StokDegeri { get; set; }
        public string SubeAdi { get; set; }
    }

    /// <summary>Stok hareket raporu</summary>
    public class StokHareketRaporuL
    {
        public string StokKodu { get; set; }
        public string StokAdi { get; set; }
        public string UrunGrubuAdi { get; set; }
        public StokHareketTuru HareketTuru { get; set; }
        public DateTime HareketTarihi { get; set; }
        public decimal Miktar { get; set; }
        public string BirimAdi { get; set; }
        public decimal BirimMaliyet { get; set; }
        public string KaynakBelgeNo { get; set; }
        public string SubeAdi { get; set; }
        public string KullaniciAdi { get; set; }
        public string Aciklama { get; set; }
    }

    /// <summary>Ödeme belgesi raporu (çek/senet/vb.)</summary>
    public class OdemeBelgeleriRaporuL
    {
        public string CariKodu { get; set; }
        public string CariAdi { get; set; }
        public string FaturaNo { get; set; }
        public DateTime FaturaTarihi { get; set; }
        public string SubeAdi { get; set; }
        public string OdemeTuruAdi { get; set; }
        public OdemeTipi OdemeTipi { get; set; }
        public DateTime GirisTarihi { get; set; }
        public DateTime Vade { get; set; }
        public DateTime HesabaGecisTarihi { get; set; }
        public decimal Tutar { get; set; }
        public decimal Iade { get; set; }
        public decimal NetTutar { get; set; }
        public decimal Tahsil { get; set; }
        public decimal Tahsilde { get; set; }
        public decimal Kalan { get; set; }
        public BelgeDurumu BelgeDurumu { get; set; }
        public string BelgeNo { get; set; }
        public string HesapNo { get; set; }
        public string BankaAdi { get; set; }
        public string BankaSubeAdi { get; set; }
        public string AsilBorclu { get; set; }
        public string Ciranta { get; set; }
        public byte BlokeGunSayisi { get; set; }
        public string BankaHesapAdi { get; set; }
        public string TakipNo { get; set; }
        public string Aciklama { get; set; }
        public DateTime? SonHareketTarihi { get; set; }
        public string SonIslemYeri { get; set; }
        public string OzelKod1 { get; set; }
        public string OzelKod2 { get; set; }
    }

    /// <summary>Tahsilat raporu (makbuz bazlı)</summary>
    public class TahsilatRaporuL
    {
        public string CariKodu { get; set; }
        public string CariAdi { get; set; }
        public string SubeAdi { get; set; }
        public string OdemeTuruAdi { get; set; }
        public OdemeTipi OdemeTipi { get; set; }
        public DateTime GirisTarihi { get; set; }
        public DateTime Vade { get; set; }
        public decimal Tutar { get; set; }
        public decimal IslemOncesiTutar { get; set; }
        public decimal IslemTutari { get; set; }
        public decimal Kalan { get; set; }
        public BelgeDurumu BelgeDurumu { get; set; }
        public string BelgeNo { get; set; }
        public string HesapNo { get; set; }
        public string BankaAdi { get; set; }
        public string BankaSubeAdi { get; set; }
        public string AsilBorclu { get; set; }
        public string Ciranta { get; set; }
        public string BankaHesapAdi { get; set; }
        public string TakipNo { get; set; }
        public long MakbuzId { get; set; }
        public string MakbuzNo { get; set; }
        public DateTime MakbuzTarihi { get; set; }
        public MakbuzTuru MakbuzTuru { get; set; }
        public MakbuzHesapTuru MakbuzHesapTuru { get; set; }
        public string IslemYeri { get; set; }
        public string TahsilEden { get; set; }
        public string Aciklama { get; set; }
        public string OzelKod1 { get; set; }
        public string OzelKod2 { get; set; }
    }

    /// <summary>Plasiyer satış performans raporu</summary>
    public class PlasiyerSatisRaporuL
    {
        public string PlasiyerAdi { get; set; }
        public string BolgeAdi { get; set; }
        public int SiparisSayisi { get; set; }
        public int FaturaSayisi { get; set; }
        public int MusteriSayisi { get; set; }
        public decimal ToplamSatis { get; set; }
        public decimal ToplamIndirim { get; set; }
        public decimal NetSatis { get; set; }
        public decimal Tahsil { get; set; }
        public decimal Tahsilde { get; set; }
        public decimal Iade { get; set; }
        public decimal Kalan { get; set; }
    }

    /// <summary>
    /// Gelir dağılım raporu (aylık).
    /// AyNo: 1=Ocak..12=Aralık
    /// </summary>
    public class GelirDagilimRaporuL
    {
        public int Yil { get; set; }
        public int AyNo { get; set; }
        public string AyAdi { get; set; }
        public decimal AcikHesap { get; set; }
        public decimal Cek { get; set; }
        public decimal Nakit { get; set; }
        public decimal BankaHavalesi { get; set; }
        public decimal KrediKarti { get; set; }
        public decimal Senet { get; set; }
        public decimal ToplamTahsilat { get; set; }
        public decimal ToplamSatis { get; set; }
        public decimal Tahsilde { get; set; }
        public decimal Iade { get; set; }
        public int FaturaSayisi { get; set; }
    }

    /// <summary>Aylık satış özet raporu</summary>
    public class AylikSatisRaporuL
    {
        public int Yil { get; set; }
        public int AyNo { get; set; }
        public string AyAdi { get; set; }
        public string SubeAdi { get; set; }
        public string UrunGrubuAdi { get; set; }
        public int FaturaSayisi { get; set; }
        public int MusteriSayisi { get; set; }
        public decimal ToplamMiktar { get; set; }
        public decimal ToplamSatis { get; set; }
        public decimal ToplamIndirim { get; set; }
        public decimal NetSatis { get; set; }
        public decimal KdvTutari { get; set; }
    }

    /// <summary>Ödemesi geciken alacaklar raporu</summary>
    public class OdemesiGecikenAlacaklarRaporuL
    {
        public string CariKodu { get; set; }
        public string CariAdi { get; set; }
        public string PlasiyerAdi { get; set; }
        public string BolgeAdi { get; set; }
        public string SubeAdi { get; set; }
        public string OdemeTuruAdi { get; set; }
        public OdemeTipi OdemeTipi { get; set; }
        public DateTime GirisTarihi { get; set; }
        public DateTime Vade { get; set; }
        public int GecikmeGunSayisi { get; set; }
        public decimal Tutar { get; set; }
        public decimal Iade { get; set; }
        public decimal NetTutar { get; set; }
        public decimal Tahsil { get; set; }
        public decimal Tahsilde { get; set; }
        public decimal Kalan { get; set; }
        public BelgeDurumu BelgeDurumu { get; set; }
        public string BelgeNo { get; set; }
        public string BankaAdi { get; set; }
        public string BankaSubeAdi { get; set; }
        public string AsilBorclu { get; set; }
        public string TakipNo { get; set; }
        public DateTime? SonHareketTarihi { get; set; }
        public string SonIslemYeri { get; set; }
        public string Telefon1 { get; set; }
        public string Telefon2 { get; set; }
        public string OzelKod1 { get; set; }
        public string OzelKod2 { get; set; }
    }
}