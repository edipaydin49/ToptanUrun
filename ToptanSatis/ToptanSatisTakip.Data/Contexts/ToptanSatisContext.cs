using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using ToptanSatisTakip.Data.Migrations;
using ToptanSatisTakip.Model.Entities;

namespace ToptanSatisTakip.Data.Contexts
{
    public class ToptanSatisContext : BaseDbContext<ToptanSatisContext, Configuration>
    {
        public ToptanSatisContext()
        {
            this.Configuration.LazyLoadingEnabled = false;
        }

        public ToptanSatisContext(string connectionString) : base(connectionString)
        {
            this.Configuration.LazyLoadingEnabled = false;
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // ── Sube → Il / Ilce ilişkileri ────────────────────────────────
            // OneToManyCascadeDeleteConvention kaldırıldığından manuel tanımlanır.
            // Sube silinince Il ve Ilce silinmez (WillCascadeOnDelete false).
            modelBuilder.Entity<Sube>()
                .HasOptional(x => x.Il)
                .WithMany()
                .HasForeignKey(x => x.IlId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Sube>()
                .HasOptional(x => x.Ilce)
                .WithMany()
                .HasForeignKey(x => x.IlceId)
                .WillCascadeOnDelete(false);

            // ── Cari → Il / Ilce ilişkileri (Sube ile aynı desen) ─────────
            modelBuilder.Entity<Cari>()
                .HasOptional(x => x.Il)
                .WithMany()
                .HasForeignKey(x => x.IlId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Cari>()
                .HasOptional(x => x.Ilce)
                .WithMany()
                .HasForeignKey(x => x.IlceId)
                .WillCascadeOnDelete(false);

            // Ilce → Il ilişkisi (il silinince ilçe silinmez — önce ilçe silinmeli)
            modelBuilder.Entity<Ilce>()
                .HasRequired(x => x.Il)
                .WithMany(x => x.Ilceler)
                .HasForeignKey(x => x.IlId)
                .WillCascadeOnDelete(false);

            // decimal(5,2) precision — EF6'da Column TypeName yerine HasPrecision kullanılır
            modelBuilder.Entity<SiparisKalemleri>()
                .Property(x => x.IndirimOrani)
                .HasPrecision(5, 2);

            modelBuilder.Entity<SatisFaturaKalemleri>()
                .Property(x => x.IndirimOrani)
                .HasPrecision(5, 2);

            modelBuilder.Entity<Indirim>()
                .Property(x => x.IndirimOrani)
                .HasPrecision(5, 2);

            modelBuilder.Entity<FiyatListesiKalemleri>()
                .Property(x => x.IndirimOrani)
                .HasPrecision(5, 2);
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();
            modelBuilder.Conventions.Remove<OneToManyCascadeDeleteConvention>();
            modelBuilder.Conventions.Remove<ManyToManyCascadeDeleteConvention>();

            // Cascade ilişkileri
            modelBuilder.Entity<Banka>()
                .HasMany(x => x.BankaSubeleri)
                .WithRequired()
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<UrunGrubu>()
                .HasMany(x => x.UrunKategorileri)
                .WithRequired()
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<Siparis>()
                .HasMany(x => x.SiparisKalemleri)
                .WithRequired()
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<FiyatListesi>()
                .HasMany(x => x.FiyatListesiKalemleri)
                .WithRequired()
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<SatisFatura>()
                .HasMany(x => x.FaturaKalemleri)
                .WithRequired()
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<Indirim>()
                .HasMany(x => x.IndirimUrunBilgileri)
                .WithRequired()
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<SatinAlmaSiparis>()
                .HasMany(x => x.SatinAlmaSiparisKalemleri)
                .WithRequired()
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<SatinAlmaFatura>()
                .HasMany(x => x.SatinAlmaFaturaKalemleri)
                .WithRequired()
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<SatinAlmaIrsaliye>()
                .HasMany(x => x.SatinAlmaIrsaliyeKalemleri)
                .WithRequired()
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<MuhasebeFisi>()
                .HasMany(x => x.Kalemler)
                .WithRequired()
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<HesapPlani>()
                .HasMany(x => x.AltHesaplar)
                .WithOptional(x => x.UstHesap)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MasrafMerkezi>()
                .HasMany(x => x.AltMasrafMerkezleri)
                .WithOptional(x => x.UstMasrafMerkezi)
                .WillCascadeOnDelete(false);
        }

        // ── Coğrafi
        public DbSet<Il> Il { get; set; }
        public DbSet<Ilce> Ilce { get; set; }

        // ── Organizasyonel ───────────────────────────────────────────────────────
        public DbSet<Bolge> Bolge { get; set; }
        public DbSet<Sube> Sube { get; set; }
        public DbSet<Depo> Depo { get; set; }

        // ── Cari ─────────────────────────────────────────────────────────────────
        public DbSet<Cari> Cari { get; set; }
        public DbSet<Plasiyer> Plasiyer { get; set; }

        // ── Stok / Ürün ──────────────────────────────────────────────────────────
        public DbSet<Stok> Stok { get; set; }
        public DbSet<UrunGrubu> UrunGrubu { get; set; }
        public DbSet<UrunKategorisi> UrunKategorisi { get; set; }
        public DbSet<Marka> Marka { get; set; }
        public DbSet<Birim> Birim { get; set; }
        public DbSet<Varyant> Varyant { get; set; }
        public DbSet<StokHareketleri> StokHareketleri { get; set; }

        // ── İndirim ──────────────────────────────────────────────────────────────
        public DbSet<IndirimTuru> IndirimTuru { get; set; }
        public DbSet<Indirim> Indirim { get; set; }
        public DbSet<IndirimUrunBilgileri> IndirimUrunBilgileri { get; set; }
        public DbSet<Promosyon> Promosyon { get; set; }

        // ── Satış ────────────────────────────────────────────────────────────────
        public DbSet<Siparis> Siparis { get; set; }
        public DbSet<SiparisKalemleri> SiparisKalemleri { get; set; }
        public DbSet<Irsaliye> Irsaliye { get; set; }
        public DbSet<IrsaliyeKalemleri> IrsaliyeKalemleri { get; set; }
        public DbSet<SatisFatura> SatisFatura { get; set; }
        public DbSet<SatisFaturaKalemleri> SatisFaturaKalemleri { get; set; }

        // ── Satın Alma ───────────────────────────────────────────────────────────
        public DbSet<SatinAlmaSiparis> SatinAlmaSiparis { get; set; }
        public DbSet<SatinAlmaSiparisKalemleri> SatinAlmaSiparisKalemleri { get; set; }
        public DbSet<SatinAlmaFatura> SatinAlmaFatura { get; set; }
        public DbSet<SatinAlmaFaturaKalemleri> SatinAlmaFaturaKalemleri { get; set; }
        public DbSet<SatinAlmaIrsaliye> SatinAlmaIrsaliye { get; set; }
        public DbSet<SatinAlmaIrsaliyeKalemleri> SatinAlmaIrsaliyeKalemleri { get; set; }

        // ── Finans ───────────────────────────────────────────────────────────────
        public DbSet<Kasa> Kasa { get; set; }
        public DbSet<KasaHareketleri> KasaHareketleri { get; set; }
        public DbSet<Banka> Banka { get; set; }
        public DbSet<BankaSube> BankaSube { get; set; }
        public DbSet<BankaHesap> BankaHesap { get; set; }
        public DbSet<BankaHareketleri> BankaHareketleri { get; set; }
        public DbSet<OdemeTuru> OdemeTuru { get; set; }
        public DbSet<OdemeBilgileri> OdemeBilgileri { get; set; }
        public DbSet<GeriOdemeBilgileri> GeriOdemeBilgileri { get; set; }
        public DbSet<Makbuz> Makbuz { get; set; }
        public DbSet<MakbuzHareketleri> MakbuzHareketleri { get; set; }
        public DbSet<GecikmeAciklamalari> GecikmeAciklamalari { get; set; }
        public DbSet<EFaturaBelgesi> EFaturaBelgesi { get; set; }
        public DbSet<EFaturaApiAyarlari> EFaturaApiAyarlari { get; set; }
        public DbSet<MesajAyarlari> MesajAyarlari { get; set; }

        // ── Muhasebe ─────────────────────────────────────────────────────────────
        public DbSet<HesapPlani> HesapPlani { get; set; }
        public DbSet<MuhasebeFisi> MuhasebeFisi { get; set; }
        public DbSet<MuhasebeFisKalemleri> MuhasebeFisKalemleri { get; set; }
        public DbSet<MasrafMerkezi> MasrafMerkezi { get; set; }
        public DbSet<MasrafHareketi> MasrafHareketi { get; set; }
        public DbSet<FiyatListesi> FiyatListesi { get; set; }
        public DbSet<FiyatListesiKalemleri> FiyatListesiKalemleri { get; set; }

        // ── Sistem ───────────────────────────────────────────────────────────────
        public DbSet<OzelKod> OzelKod { get; set; }
        public DbSet<Filtre> Filtre { get; set; }
        public DbSet<Rapor> Rapor { get; set; }
        public DbSet<KullaniciParametre> KullaniciParametre { get; set; }
        public DbSet<KurumBilgileri> KurumBilgileri { get; set; }
        public DbSet<MailParametre> MailParametre { get; set; }
        public DbSet<Rol> Rol { get; set; }
        public DbSet<RolYetki> RolYetki { get; set; }
        public DbSet<RolYetkileri> RolYetkileri { get; set; }
        public DbSet<Kullanici> Kullanici { get; set; }
        public DbSet<KullaniciBirimYetkileri> KullaniciBirimYetkileri { get; set; }
        public DbSet<KullaniciYetkileri> KullaniciYetkileri { get; set; }

        public DbSet<Departman> Departman { get; set; }
        public DbSet<Personel> Personel { get; set; }

        public DbSet<BelgeEki> BelgeEki { get; set; }
        public DbSet<IslemGunlugu> IslemGunlugu { get; set; }
    }
}