// =============================================================================
// DOSYA   : KartTuru.cs
// KATMAN  : ToptanSatisTakip.Common / Enums
// AMAÇ    : Sistemdeki tüm kart/modül türlerini tanımlar.
//           Rol yetkileri, filtre şablonları ve özel kodlar bu enum üzerinden
//           hangi ekrana/karta ait olduklarını belirler.
//           Byte olarak saklanır (0-255 arası, 256 farklı değer).
//           YENİ KART EKLENECEKSE: Mevcut değerleri değiştirme, sona ekle.
// DEĞİŞİKLİK: Il = 73, Ilce = 74 eklendi (son değer 72 Aciklama idi).
// =============================================================================

using System.ComponentModel;

namespace ToptanSatisTakip.Common.Enums
{
    public enum KartTuru : byte
    {
        // ── Coğrafi / Organizasyonel ─────────────────────────────────────────────

        /// <summary>
        /// Şirket ana kartı. KULLANILMIYOR — Model/Bll/UI katmanında karşılığı
        /// yok (referans projeden kalma). KurumBilgileri (Kod 68) firma
        /// bilgilerini zaten tek kayıt olarak karşılıyor. Değer sona
        /// eklenmiş kartlarla çakışmaması için silinmedi, sadece not düşüldü.
        /// </summary>
        [Description("Şirket Kartı")]
        Sirket = 1,

        /// <summary>Firma şubesi kartı. Kasa, banka, sipariş ve fatura şubeye bağlıdır.</summary>
        [Description("Şube Kartı")]
        Sube = 2,

        /// <summary>Stok depolama alanı kartı. Şubeye bağlıdır.</summary>
        [Description("Depo Kartı")]
        Depo = 3,

        /// <summary>Müşteri/plasiyer coğrafi bölge kartı. Satış raporlarında filtreleme için.</summary>
        [Description("Bölge Kartı")]
        Bolge = 4,

        // ── Cari / Müşteri / Tedarikçi ───────────────────────────────────────────

        /// <summary>Müşteri, tedarikçi ve acente cari kartı. CariTuru ile ayrımı yapılır.</summary>
        [Description("Cari Kartı")]
        Cari = 5,

        /// <summary>Saha satış temsilcisi (plasiyer) kartı.</summary>
        [Description("Plasiyer Kartı")]
        Plasiyer = 9,

        /// <summary>
        /// Cari karta ait iletişim bilgileri kartı. KULLANILMIYOR — Model/Bll/UI
        /// katmanında karşılığı yok (referans projeden kalma). Cari entity'si
        /// zaten Telefon/Email gibi alanları doğrudan taşıyor.
        /// </summary>
        [Description("İletişim Kartı")]
        Iletisim = 10,

        // ── Stok / Ürün ──────────────────────────────────────────────────────────

        /// <summary>Ana stok kartı. Tayt ve pijama ürünleri için.</summary>
        [Description("Stok Kartı")]
        Stok = 11,

        /// <summary>Ana ürün grubu kartı. Örn: Tayt, Pijama.</summary>
        [Description("Ürün Grubu Kartı")]
        UrunGrubu = 12,

        /// <summary>Ürün alt kategorisi kartı. Örn: Kısa Kol Pijama, Uzun Kol Pijama.</summary>
        [Description("Ürün Kategorisi Kartı")]
        UrunKategorisi = 13,

        /// <summary>Stok marka kartı.</summary>
        [Description("Marka Kartı")]
        Marka = 14,

        /// <summary>Stok birimi kartı. Toptan satışta: Adet, 12'li Paket, 50'li Paket, Çuval.</summary>
        [Description("Birim Kartı")]
        Birim = 15,

        /// <summary>Ürün beden/renk varyant kartı. S, M, L, XL, Karışık Beden.</summary>
        [Description("Varyant Kartı")]
        Varyant = 17,

        // ── Fiyatlandırma / İndirim ───────────────────────────────────────────────

        /// <summary>İndirim türü tanım kartı. Örn: Sezon İndirimi, Toplu Alım.</summary>
        [Description("İndirim Türü Kartı")]
        IndirimTuru = 20,

        /// <summary>Ürün/ürün grubuna uygulanan indirim kartı.</summary>
        [Description("İndirim Kartı")]
        Indirim = 21,

        /// <summary>Kampanya promosyon kartı. Şubeye özel tanımlanabilir.</summary>
        [Description("Promosyon Kartı")]
        Promosyon = 22,

