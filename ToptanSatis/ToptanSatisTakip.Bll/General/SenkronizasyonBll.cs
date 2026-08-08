// =============================================================================
// DOSYA   : SenkronizasyonBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Local (masaüstü) veritabanında internet yokken biriken kayıtları,
//           bağlantı geldiğinde kullanıcının "Buluta Aktar" ile manuel olarak
//           tetiklediği bir işlemle bulut (merkezi) veritabanına gönderir.
//
//           TASARIM NOTLARI:
//           - Diğer Bll sınıflarının aksine BaseBll/UnitOfWork kullanmaz —
//             o katman tek bir bağlantı dizesine (app.config) bağlıdır. Burada
//             AYNI ANDA iki farklı bağlantı (local + bulut) açık tutulması
//             gerektiğinden, ToptanSatisContext doğrudan iki ayrı connection
//             string ile örneklenir.
//           - Senkronizasyon SADECE kullanıcı "Buluta Aktar" butonuna
//             bastığında çalışır — otomatik arka plan senkronu YOKTUR
//             (kapsam dışı, kullanıcı isteği: "manuel Aktar tetikleyicisi").
//           - Her entity BaseEntity/BaseHareketEntity üzerinden IsSenkronize
//             alanına sahiptir (ISenkronizeEdilebilir). Bu metodun her
//             çağrısında sadece IsSenkronize == false olan satırlar bulutA
//             eklenir, başarılı eklemeden SONRA yerelde true'ya çekilir.
//           - SIRALAMA KRİTİK: FK'li bir tablo, bağlı olduğu tablodan SONRA
//             senkronize edilmelidir (aksi halde bulut veritabanında FK kısıtı
//             ihlali oluşur). Aşağıdaki çağrı sırası, ToptanSatisContext.cs'te
//             tanımlı ilişkiler/cascade kuralları taranarak elle çıkarılmıştır.
//           - BaseEntity.Id manuel/tarih tabanlı atandığından (Database
//             GeneratedOption.None) bulut ekleme sonrası DEĞİŞMEZ — aynı Id
//             ile hem local hem bulutta durur, ekstra eşleme gerekmez.
//           - BaseHareketEntity.Id ise identity (otomatik artan) olduğundan
//             bulut ekleme sonrası EF tarafından YENİ bir değerle üzerine
//             yazılır — bu yüzden yerel satırı işaretlerken orijinal Id ÖNCEDEN
//             yakalanır (bkz. SenkronizeEtHareketEntity).
//           - Bu kod bu ortamda (dotnet SDK/derleyici yok) gerçek bir SQL
//             Server'a karşı ÇALIŞTIRILAMADI — kullanıma almadan önce bir test
//             ortamında gerçek "Aktar" denemesi yapılması önerilir.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using ToptanSatisTakip.Data.Contexts;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;
using ToptanSatisTakip.Model.Entities.Base.Interfaces;

namespace ToptanSatisTakip.Bll.General
{
    public class SenkronizasyonBll
    {
        /// <summary>Tek bir tablo için senkronizasyon sonucu.</summary>
        public class TabloSonucu
        {
            public string TabloAdi { get; set; }
            public int Basarili { get; set; }
            public int Hatali { get; set; }
        }

