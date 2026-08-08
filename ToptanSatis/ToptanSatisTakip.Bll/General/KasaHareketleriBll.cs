// =============================================================================
// DOSYA   : KasaHareketleriBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Kasa hareket iş mantığı.
//           Kasaya giren ve çıkan nakit para hareketlerini listeler.
//           Her makbuz işleminde otomatik kasa hareketi oluşturulur.
//           Kasa bakiyesi bu hareketlerden hesaplanır.
// BAĞIMLI : Kasa, Makbuz, Kullanici entity'lerine bağlıdır.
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
    /// Kasa hareketi iş mantığı sınıfı.
    /// BaseHareketBll üzerinden çalışır çünkü KasaHareketleri
    /// bir alt tablo (BaseHareketEntity) türevidir.
    /// </summary>
    public class KasaHareketleriBll : BaseHareketBll<KasaHareketleri, ToptanSatisContext>,
        IBaseHareketSelectBll<KasaHareketleri>
    {
        /// <summary>
        /// Kasa hareketlerini filtre ile listeler.
        /// Tarih aralığı, kasa Id veya şube Id'ye göre filtrelenebilir.
        /// </summary>
        /// <param name="filter">LINQ filtre ifadesi (ör: x => x.KasaId == kasaId)</param>
        public IEnumerable<BaseHareketEntity> List(Expression<Func<KasaHareketleri, bool>> filter)
        {
            var list = List(filter, x => new KasaHareketleriL
            {
                // Temel hareket bilgileri
                Id = x.Id,
                KasaId = x.KasaId,
                KasaAdi = x.Kasa.KasaAdi,
                SubeId = x.Kasa.SubeId,
                SubeAdi = x.Kasa.Sube.SubeAdi,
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
        /// Belirli bir kasanın belirli tarih aralığındaki bakiyesini hesaplar.
        /// Giriş - Çıkış = Net Bakiye.
        /// Virman her zaman Giriş sayılır — MakbuzBll.KasaHareketiOlustur()
        /// yalnızca HesapTuru=Kasa olan virmanlarda hareket oluşturur ve
        /// MuhasebeOtomasyonBll.VirmanYapildi() bu durumda kasayı hedef
        /// (parayı alan taraf) olarak işler, bkz. o metod.
        /// İade (GeriOdemeBilgileriBll.GeriOdemeYap tarafından, MakbuzId=null
        /// ile oluşturulan) hareketler de Ödeme ile aynı yönde çıkış sayılır —
        /// müşteriye nakit iade, kasadan çıkan paradır.
        /// </summary>
        /// <param name="kasaId">Bakiyesi hesaplanacak kasa Id'si</param>
        /// <param name="baslangic">Başlangıç tarihi</param>
        /// <param name="bitis">Bitiş tarihi</param>
        public decimal BakiyeHesapla(long kasaId, DateTime baslangic, DateTime bitis)
        {
            var hareketler = List(
                x => x.KasaId == kasaId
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