        // ── Satış ────────────────────────────────────────────────────────────────

        /// <summary>Müşteri satış sipariş kartı. Onayla → İrsaliye → Fatura akışı izler.</summary>
        [Description("Sipariş Kartı")]
        Siparis = 24,

        /// <summary>Satış faturası ve iade faturası kartı.</summary>
        [Description("Satış Faturası Kartı")]
        SatisFaturasi = 26,

        /// <summary>Satış sevk irsaliyesi kartı.</summary>
        [Description("İrsaliye Kartı")]
        Irsaliye = 27,

        /// <summary>
        /// KULLANILMIYOR — iade faturası ayrı bir ekran değil, SatisFaturasi (26)
        /// kartındaki FaturaTuru.SatisIadeFaturasi ile aynı SatisFaturaEditForm/
        /// ListForm üzerinden yönetiliyor. Id sabitliği için değer korunuyor.
        /// </summary>
        [Description("İade Faturası Kartı")]
        IadeFaturasi = 28,

        // ── Satın Alma ───────────────────────────────────────────────────────────

        /// <summary>Tedarikçiye verilen satın alma sipariş kartı.</summary>
        [Description("Satın Alma Sipariş Kartı")]
        SatinAlmaSiparis = 29,

        /// <summary>Tedarikçiden gelen satın alma fatura kartı.</summary>
        [Description("Satın Alma Faturası Kartı")]
        SatinAlmaFaturasi = 30,

        /// <summary>Tedarikçiden gelen mal giriş irsaliyesi kartı.</summary>
        [Description("Satın Alma İrsaliyesi Kartı")]
        SatinAlmaIrsaliyesi = 31,

        // ── Stok Hareketleri ─────────────────────────────────────────────────────
        // KULLANILMIYOR (33-37) — bu 5 hareket türü ayrı ekranlar olarak
        // planlanmıştı ama tek bir birleşik ledger'a (StokHareketleri = 76,
        // StokHareketleriListForm/StokHareketEkleForm) taşındı; StokHareketTuru
        // enum'ı hareket türünü satır bazında ayırt ediyor. Id sabitliği için
        // değerler korunuyor.

        /// <summary>KULLANILMIYOR — bkz. StokHareketleri (76).</summary>
        [Description("Stok Giriş Kartı")]
        StokGiris = 33,

        /// <summary>KULLANILMIYOR — bkz. StokHareketleri (76).</summary>
        [Description("Stok Çıkış Kartı")]
        StokCikis = 34,

        /// <summary>KULLANILMIYOR — bkz. StokHareketleri (76).</summary>
        [Description("Stok Transfer Kartı")]
        StokTransfer = 35,

        /// <summary>KULLANILMIYOR — bkz. StokHareketleri (76).</summary>
        [Description("Stok Sayım Kartı")]
        StokSayim = 36,

        /// <summary>KULLANILMIYOR — bkz. StokHareketleri (76).</summary>
        [Description("Fire / Zayi Kartı")]
        FireZayi = 37,

        // ── Finans / Kasa / Banka ────────────────────────────────────────────────

        /// <summary>Nakit kasa kartı. Makbuz formunda nakit tahsilat/ödeme için seçilir.</summary>
        [Description("Kasa Kartı")]
        Kasa = 38,

        /// <summary>Banka tanım kartı. Alt şubeler bu kartla ilişkilidir.</summary>
        [Description("Banka Kartı")]
        Banka = 39,

        /// <summary>Banka şubesi kartı. Banka hesabı bu şubeye bağlıdır.</summary>
        [Description("Banka Şube Kartı")]
        BankaSube = 40,

        /// <summary>Banka hesap kartı. Makbuz formunda banka tahsilat/ödeme için seçilir.</summary>
        [Description("Banka Hesap Kartı")]
        BankaHesap = 41,

        /// <summary>
        /// Tahsilat makbuzu kartı. Müşteriden para tahsil edilince kesilir.
        /// NOT: Makbuz entity'si MakbuzTuru enum'u ile Tahsilat/Ödeme/Virman
        /// türlerinin TÜMÜNÜ tek tabloda tutar (StokHareketleri/Irsaliye'deki
        /// "tek entity + tür enum'u" deseniyle aynı) — MakbuzListForm/
        /// MakbuzEditForm birleşik tek ekran olarak bu kart türünü (42)
        /// yetki kontrolü için kullanır. OdemeMakbuzu (43) ve Virman (44)
        /// ayrı ayrı KULLANILMIYOR (gelecekte tür bazlı ayrı yetkilendirme
        /// gerekirse değerlendirilebilir — bkz. o alanlardaki not).
        /// </summary>
        [Description("Tahsilat Makbuzu")]
        TahsilatMakbuzu = 42,

