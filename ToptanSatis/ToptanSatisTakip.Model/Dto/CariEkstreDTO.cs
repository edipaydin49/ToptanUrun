using System;
using ToptanSatisTakip.Common.Enums;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// Cari ekstre satırı.
    /// Fatura borç olarak, tahsilat alacak olarak listelenir.
    /// Toptan satış: Müşteri borç/alacak takibi.
    /// </summary>
    public class CariEkstreL
    {
        public long CariId { get; set; }
        public string CariKodu { get; set; }
        public string CariAdi { get; set; }
        public string PlasiyerAdi { get; set; }
        public string BolgeAdi { get; set; }

        public DateTime BelgeTarihi { get; set; }

        /// <summary>SF=Satış Fatura, TH=Tahsilat, OD=Ödeme, IA=İade</summary>
        public string BelgeTuru { get; set; }
        public string BelgeNo { get; set; }
        public string Aciklama { get; set; }

        /// <summary>Borç (fatura tutarı)</summary>
        public decimal Borc { get; set; }

        /// <summary>Alacak (tahsilat tutarı)</summary>
        public decimal Alacak { get; set; }

        /// <summary>Kümülatif bakiye (borç - alacak)</summary>
        public decimal Bakiye { get; set; }

        public string SubeAdi { get; set; }
    }

    /// <summary>
    /// Cari bakiye özeti.
    /// </summary>
    public class CariBakiyeL
    {
        public long CariId { get; set; }
        public string CariKodu { get; set; }
        public string CariAdi { get; set; }
        public CariTuru CariTuru { get; set; }
        public string PlasiyerAdi { get; set; }
        public string BolgeAdi { get; set; }
        public string Telefon1 { get; set; }

        public decimal ToplamBorc { get; set; }
        public decimal ToplamAlacak { get; set; }

        /// <summary>ToplamAlacak içindeki geri ödeme (iade) payı — Yaşlandırma Raporu'nda ayrıca gösterilir.</summary>
        public decimal ToplamIade { get; set; }

        public decimal Bakiye { get; set; }   // + = Borçlu, - = Alacaklı

        public decimal Vadeli0_30 { get; set; }
        public decimal Vadeli31_60 { get; set; }
        public decimal Vadeli61_90 { get; set; }
        public decimal Vadeli90Ustu { get; set; }

        public decimal KrediLimiti { get; set; }
        public decimal KullanilabilirLimit { get; set; }
    }

    /// <summary>
    /// Cari bazında kârlılık satırı — Kâr/Zarar Raporu'nda kullanılır.
    /// Maliyet, satış anındaki tarihi maliyet yerine Stok.AlisFiyati (güncel alış
    /// fiyatı) ile hesaplanır — StokDurumRaporu'ndaki "StokDegeri" hesabıyla aynı
    /// basitleştirme (satır bazlı tarihi maliyet hiçbir yerde saklanmıyor).
    /// </summary>
    public class CariKarlilikL
    {
        public long CariId { get; set; }
        public string CariAdi { get; set; }

        /// <summary>Toplam ciro (KDV hariç satış tutarı).</summary>
        public decimal Ciro { get; set; }

        /// <summary>Tahmini maliyet (güncel alış fiyatı × satılan miktar).</summary>
        public decimal Maliyet { get; set; }

        /// <summary>Kâr = Ciro - Maliyet.</summary>
        public decimal Kar { get; set; }

        /// <summary>Kâr oranı = Kâr / Ciro (Ciro = 0 ise 0).</summary>
        public decimal KarOrani { get; set; }
    }
}