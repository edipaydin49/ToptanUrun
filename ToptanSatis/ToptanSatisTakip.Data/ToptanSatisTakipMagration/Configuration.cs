using System.Data.Entity.Migrations;
using ToptanSatisTakip.Data.Contexts;
using ToptanSatisTakip.Model.Entities;

namespace ToptanSatisTakip.Data.Migrations
{
    public class Configuration : DbMigrationsConfiguration<ToptanSatisContext>
    {
        public Configuration()
        {
            // Migration işlemlerini otomatik olarak uygula
            AutomaticMigrationsEnabled = true;

            // Veri kaybına neden olacak değişikliklere (kolon silme, tip değişimi vb.) izin ver
            AutomaticMigrationDataLossAllowed = true;
        }

        /// <summary>
        /// Her veritabanı güncellemesinde çalışır (AddOrUpdate → Kod alanına göre
        /// idempotent, tekrar tekrar çalışsa da çoğaltmaz).
        /// MuhasebeOtomasyonBll'in sabit hesap kodlarıyla (100/102/120/320/153/
        /// 600/610/611/620/391/191) çalışabilmesi için HesapPlani kartında bu
        /// temel hesapların var olması ZORUNLU — yoksa fatura/makbuz kesilirken
        /// "Hesap planında 'xxx' kodu bulunamadı" hatası fırlatılır. Id değerleri,
        /// BaseEntity.Id'nin DatabaseGeneratedOption.None olması nedeniyle elle
        /// atanır; hesap kodunun sayısal karşılığı kullanıldı (çakışma riski yok,
        /// diğer kartlar IdOlustur() ile çok daha büyük zaman damgalı Id üretir).
        /// </summary>
        protected override void Seed(ToptanSatisContext context)
        {
            void Hesap(long id, string kod, string ad, string tip)
            {
                context.HesapPlani.AddOrUpdate(x => x.Kod, new HesapPlani
                {
                    Id = id,
                    Kod = kod,
                    HesapAdi = ad,
                    HesapTipi = tip,
                    Durum = true
                });
            }

            Hesap(100, "100", "Kasa", "A");
            Hesap(102, "102", "Bankalar", "A");
            Hesap(120, "120", "Alıcılar", "A");
            Hesap(320, "320", "Satıcılar", "P");
            Hesap(153, "153", "Ticari Mallar", "A");
            Hesap(600, "600", "Yurt İçi Satışlar", "G");
            Hesap(610, "610", "Satıştan İadeler", "G");
            Hesap(611, "611", "Satış İskontoları", "G");
            Hesap(620, "620", "Satılan Ticari Malların Maliyeti", "G");
            Hesap(391, "391", "Hesaplanan KDV", "P");
            Hesap(191, "191", "İndirilecek KDV", "A");

            // Masraf Merkezi gider hesapları — bkz. MuhasebeOtomasyonBll.
            // MasrafGirisi/GiderHesapKodu (HESAP_GIDER_* sabitleri).
            Hesap(770, "770", "Genel Yönetim Giderleri (Maaş)", "G");
            Hesap(771, "771", "Genel Yönetim Giderleri (Elektrik)", "G");
            Hesap(772, "772", "Genel Yönetim Giderleri (Su)", "G");
            Hesap(773, "773", "Genel Yönetim Giderleri (Kira)", "G");
            Hesap(774, "774", "Genel Yönetim Giderleri (Tadilat/Tamirat)", "G");
            Hesap(775, "775", "Genel Yönetim Giderleri (Diğer)", "G");

            context.SaveChanges();
        }
    }
}
