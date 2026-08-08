using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using ToptanSatisTakip.Bll.Base;
using ToptanSatisTakip.Bll.Functions;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Dal.Base;
using ToptanSatisTakip.Data.Contexts;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Bll.General
{
    /// <summary>
    /// Cari hesap ekstre ve bakiye hesaplamaları.
    /// Birden fazla entity tablosunu kullandığı için
    /// BaseHareketBll yerine doğrudan UnitOfWork kullanır.
    /// </summary>
    public class CariEkstreBll : IDisposable
    {
        private readonly string _connectionString;

        public CariEkstreBll()
        {
            _connectionString = GeneralFunctions.GetConnectionString();
        }

        // ── Cari Ekstre ──────────────────────────────────────────────────────────

        public IEnumerable<CariEkstreL> Ekstre(
            long cariId,
            DateTime baslangic,
            DateTime bitis)
        {
            var satirlar = new List<CariEkstreL>();

            // 1. Satış faturaları → BORÇ
            using (var uow = new UnitOfWork<SatisFatura>(new ToptanSatisContext(_connectionString)))
            {
                var faturalar = uow.Rep.Select(
                    x => x.CariId == cariId
                      && !x.Iptal
                      && x.FaturaTarihi >= baslangic
                      && x.FaturaTarihi <= bitis,
                    x => new CariEkstreL
                    {
                        CariId = x.CariId,
                        CariKodu = x.Cari.Kod,
                        CariAdi = x.Cari.CariAdi,
                        PlasiyerAdi = x.Plasiyer != null
                            ? x.Plasiyer.Adi + " " + x.Plasiyer.Soyadi
                            : string.Empty,
                        BelgeTarihi = x.FaturaTarihi,
                        BelgeTuru = x.FaturaTuru == FaturaTuru.SatisFaturasi
                            ? "SF" : "IA",
                        BelgeNo = x.Kod,
                        Aciklama = x.Aciklama,
                        Borc = x.FaturaTuru == FaturaTuru.SatisFaturasi
                            ? x.GenelToplam : 0,
                        Alacak = x.FaturaTuru == FaturaTuru.SatisIadeFaturasi
                            ? x.GenelToplam : 0,
                        SubeAdi = x.Sube.SubeAdi
                    }).ToList();

                satirlar.AddRange(faturalar);
            }

            // 2. Tahsilat makbuzları → ALACAK
            using (var uow = new UnitOfWork<Makbuz>(new ToptanSatisContext(_connectionString)))
            {
                var makbuzlar = uow.Rep.Select(
                    x => x.CariHesapId == cariId
                      && x.MakbuzTuru == MakbuzTuru.TahsilatMakbuzu
                      && x.Tarih >= baslangic
                      && x.Tarih <= bitis,
                    x => new CariEkstreL
                    {
                        CariId = x.CariHesapId ?? 0,
                        CariKodu = x.CariHesap.Kod,
                        CariAdi = x.CariHesap.CariAdi,
                        BelgeTarihi = x.Tarih,
                        BelgeTuru = "TH",
                        BelgeNo = x.Kod,
                        Aciklama = x.Aciklama,
                        Borc = 0,
                        Alacak = x.MakbuzToplami,
                        SubeAdi = x.Sube.SubeAdi
                    }).ToList();

                satirlar.AddRange(makbuzlar);
            }

            // 3. Geri ödemeler → ALACAK
            using (var uow = new UnitOfWork<GeriOdemeBilgileri>(new ToptanSatisContext(_connectionString)))
            {
                var geriOdemeler = uow.Rep.Select(
                    x => x.Fatura.CariId == cariId
                      && x.Tarih >= baslangic
                      && x.Tarih <= bitis,
                    x => new CariEkstreL
                    {
                        CariId = x.Fatura.CariId,
                        CariAdi = x.Fatura.Cari.CariAdi,
                        BelgeTarihi = x.Tarih,
                        BelgeTuru = "GI",
                        BelgeNo = x.Fatura.Kod,
                        Aciklama = x.Aciklama,
                        Borc = 0,
                        Alacak = x.Tutar,
                        SubeAdi = string.Empty
                    }).ToList();

                satirlar.AddRange(geriOdemeler);
            }

            // Sırala ve kümülatif bakiye hesapla
            decimal bakiye = 0;
            var sirali = satirlar
                .OrderBy(x => x.BelgeTarihi)
                .ThenBy(x => x.BelgeNo)
                .ToList();

            foreach (var satir in sirali)
            {
                bakiye += satir.Borc - satir.Alacak;
                satir.Bakiye = bakiye;
            }

            return sirali;
        }

        // ── Kâr / Zarar (Müşteri Kârlılığı) ─────────────────────────────────────

        /// <summary>
        /// Belirtilen tarih aralığındaki (iptal hariç) satış faturası kalemlerini
        /// cari bazında toplayıp ciro/maliyet/kâr hesaplar. Maliyet, satır bazlı
        /// tarihi maliyet hiçbir yerde saklanmadığından Stok.AlisFiyati (güncel
        /// alış fiyatı) ile tahmin edilir — StokDurumRaporu'ndaki "StokDegeri"
        /// hesabıyla aynı basitleştirme.
        /// </summary>
        public IEnumerable<CariKarlilikL> Karlilik(DateTime baslangic, DateTime bitis)
        {
            using (var uow = new UnitOfWork<SatisFaturaKalemleri>(new ToptanSatisContext(_connectionString)))
            {
                var satirlar = uow.Rep.Select(
                    x => !x.Fatura.Iptal
                      && x.Fatura.FaturaTuru == FaturaTuru.SatisFaturasi
                      && x.Fatura.FaturaTarihi >= baslangic
                      && x.Fatura.FaturaTarihi <= bitis,
                    x => new
                    {
                        CariId = x.Fatura.CariId,
                        CariAdi = x.Fatura.Cari.CariAdi,
                        Ciro = x.KdvHaricTutar,
                        Maliyet = x.Stok.AlisFiyati * x.Miktar
                    }).ToList();

                return satirlar
                    .GroupBy(x => new { x.CariId, x.CariAdi })
                    .Select(g =>
                    {
                        var ciro = g.Sum(x => x.Ciro);
                        var maliyet = g.Sum(x => x.Maliyet);
                        return new CariKarlilikL
                        {
                            CariId = g.Key.CariId,
                            CariAdi = g.Key.CariAdi,
                            Ciro = ciro,
                            Maliyet = maliyet,
                            Kar = ciro - maliyet,
                            KarOrani = ciro == 0 ? 0 : (ciro - maliyet) / ciro
                        };
                    })
                    .OrderByDescending(x => x.Kar)
                    .ToList();
            }
        }

        // ── Bakiye Özeti (Yaşlandırma) ────────────────────────────────────────────

        public IEnumerable<CariBakiyeL> BakiyeOzeti(
            Expression<Func<Cari, bool>> cariFilter)
        {
            // GeriOdemeler cari bazında ayrı sorguyla toplanır — SatisFatura'da
            // GeriOdemeBilgileri koleksiyon navigation'ı olmadığından (bkz. Cari.cs
            // "GeriOdemeler navigation property geçici olarak kaldırıldı" notu)
            // burada FaturaId → Cari.Id üzerinden ayrı sorgulanıp client-side
            // (cari başına) birleştirilir.
            Dictionary<long, decimal> geriOdemeToplamlari;
            using (var geriUow = new UnitOfWork<GeriOdemeBilgileri>(new ToptanSatisContext(_connectionString)))
            {
                geriOdemeToplamlari = geriUow.Rep
                    .Select(x => true, x => new { CariId = x.Fatura.CariId, x.Tutar })
                    .GroupBy(x => x.CariId)
                    .ToDictionary(g => g.Key, g => g.Sum(x => x.Tutar));
            }

            using (var uow = new UnitOfWork<Cari>(new ToptanSatisContext(_connectionString)))
            {
                // Ara anonim tip ile hesapla, sonra CariBakiyeL'e dönüştür
                var sonuclar = uow.Rep.Select(cariFilter, x => new
                {
                    x.Id,
                    x.Kod,
                    x.CariAdi,
                    x.CariTuru,
                    x.Telefon1,
                    x.KrediLimiti,
                    PlasiyerAdi = x.Plasiyer != null
                        ? x.Plasiyer.Adi + " " + x.Plasiyer.Soyadi
                        : string.Empty,
                    BolgeAdi = x.Bolge != null ? x.Bolge.BolgeAdi : string.Empty,

                    ToplamBorc =
                        x.SatisFaturalari
                            .Where(f => !f.Iptal && f.FaturaTuru == FaturaTuru.SatisFaturasi)
                            .Select(f => f.GenelToplam).DefaultIfEmpty(0).Sum()
                        - x.SatisFaturalari
                            .Where(f => !f.Iptal && f.FaturaTuru == FaturaTuru.SatisIadeFaturasi)
                            .Select(f => f.GenelToplam).DefaultIfEmpty(0).Sum(),

                    ToplamAlacakMakbuz =
                        x.Makbuzlar
                            .Where(m => m.MakbuzTuru == MakbuzTuru.TahsilatMakbuzu)
                            .Select(m => m.MakbuzToplami).DefaultIfEmpty(0).Sum(),

                    // Açık ödeme belgelerindeki vadeli tutarlar
                    AcikBelgeler = x.SatisFaturalari
                        .Where(f => !f.Iptal && f.FaturaTuru == FaturaTuru.SatisFaturasi)
                        .SelectMany(f => f.OdemeBilgileri)
                        .Select(o => new
                        {
                            o.Vade,
                            Kalan = o.Tutar - o.MakbuzHareketleri
                                .Where(m => m.BelgeDurumu == BelgeDurumu.TahsilEtmeKasa
                                         || m.BelgeDurumu == BelgeDurumu.TahsilEtmeBanka
                                         || m.BelgeDurumu == BelgeDurumu.KismiTahsilEdildi)
                                .Select(m => m.IslemTutari).DefaultIfEmpty(0).Sum()
                        })
                        .Where(o => o.Kalan > 0)
                        .ToList()
                }).ToList();

                return sonuclar.Select(x =>
                {
                    var toplamIade = geriOdemeToplamlari.TryGetValue(x.Id, out var iade) ? iade : 0;
                    var toplamAlacak = x.ToplamAlacakMakbuz + toplamIade;

                    return new CariBakiyeL
                    {
                        CariId = x.Id,
                        CariKodu = x.Kod,
                        CariAdi = x.CariAdi,
                        CariTuru = x.CariTuru,
                        PlasiyerAdi = x.PlasiyerAdi,
                        BolgeAdi = x.BolgeAdi,
                        Telefon1 = x.Telefon1,
                        KrediLimiti = x.KrediLimiti,

                        ToplamBorc = x.ToplamBorc,
                        ToplamAlacak = toplamAlacak,
                        ToplamIade = toplamIade,
                        Bakiye = x.ToplamBorc - toplamAlacak,

                        KullanilabilirLimit = x.KrediLimiti > 0
                            ? x.KrediLimiti - (x.ToplamBorc - toplamAlacak)
                            : decimal.MaxValue,

                        Vadeli0_30 = x.AcikBelgeler
                            .Where(f => (DateTime.Today - f.Vade).Days >= 0
                                     && (DateTime.Today - f.Vade).Days <= 30)
                            .Sum(f => f.Kalan),

                        Vadeli31_60 = x.AcikBelgeler
                            .Where(f => (DateTime.Today - f.Vade).Days > 30
                                     && (DateTime.Today - f.Vade).Days <= 60)
                            .Sum(f => f.Kalan),

                        Vadeli61_90 = x.AcikBelgeler
                            .Where(f => (DateTime.Today - f.Vade).Days > 60
                                     && (DateTime.Today - f.Vade).Days <= 90)
                            .Sum(f => f.Kalan),

                        Vadeli90Ustu = x.AcikBelgeler
                            .Where(f => (DateTime.Today - f.Vade).Days > 90)
                            .Sum(f => f.Kalan),
                    };
                }).OrderByDescending(x => x.Bakiye).ToList();
            }
        }

        // ── Yaşlandırma Raporu ───────────────────────────────────────────────────

        /// <summary>
        /// BakiyeOzeti() sonuçlarını yaşlandırma raporu görünümüne (YaslandirmaRaporuL)
        /// dönüştürür. Sadece bakiyesi pozitif (borçlu) cariler listelenir.
        /// </summary>
        public IEnumerable<YaslandirmaRaporuL> YaslandirmaRaporu(
            Expression<Func<Cari, bool>> cariFilter)
        {
            return BakiyeOzeti(cariFilter)
                .Where(x => x.Bakiye > 0)
                .Select(x => new YaslandirmaRaporuL
                {
                    CariId = x.CariId,
                    CariKodu = x.CariKodu,
                    CariAdi = x.CariAdi,
                    PlasiyerAdi = x.PlasiyerAdi,
                    BolgeAdi = x.BolgeAdi,
                    ToplamBorc = x.ToplamBorc,
                    Vadesi0_30 = x.Vadeli0_30,
                    Vadesi31_60 = x.Vadeli31_60,
                    Vadesi61_90 = x.Vadeli61_90,
                    Vadesi90Ustu = x.Vadeli90Ustu,
                    Tahsil = x.ToplamAlacak - x.ToplamIade,
                    Iade = x.ToplamIade,
                    Kalan = x.Bakiye
                })
                .OrderByDescending(x => x.Kalan)
                .ToList();
        }

        // ── Dispose ──────────────────────────────────────────────────────────────

        public void Dispose() { }
    }
}