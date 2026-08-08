// =============================================================================
// DOSYA   : StokHareketleriBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Stok hareket iş mantığı.
//           Stok giriş (satın alma, iade) ve çıkış (satış, fire) hareketlerini listeler.
//           Mevcut stok miktarı bu hareketlerin toplamından hesaplanır.
//           Her fatura/irsaliye kaydedilince otomatik stok hareketi oluşturulur.
// BAĞIMLI : Stok, Sube, Birim, Kullanici entity'lerine bağlıdır.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using ToptanSatisTakip.Bll.Base;
using ToptanSatisTakip.Bll.Interfaces;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Data.Contexts;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Bll.General
{
    /// <summary>
    /// Stok hareketi iş mantığı sınıfı.
    /// + Miktar: stok girişi (satın alma, iade)
    /// - Miktar: stok çıkışı (satış, fire/zayi)
    /// Mevcut stok = Toplam giriş - Toplam çıkış
    /// </summary>
    public class StokHareketleriBll : BaseHareketBll<StokHareketleri, ToptanSatisContext>,
        IBaseHareketSelectBll<StokHareketleri>
    {
        /// <summary>
        /// Stok hareketi ekler VE Stok.StokMiktari'nı Miktar (bu hareketin kendi
        /// BirimId'sinde) x Birim.Carpan kadar günceller. Miktar zaten işaretli
        /// (StokHareketEkleForm'da + Giriş / - Çıkış olarak belirlenmiş)
        /// olduğundan, tüm hareket türleri (ManuelGiris/ManuelCikis/SayimFazlasi/
        /// SayimEksigi/FireZayi/DepoTransferGirisi/DepoTransferCikisi) için
        /// TEK BİR uniform formülle (dallanma yapmadan) doğru sonucu verir.
        /// </summary>
        public override bool InsertSingle(BaseHareketEntity entity)
        {
            if (!base.InsertSingle(entity)) return false;

            if (entity is StokHareketleri hareket)
            {
                var carpan = StokBll.BirimCarpaniGetir(hareket.BirimId);
                new StokBll().StokMiktariGuncelle(hareket.StokId, hareket.Miktar * carpan);
            }

            return true;
        }

        /// <summary>
        /// Stok hareketi kaydını siler VE StokMiktari'ndaki etkisini TERS
        /// yönde geri alır (silinen hareketin Miktar x Carpan kadarını
        /// StokMiktari'na geri ekler/çıkarır).
        /// </summary>
        public override bool Delete(IList<BaseHareketEntity> entities)
        {
            if (!base.Delete(entities)) return false;

            foreach (var e in entities)
            {
                if (!(e is StokHareketleri hareket)) continue;
                var carpan = StokBll.BirimCarpaniGetir(hareket.BirimId);
                new StokBll().StokMiktariGuncelle(hareket.StokId, -1 * hareket.Miktar * carpan);
            }

            return true;
        }

        /// <summary>
        /// Fatura/İrsaliye/Satın Alma kalemi BLL'leri Stok.StokMiktari'nı ZATEN
        /// kendileri (StokBll.StokMiktariGuncelle ile) güncelliyor — bu metod
        /// SADECE "Stok Hareketleri" ekranında görünecek bir denetim/izleme
        /// satırı ekler; InsertSingle() override'ındaki StokMiktari güncellemesi
        /// burada BİLEREK atlanır (base.InsertSingle çağrılır), aksi halde
        /// miktar iki kez uygulanmış olurdu. Miktar işareti (+ giriş / - çıkış)
        /// StokHareketleri.Miktar sözleşmesiyle aynı şekilde çağıran tarafça
        /// belirlenmiş olmalıdır.
        /// </summary>
        public bool IzlemeKaydiEkle(StokHareketleri hareket) => base.InsertSingle(hareket);

        /// <summary>
        /// Stok hareketlerini filtre ile listeler.
        /// Stok Id, şube Id veya tarih aralığına göre filtrelenebilir.
        /// </summary>
        /// <param name="filter">LINQ filtre ifadesi (ör: x => x.StokId == stokId)</param>
        public IEnumerable<BaseHareketEntity> List(Expression<Func<StokHareketleri, bool>> filter)
        {
            var liste = List(filter, x => new StokHareketleriL
            {
                Id = x.Id,
                StokId = x.StokId,
                StokAdi = x.Stok.StokAdi,
                StokKodu = x.Stok.Kod,
                SubeId = x.SubeId,
                SubeAdi = x.Sube.SubeAdi,
                DepoId = x.DepoId,
                DepoAdi = x.Depo != null ? x.Depo.DepoAdi : null,
                HareketTuru = x.HareketTuru,
                HareketTarihi = x.HareketTarihi,
                Miktar = x.Miktar,
                BirimId = x.BirimId,
                BirimAdi = x.Birim.BirimAdi,
                BirimMaliyet = x.BirimMaliyet,
                KaynakBelgeId = x.KaynakBelgeId,
                KaynakBelgeNo = x.KaynakBelgeNo,
                KullaniciId = x.KullaniciId,
                KullaniciAdi = x.Kullanici.Adi + " " + x.Kullanici.Soyadi,
                Aciklama = x.Aciklama
            }).ToList();

            // Hareket türünün Türkçe açıklaması ([Description] attribute'undan) —
            // ToName() reflection kullanıyor, LINQ to Entities'e çevrilemez,
            // bu yüzden sorgu materialize olduktan sonra bellekte doldurulur.
            foreach (var item in liste)
                item.HareketTuruAdi = item.HareketTuru.ToName();

            // Yönetici değilse (OturumBilgisi.SubeId dolu) sadece kendi şubesinin
            // stok hareketlerini görür. NOT: bu filtre sadece bu "ham hareket
            // listesi" ekranı içindir — StokDurumRaporu() TÜM şubelerin toplamını
            // kasıtlı olarak ayrı hesaplar (stok miktarını görmek serbest).
            var sonuc = OturumBilgisi.SubeId.HasValue
                ? liste.Where(x => x.SubeId == OturumBilgisi.SubeId.Value).ToList()
                : liste;

            return sonuc.OrderByDescending(x => x.HareketTarihi).ToList();
        }

        /// <summary>
        /// Belirli bir stok kartının mevcut miktarını hesaplar.
        /// Tüm giriş ve çıkış hareketlerinin toplamını döndürür.
        /// </summary>
        /// <param name="stokId">Miktarı hesaplanacak stok Id'si</param>
        /// <param name="subeId">Şube bazlı miktar için şube Id (null = tüm şubeler)</param>
        public decimal MevcutMiktarHesapla(long stokId, long? subeId = null)
        {
            // Şube filtresi varsa o şubenin, yoksa tüm şubelerin toplamı
            var filter = subeId.HasValue
                ? (Expression<Func<StokHareketleri, bool>>)(x =>
                    x.StokId == stokId && x.SubeId == subeId.Value)
                : x => x.StokId == stokId;

            // EF6: IQueryable<decimal>.Sum() sıfır satır eşleşince SQL SUM()
            // NULL döner ve non-nullable decimal'e materialize edilirken
            // InvalidOperationException fırlatır (hareketi olmayan yeni stok
            // kartlarında olduğu gibi) — nullable cast + ?? 0 ile önlenir.
            return List(filter, x => (decimal?)x.Miktar).Sum() ?? 0;
        }

        /// <summary>
        /// Belirli bir stok kartının, belirli bir depodaki mevcut miktarını
        /// hesaplar. Depo Transferi ekranında kaynak depoda yeterli stok olup
        /// olmadığını kontrol etmek için kullanılır.
        /// </summary>
        public decimal MevcutMiktarDepoBazli(long stokId, long depoId)
        {
            return List(x => x.StokId == stokId && x.DepoId == depoId, x => (decimal?)x.Miktar).Sum() ?? 0;
        }

        /// <summary>
        /// Depodan depoya stok transferi — kaynak depodan bir çıkış
        /// (DepoTransferCikisi) ve hedef depoya bir giriş (DepoTransferGirisi)
        /// hareketini TEK akışta, aynı miktar/tarih/açıklamayla oluşturur.
        ///
        /// Not: Her BaseBll çağrısı kendi bağlantısını açtığından (bkz.
        /// GeneralFunctions.CreateOfUnitOfWork) iki ekleme gerçek bir veritabanı
        /// işlemi (transaction) içinde değildir. Bunun yerine miktar yeterliliği
        /// kayıttan ÖNCE kontrol edilir (eski iki-bağımsız-manuel-kayıt akışında
        /// hiç yoktu) — böylece ikinci adımın başarısız olma ihtimali pratikte
        /// yalnızca beklenmedik bağlantı hatalarıyla sınırlı kalır. Yine de
        /// başarısız olursa kullanıcı açıkça uyarılır (bkz. SatisFaturaBll/
        /// SatinAlmaFaturaBll'deki aynı desen).
        /// </summary>
        public bool DepoTransferi(
            long stokId, long subeId, long kaynakDepoId, long hedefDepoId,
            long birimId, decimal miktar, decimal birimMaliyet,
            DateTime tarih, string aciklama, long kullaniciId)
        {
            if (kaynakDepoId == hedefDepoId)
            {
                Messages.UyariMesaji("Kaynak ve hedef depo aynı olamaz.");
                return false;
            }

            if (miktar <= 0)
            {
                Messages.HataliVeriMesaji("Miktar");
                return false;
            }

            var kaynakMevcut = MevcutMiktarDepoBazli(stokId, kaynakDepoId);
            if (kaynakMevcut < miktar)
            {
                Messages.UyariMesaji(string.Format(
                    "Kaynak depoda yeterli stok yok. Mevcut: {0:n2}, Transfer edilmek istenen: {1:n2}",
                    kaynakMevcut, miktar));
                return false;
            }

            var not = string.IsNullOrEmpty(aciklama)
                ? "Depo Transferi"
                : "Depo Transferi — " + aciklama;

            var cikis = new StokHareketleri
            {
                StokId = stokId,
                SubeId = subeId,
                DepoId = kaynakDepoId,
                HareketTuru = StokHareketTuru.DepoTransferCikisi,
                HareketTarihi = tarih,
                Miktar = -miktar,
                BirimId = birimId,
                BirimMaliyet = birimMaliyet,
                Aciklama = not,
                KullaniciId = kullaniciId
            };

            if (!InsertSingle(cikis)) return false;

            var giris = new StokHareketleri
            {
                StokId = stokId,
                SubeId = subeId,
                DepoId = hedefDepoId,
                HareketTuru = StokHareketTuru.DepoTransferGirisi,
                HareketTarihi = tarih,
                Miktar = miktar,
                BirimId = birimId,
                BirimMaliyet = birimMaliyet,
                Aciklama = not,
                KullaniciId = kullaniciId
            };

            if (!InsertSingle(giris))
            {
                Messages.UyariMesaji(
                    "Kaynak depodan çıkış kaydedildi ancak hedef depoya giriş " +
                    "oluşturulamadı. Lütfen Stok Hareketleri ekranından kontrol " +
                    "edip gerekirse elle düzeltin.");
                return false;
            }

            return true;
        }

        /// <summary>
        /// Tüm stok kartlarının mevcut miktarını TEK sorguda hesaplayıp
        /// StokId → Mevcut Miktar sözlüğü döner. StokListForm gibi çok satırlı
        /// grid'lerde her satır için ayrı ayrı MevcutMiktarHesapla() çağırıp
        /// N+1 sorgu sorununa düşmemek için kullanılır.
        /// </summary>
        /// <param name="subeId">Şube bazlı miktar için şube Id (null = tüm şubeler)</param>
        public Dictionary<long, decimal> MevcutMiktarlariHesapla(long? subeId = null)
        {
            var filter = subeId.HasValue
                ? (Expression<Func<StokHareketleri, bool>>)(x => x.SubeId == subeId.Value)
                : x => true;

            return List(filter, x => new { x.StokId, x.Miktar })
                .GroupBy(x => x.StokId)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.Miktar));
        }

        /// <summary>
        /// Son N günde her stok için gerçekleşen toplam ÇIKIŞ miktarını
        /// (mutlak değer, StokId → miktar sözlüğü) döndürür — Sipariş Önerisi
        /// (reorder point) ekranında "tüketim hızı" göstergesi için kullanılır.
        /// Sadece negatif (çıkış) Miktar değerleri toplanır; giriş hareketleri
        /// tüketimi yansıtmadığından hesaba katılmaz.
        /// </summary>
        public Dictionary<long, decimal> TuketimHiziGetir(int gunSayisi = 30)
        {
            var baslangic = DateTime.Now.AddDays(-gunSayisi);

            return List(x => x.HareketTarihi >= baslangic && x.Miktar < 0, x => new { x.StokId, x.Miktar })
                .GroupBy(x => x.StokId)
                .ToDictionary(g => g.Key, g => -g.Sum(x => x.Miktar));
        }

        /// <summary>
        /// Tüm aktif stokların şube bazlı mevcut miktarlarını döndürür.
        /// Stok durum raporu için kullanılır.
        /// </summary>
        /// <param name="subeId">Şube Id (null = tüm şubeler)</param>
        public IEnumerable<StokDurumRaporuL> StokDurumRaporu(long? subeId = null)
        {
            var filter = subeId.HasValue
                ? (Expression<Func<StokHareketleri, bool>>)(x =>
                    x.Stok.Durum && x.SubeId == subeId.Value)
                : x => x.Stok.Durum;

            // Stok bazında grupla ve toplam miktar ile maliyet hesapla
            return List(filter, x => new
            {
                x.StokId,
                StokKodu = x.Stok.Kod,
                StokAdi = x.Stok.StokAdi,
                UrunGrubuAdi = x.Stok.UrunGrubu.UrunGrubuAdi,
                UrunKategorisi = x.Stok.UrunKategorisi != null
                    ? x.Stok.UrunKategorisi.KategoriAdi : null,
                MarkaAdi = x.Stok.Marka != null ? x.Stok.Marka.MarkaAdi : null,
                BirimAdi = x.Birim.BirimAdi,
                UrunTuru = x.Stok.UrunTuru,
                PaketlemeTuru = x.Stok.PaketlemeTuru,
                PaketAdedi = x.Stok.PaketAdedi,
                CuvalPaketAdedi = x.Stok.CuvaldakiPaketAdedi,
                AlisFiyati = x.Stok.AlisFiyati,
                SatisFiyati = x.Stok.SatisFiyati,
                SubeAdi = x.Sube.SubeAdi,
                x.Miktar,
                x.BirimMaliyet
            })
            .GroupBy(x => new
            {
                x.StokId,
                x.StokKodu,
                x.StokAdi,
                x.UrunGrubuAdi,
                x.UrunKategorisi,
                x.MarkaAdi,
                x.BirimAdi,
                x.UrunTuru,
                x.PaketlemeTuru,
                x.PaketAdedi,
                x.CuvalPaketAdedi,
                x.AlisFiyati,
                x.SatisFiyati,
                x.SubeAdi
            })
            .Select(g => new StokDurumRaporuL
            {
                StokKodu = g.Key.StokKodu,
                StokAdi = g.Key.StokAdi,
                UrunGrubuAdi = g.Key.UrunGrubuAdi,
                UrunKategorisiAdi = g.Key.UrunKategorisi,
                MarkaAdi = g.Key.MarkaAdi,
                BirimAdi = g.Key.BirimAdi,
                UrunTuru = g.Key.UrunTuru,
                PaketlemeTuru = g.Key.PaketlemeTuru,
                PaketAdedi = g.Key.PaketAdedi,
                CuvaldakiPaketAdedi = g.Key.CuvalPaketAdedi,
                // Mevcut miktar = toplam giriş - toplam çıkış
                MevcutMiktar = g.Sum(x => x.Miktar),
                AlisFiyati = g.Key.AlisFiyati,
                SatisFiyati = g.Key.SatisFiyati,
                // Stok değeri = mevcut miktar × ortalama maliyet
                StokDegeri = g.Sum(x => x.Miktar) * g.Key.AlisFiyati,
                SubeAdi = g.Key.SubeAdi
            })
            .OrderBy(x => x.UrunGrubuAdi)
            .ThenBy(x => x.StokAdi)
            .ToList();
        }
    }
}