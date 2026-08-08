// =============================================================================
// DOSYA   : BankaHareketleriBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Banka hareket iş mantığı.
//           Banka hesabına giren ve çıkan para hareketlerini listeler.
//           HesapTuru=Banka olan her makbuz işleminde otomatik banka hareketi
//           oluşturulur (bkz. MakbuzBll.BankaHareketiOlustur). KasaHareketleriBll
//           ile birebir aynı desen.
// BAĞIMLI : BankaHesap, Makbuz, Kullanici entity'lerine bağlıdır.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using ToptanSatisTakip.Bll.Base;
using ToptanSatisTakip.Bll.Interfaces;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Data.Contexts;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Bll.General
{
    /// <summary>
    /// Banka hareketi iş mantığı sınıfı.
    /// BaseHareketBll üzerinden çalışır çünkü BankaHareketleri
    /// bir alt tablo (BaseHareketEntity) türevidir.
    /// </summary>
    public class BankaHareketleriBll : BaseHareketBll<BankaHareketleri, ToptanSatisContext>,
        IBaseHareketSelectBll<BankaHareketleri>
    {
        /// <summary>
        /// Banka hareketlerini filtre ile listeler.
        /// Tarih aralığı, banka hesap Id veya şube Id'ye göre filtrelenebilir.
        /// </summary>
        /// <param name="filter">LINQ filtre ifadesi (ör: x => x.BankaHesapId == bankaHesapId)</param>
        public IEnumerable<BaseHareketEntity> List(Expression<Func<BankaHareketleri, bool>> filter)
        {
            var list = List(filter, x => new BankaHareketleriL
            {
                // Temel hareket bilgileri
                Id = x.Id,
                BankaHesapId = x.BankaHesapId,
                HesapAdi = x.BankaHesap.HesapAdi,
                SubeId = x.BankaHesap.SubeId,
                SubeAdi = x.BankaHesap.Sube.SubeAdi,
                MakbuzId = x.MakbuzId,
                MakbuzNo = x.Makbuz.Kod,

                // İşlem detayları
                IslemTuru = x.IslemTuru,
                IslemTarihi = x.IslemTarihi,
                IslemTutari = x.IslemTutari,

                // İşlemi yapan kullanıcı
                KullaniciAdi = x.Kullanici.Adi + " " + x.Kullanici.Soyadi,
                Aciklama = x.Aciklama
            }).OrderByDescending(x => x.IslemTarihi).ToList();

            return OturumBilgisi.SubeId.HasValue
                ? list.Where(x => x.SubeId == OturumBilgisi.SubeId.Value).ToList()
                : list;
        }

        /// <summary>
        /// Belirli bir banka hesabının belirli tarih aralığındaki bakiyesini
        /// hesaplar. Giriş - Çıkış = Net Bakiye. Virman her zaman Giriş
        /// sayılır — bkz. KasaHareketleriBll.BakiyeHesapla (aynı desen).
        /// İade (GeriOdemeBilgileriBll.GeriOdemeYap tarafından, MakbuzId=null
        /// ile oluşturulan) hareketler de Ödeme ile aynı yönde çıkış sayılır.
        /// </summary>
        /// <param name="bankaHesapId">Bakiyesi hesaplanacak banka hesabı Id'si</param>
        /// <param name="baslangic">Başlangıç tarihi</param>
        /// <param name="bitis">Bitiş tarihi</param>
        public decimal BakiyeHesapla(long bankaHesapId, DateTime baslangic, DateTime bitis)
        {
            var hareketler = List(
                x => x.BankaHesapId == bankaHesapId
                  && x.IslemTarihi >= baslangic
                  && x.IslemTarihi <= bitis,
                x => new
                {
                    // Tahsilat ve Virman → giriş (pozitif)
                    Giris = x.IslemTuru == MakbuzTuru.TahsilatMakbuzu
                         || x.IslemTuru == MakbuzTuru.VirmanMakbuzu ? x.IslemTutari : 0,
                    // Ödeme ve İade (geri ödeme) → çıkış (negatif)
                    Cikis = x.IslemTuru == MakbuzTuru.OdemeMakbuzu
                         || x.IslemTuru == MakbuzTuru.IadeMakbuzu ? x.IslemTutari : 0
                });

            // EF6: IQueryable<decimal>.Sum() sıfır satır eşleşince (bu tarih
            // aralığında hiç hareket yoksa) SQL SUM() NULL döner, non-nullable
            // decimal'e materialize edilemez — (decimal?) cast + ?? 0.
            return hareketler.Sum(x => (decimal?)(x.Giris - x.Cikis)) ?? 0;
        }
    }
}