        /// <summary>
        /// Ödeme makbuzu kartı. KULLANILMIYOR — MakbuzListForm/MakbuzEditForm
        /// birleşik ekranı yetki kontrolü için TahsilatMakbuzu (42) kullanır,
        /// bkz. o alandaki not.
        /// </summary>
        [Description("Ödeme Makbuzu")]
        OdemeMakbuzu = 43,

        /// <summary>
        /// Virman kartı. KULLANILMIYOR — MakbuzListForm/MakbuzEditForm birleşik
        /// ekranı yetki kontrolü için TahsilatMakbuzu (42) kullanır, bkz. o
        /// alandaki not.
        /// </summary>
        [Description("Virman Kartı")]
        Virman = 44,

        /// <summary>Ödeme türü tanım kartı. Nakit, Çek, Havale, EFT, Kredi Kartı vb.</summary>
        [Description("Ödeme Türü Kartı")]
        OdemeTuru = 47,

        // ── Muhasebe ─────────────────────────────────────────────────────────────

        /// <summary>Muhasebe hesap planı kartı. 100 Kasa, 120 Alıcılar, 600 Satışlar gibi ana hesapları tanımlar.</summary>
        [Description("Hesap Planı Kartı")]
        HesapPlani = 48,

        /// <summary>Muhasebe fişi kartı. Fatura ve makbuz işlemlerinde otomatik oluşturulur. Her fişte borç = alacak olmalıdır.</summary>
        [Description("Muhasebe Fişi Kartı")]
        MuhasebeFisi = 49,

        /// <summary>Masraf merkezi kartı. Giderleri bölümlere göre takip eder.</summary>
        [Description("Masraf Merkezi Kartı")]
        MasrafMerkezi = 50,

        // ── Raporlar ─────────────────────────────────────────────────────────────

        /// <summary>Stok mevcut durumu raporu.</summary>
        [Description("Stok Durum Raporu")]
        StokDurumRaporu = 52,

        /// <summary>Stok giriş/çıkış hareket raporu.</summary>
        [Description("Stok Hareket Raporu")]
        StokHareketRaporu = 53,

        /// <summary>Satış fatura raporu.</summary>
        [Description("Satış Raporu")]
        SatisRaporu = 54,

        /// <summary>Satın alma fatura raporu.</summary>
        [Description("Satın Alma Raporu")]
        SatinAlmaRaporu = 55,

        /// <summary>Cari hesap borç/alacak/bakiye raporu.</summary>
        [Description("Cari Hesap Raporu")]
        CariHesapRaporu = 56,

        /// <summary>Vadesi geçen alacakların yaşlandırma raporu. 0-30, 31-60, 61-90, 90+ gün.</summary>
        [Description("Yaşlandırma Raporu")]
        YaslandirmaRaporu = 57,

        /// <summary>Makbuz bazlı tahsilat raporu.</summary>
        [Description("Tahsilat Raporu")]
        TahsilatRaporu = 58,

        /// <summary>Gelir/gider kâr-zarar raporu.</summary>
        [Description("Kâr / Zarar Raporu")]
        KarZararRaporu = 59,

        /// <summary>Depo bazlı stok miktar raporu.</summary>
        [Description("Depo Bazlı Stok Raporu")]
        DepoBazliStokRaporu = 60,

        /// <summary>Plasiyer bazlı satış performans raporu.</summary>
        [Description("Plasiyer Satış Raporu")]
        PlasiyerSatisRaporu = 61,

        /// <summary>Fatura dönemi icmal raporu.</summary>
        [Description("Fatura İcmal Raporu")]
        FaturaIcmalRaporu = 62,

        /// <summary>Kullanıcı tarafından tasarlanan özel rapor.</summary>
        [Description("Kullanıcı Tanımlı Rapor")]
        KullaniciTanimliRapor = 63,

        /// <summary>DevExpress XtraReport şablon tasarım kartı.</summary>
        [Description("Rapor Tasarım")]
        RaporTasarim = 64,

        // ── Sistem / Yönetim ─────────────────────────────────────────────────────