        /// <summary>
        /// Verilen bulut bağlantı dizesine kısa süreli bir bağlantı açmayı dener.
        /// SenkronizasyonForm'da "Bağlı/Bağlı Değil" göstergesi için kullanılır.
        /// </summary>
        public static bool BulutBaglantisiVarMi(string bulutConnectionString)
        {
            if (string.IsNullOrWhiteSpace(bulutConnectionString)) return false;

            try
            {
                using (var con = new System.Data.SqlClient.SqlConnection(bulutConnectionString))
                {
                    con.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Local'de IsSenkronize = false olan tüm kayıtları bulut veritabanına
        /// aktarır. Sadece kullanıcı "Buluta Aktar" butonuna bastığında çağrılır.
        /// </summary>
        public static List<TabloSonucu> VeriAktar(string lokalConnectionString, string bulutConnectionString)
        {
            var sonuclar = new List<TabloSonucu>();

            using (var lokal = new ToptanSatisContext(lokalConnectionString))
            using (var bulut = new ToptanSatisContext(bulutConnectionString))
            {
                lokal.Configuration.AutoDetectChangesEnabled = false;
                bulut.Configuration.AutoDetectChangesEnabled = false;

                void EkleBase<TEntity>() where TEntity : BaseEntity, ISenkronizeEdilebilir
                {
                    var (basarili, hatali) = SenkronizeEtBaseEntity<TEntity>(lokal, bulut);
                    if (basarili > 0 || hatali > 0)
                        sonuclar.Add(new TabloSonucu { TabloAdi = typeof(TEntity).Name, Basarili = basarili, Hatali = hatali });
                }

                void EkleHareket<TEntity>() where TEntity : BaseHareketEntity, ISenkronizeEdilebilir
                {
                    var (basarili, hatali) = SenkronizeEtHareketEntity<TEntity>(lokal, bulut);
                    if (basarili > 0 || hatali > 0)
                        sonuclar.Add(new TabloSonucu { TabloAdi = typeof(TEntity).Name, Basarili = basarili, Hatali = hatali });
                }

                // ── 1. Sistem / Coğrafi temel ───────────────────────────────
                EkleBase<Il>();
                EkleBase<Ilce>();
                EkleBase<Bolge>();
                EkleBase<Sube>();
                EkleBase<Depo>();
                EkleBase<Rol>();
                EkleBase<RolYetki>();
                EkleHareket<RolYetkileri>();
                EkleBase<Kullanici>();
                EkleHareket<KullaniciYetkileri>();
                EkleHareket<KullaniciBirimYetkileri>();
                EkleBase<OzelKod>();
                EkleBase<Filtre>();
                EkleBase<Rapor>();
                EkleBase<KullaniciParametre>();
                EkleBase<KurumBilgileri>();
                EkleBase<MailParametre>();
                EkleBase<Departman>();
                EkleBase<Personel>();

                // ── 2. Cari / Stok ───────────────────────────────────────────
                EkleBase<Cari>();
                EkleBase<Plasiyer>();
                EkleBase<UrunGrubu>();
                EkleBase<UrunKategorisi>();
                EkleBase<Marka>();
                EkleBase<Birim>();
                EkleBase<Stok>();
                EkleBase<Varyant>();
                EkleHareket<StokHareketleri>();

                // ── 3. İndirim / Fiyat Listesi ───────────────────────────────
                EkleBase<IndirimTuru>();
                EkleBase<Indirim>();
                EkleHareket<IndirimUrunBilgileri>();
                EkleBase<Promosyon>();
                EkleBase<FiyatListesi>();
                EkleHareket<FiyatListesiKalemleri>();

                // ── 4. Satış ─────────────────────────────────────────────────
                EkleBase<Siparis>();
                EkleHareket<SiparisKalemleri>();
                EkleBase<Irsaliye>();
                EkleHareket<IrsaliyeKalemleri>();
                EkleBase<SatisFatura>();
                EkleHareket<SatisFaturaKalemleri>();

                // ── 5. Satın Alma ────────────────────────────────────────────
                EkleBase<SatinAlmaSiparis>();
                EkleHareket<SatinAlmaSiparisKalemleri>();
                EkleBase<SatinAlmaIrsaliye>();
                EkleHareket<SatinAlmaIrsaliyeKalemleri>();
                EkleBase<SatinAlmaFatura>();
                EkleHareket<SatinAlmaFaturaKalemleri>();

                // ── 6. Finans ────────────────────────────────────────────────
                EkleBase<Kasa>();
                EkleHareket<KasaHareketleri>();
                EkleBase<Banka>();
                EkleBase<BankaSube>();
                EkleBase<BankaHesap>();
                EkleBase<OdemeTuru>();
                EkleHareket<OdemeBilgileri>();
                EkleHareket<GeriOdemeBilgileri>();
                EkleBase<Makbuz>();
                EkleHareket<MakbuzHareketleri>();
                EkleBase<GecikmeAciklamalari>();
                EkleBase<EFaturaApiAyarlari>();
                EkleHareket<EFaturaBelgesi>();
                EkleBase<MesajAyarlari>();

                // ── 7. Muhasebe ──────────────────────────────────────────────
                EkleBase<HesapPlani>();
                EkleBase<MasrafMerkezi>();
                EkleBase<MuhasebeFisi>();
                EkleHareket<MuhasebeFisKalemleri>();

                // ── 8. Genel / bağımsız (polimorfik referans, gerçek FK yok) ──
                EkleHareket<BelgeEki>();
                EkleHareket<IslemGunlugu>();
            }

            return sonuclar;
        }

        /// <summary>
        /// BaseEntity türevleri için senkron — Id manuel atandığından
        /// (DatabaseGeneratedOption.None) bulut ekleme sonrası DEĞİŞMEZ.
        /// </summary>
        private static (int basarili, int hatali) SenkronizeEtBaseEntity<TEntity>(
            ToptanSatisContext lokal, ToptanSatisContext bulut)
            where TEntity : BaseEntity, ISenkronizeEdilebilir
        {
            var bekleyenler = lokal.Set<TEntity>().AsNoTracking().Where(x => !x.IsSenkronize).ToList();
            var basarili = 0;
            var hatali = 0;

            foreach (var kayit in bekleyenler)
            {
                var id = kayit.Id;

                try
                {
                    bulut.Set<TEntity>().Add(kayit);
                    bulut.SaveChanges();
                    bulut.Entry(kayit).State = EntityState.Detached;

                    var lokalKayit = lokal.Set<TEntity>().Find(id);
                    if (lokalKayit != null)
                    {
                        lokalKayit.IsSenkronize = true;
                        lokal.Entry(lokalKayit).Property(nameof(ISenkronizeEdilebilir.IsSenkronize)).IsModified = true;
                        lokal.SaveChanges();
                        lokal.Entry(lokalKayit).State = EntityState.Detached;
                    }

                    basarili++;
                }
                catch (Exception)
                {
                    hatali++;
                    bulut.Entry(kayit).State = EntityState.Detached;
                }
            }

            return (basarili, hatali);
        }

        /// <summary>
        /// BaseHareketEntity türevleri için senkron — Id identity (otomatik
        /// artan) olduğundan, bulut ekleme SONRASI EF tarafından YENİ bir
        /// değerle üzerine yazılır. Bu yüzden yerel satırı işaretlerken
        /// bulut-öncesi orijinal Id kullanılır (yerelId), kayit.Id DEĞİL.
        /// </summary>
        private static (int basarili, int hatali) SenkronizeEtHareketEntity<TEntity>(
            ToptanSatisContext lokal, ToptanSatisContext bulut)
            where TEntity : BaseHareketEntity, ISenkronizeEdilebilir
        {
            var bekleyenler = lokal.Set<TEntity>().AsNoTracking().Where(x => !x.IsSenkronize).ToList();
            var basarili = 0;
            var hatali = 0;

            foreach (var kayit in bekleyenler)
            {
                var yerelId = kayit.Id;

                try
                {
                    bulut.Set<TEntity>().Add(kayit);
                    bulut.SaveChanges();
                    bulut.Entry(kayit).State = EntityState.Detached;

                    var lokalKayit = lokal.Set<TEntity>().Find(yerelId);
                    if (lokalKayit != null)
                    {
                        lokalKayit.IsSenkronize = true;
                        lokal.Entry(lokalKayit).Property(nameof(ISenkronizeEdilebilir.IsSenkronize)).IsModified = true;
                        lokal.SaveChanges();
                        lokal.Entry(lokalKayit).State = EntityState.Detached;
                    }

                    basarili++;
                }
                catch (Exception)
                {
                    hatali++;
                    bulut.Entry(kayit).State = EntityState.Detached;
                }
            }

            return (basarili, hatali);
        }
    }
}