        /// <summary>Sistem kullanıcı kartı. Login, şifre ve rol bilgisi içerir.</summary>
        [Description("Kullanıcı Kartı")]
        Kullanici = 65,

        /// <summary>Kullanıcı rol tanım kartı. Her role CRUD yetkileri tanımlanır.</summary>
        [Description("Rol Kartı")]
        Rol = 66,

        /// <summary>Rol bazlı kart türü yetki kartı. Görüntüle/Ekle/Değiştir/Sil.</summary>
        [Description("Yetki Kartı")]
        Yetki = 67,

        /// <summary>Firma/kurum bilgileri kartı. Fatura başlığında görünen firma bilgileri.</summary>
        [Description("Kurum / Firma Kartı")]
        Kurum = 68,

        /// <summary>Kullanıcı bazlı uygulama ayar kartı. Varsayılan kasa, banka, renkler.</summary>
        [Description("Kullanıcı Parametre Kartı")]
        KullaniciParametre = 69,

        /// <summary>Esnek sınıflandırma kodu kartı. Cari, stok gibi kartlara atanır.</summary>
        [Description("Özel Kod Kartı")]
        OzelKod = 70,

        /// <summary>Grid filtre şablonu kartı. Kullanıcının kaydettiği grid filtreleme şablonları bu kartla saklanır.</summary>
        [Description("Filtre Kartı")]
        Filtre = 71,

        /// <summary>Vadesi geçen ödeme belgesi görüşme notu kartı.</summary>
        [Description("Açıklama Kartı")]
        Aciklama = 72,

        // ── Coğrafi (Adres) ──────────────────────────────────────────────────────
        // NOT: Şube adres seçiminde kullanılır. Mevcut değerlerin sonuna eklendi.

        /// <summary>
        /// Türkiye il kartı.
        /// Şube adres seçiminde IlListForm üzerinden seçilir.
        /// Il entity'si BaseEntity'den türer — Durum alanı yoktur.
        /// </summary>
        [Description("İl Kartı")]
        Il = 73,

        /// <summary>
        /// Türkiye ilçe kartı.
        /// İl seçiminden sonra o ile ait ilçeler IlceListForm'da listelenir.
        /// Ilce entity'si BaseEntity'den türer — Durum alanı yoktur.
        /// </summary>
        [Description("İlçe Kartı")]
        Ilce = 74,

        /// <summary>
        /// E-posta gönderim (SMTP) parametre kartı. Tahsilat hatırlatma/vade
        /// uyarısı gibi otomatik bildirimler için sunucu ayarlarını içerir.
        /// Sistemde tek kayıt bulunur.
        /// </summary>
        [Description("Mail Parametre Kartı")]
        MailParametre = 75,

        /// <summary>
        /// Stok hareket defteri görünümü. StokGiris/StokCikis/StokTransfer/
        /// StokSayim/FireZayi (33-37) hareket türlerinin TÜMÜNÜN birleşik
        /// listelendiği tek ledger ekranının yetki kontrolü içindir —
        /// StokHareketleriListForm/StokHareketEkleForm bu kart türünü kullanır.
        /// </summary>
        [Description("Stok Hareketleri")]
        StokHareketleri = 76,

        /// <summary>
        /// Vadesi geçen ödeme belgeleri (çek/senet/havale) görünümü. Satış
        /// faturasına bağlı OdemeBilgileri kayıtlarının salt-okunur ledger
        /// ekranının yetki kontrolü içindir — OdemeBilgileriListForm bu kart
        /// türünü kullanır. Buradan seçilen bir belgeye GecikmeAciklamalari
        /// (görüşme notu) eklenebilir.
        /// </summary>
        [Description("Vadesi Geçen Ödemeler")]
        OdemeBilgileri = 77,

        /// <summary>
        /// Kademeli (miktar bazlı) ve isteğe bağlı cari bazlı fiyat listesi
        /// kartı. FiyatListesiEditForm/ListForm bu kart türünü kullanır.
        /// </summary>
        [Description("Fiyat Listesi Kartı")]
        FiyatListesi = 78,

        /// <summary>
        /// Tüm çek/senet ödeme belgelerinin (vadesi geçmiş olsun olmasın)
        /// mevcut durumunu gösteren portföy görünümü. CekSenetPortfoyListForm
        /// bu kart türünü kullanır — OdemeBilgileri (77) "vadesi geçenler"
        /// ledger'ından farklı olarak burada TÜM portföy listelenir.
        /// </summary>
        [Description("Çek / Senet Portföyü")]
        CekSenetPortfoyu = 79,

        /// <summary>
        /// e-Fatura/e-Arşiv/e-İrsaliye gönderim kayıtları görünümü.
        /// EFaturaListForm bu kart türünü kullanır. IEFaturaEntegrasyonServisi
        /// şu an stub olduğundan (GİB entegratör anlaşması yok) tüm gönderimler
        /// Hata durumunda kaydedilir — bkz. EFaturaBelgesiBll.Gonder().
        /// </summary>
        [Description("e-Belge Gönderim Kayıtları")]
        EFaturaBelgesi = 80,

        /// <summary>
        /// Kasa giriş/çıkış hareket dökümü — MakbuzBll.Insert() Kasa hesaplı
        /// Tahsilat/Ödeme/Virman makbuzlarında otomatik oluşturur.
        /// KasaHareketleriListForm bu kart türünü kullanır.
        /// </summary>
        [Description("Kasa Hareketleri")]
        KasaHareketleri = 81,

        /// <summary>
        /// Kullanıcı bazlı şube erişim kısıtlamaları — GeneralFunctions.
        /// SubeYetkiKontrolu() bu kayıtları okur. KullaniciBirimYetkileriListForm
        /// bu kart türünü kullanır.
        /// </summary>
        [Description("Kullanıcı Şube Yetkileri")]
        KullaniciBirimYetkileri = 82,

        // ── Personel / İK ────────────────────────────────────────────────────────

        /// <summary>Personel/İK departman (bölüm) tanım kartı. Örn: Satış, Muhasebe, Depo.</summary>
        [Description("Departman Kartı")]
        Departman = 83,

        /// <summary>Personel/İK ana kartı. Şube/departman ataması, işe giriş-çıkış ve maaş bilgisi içerir.</summary>
        [Description("Personel Kartı")]
        Personel = 84,

        // ── e-Fatura Entegrasyonu ────────────────────────────────────────────────

        /// <summary>
        /// e-Fatura entegratör API bağlantı ayarları (Adres/Kullanıcı/Şifre/VKN).
        /// Sistemde tek kayıt bulunur — MailParametre/Kurum ile aynı singleton
        /// desen. EFaturaBelgesiBll bu ayarları okuyup gönderim servisini seçer.
        /// </summary>
        [Description("e-Fatura API Ayarları")]
        EFaturaApiAyarlari = 85,

        /// <summary>
        /// İşlem denetim izi (audit log) — BaseBll.BaseInsert/BaseUpdate/
        /// BaseDelete tarafından otomatik yazılan kayıtları gösteren
        /// salt-okunur ekran.
        /// </summary>
        [Description("İşlem Denetim İzi")]
        IslemGunlugu = 86,

        /// <summary>
        /// Otomatik sipariş önerisi (reorder point) — Stok.KritikStokMiktari
        /// seviyesinin altına düşen stokları, son 30 gün tüketim hızıyla
        /// birlikte listeleyip seçilenlerden tek tıkla Satın Alma Siparişi
        /// oluşturmaya izin veren ekran.
        /// </summary>
        [Description("Sipariş Önerisi")]
        SiparisOnerisi = 87,

        /// <summary>
        /// WhatsApp/SMS ödeme hatırlatma ayarları — sistemde tek kayıt
        /// bulunan singleton kart (EFaturaApiAyarlari ile aynı desen).
        /// </summary>
        [Description("Mesaj Hatırlatma Ayarları")]
        MesajAyarlari = 88,

        /// <summary>
        /// Banka hesabı giriş/çıkış hareket dökümü — MakbuzBll.Insert() Banka
        /// hesaplı Tahsilat/Ödeme/Virman makbuzlarında otomatik oluşturur.
        /// KasaHareketleri ile birebir aynı desen — bkz. o kart türü.
        /// BankaHareketleriListForm bu kart türünü kullanır.
        /// </summary>
        [Description("Banka Hareketleri")]
        BankaHareketleri = 89,

        /// <summary>
        /// Masraf Merkezi harcama girişi — Maaş/Elektrik/Su/Kira/Tadilat-
        /// Tamirat/Diğer gider türlerini bir Masraf Merkezi kartına bağlar.
        /// MasrafHareketiEditForm/ListForm bu kart türünü kullanır.
        /// </summary>
        [Description("Masraf Girişi")]
        MasrafHareketi = 90,
    }
}