using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using ToptanSatisTakip.Bll.Base;
using ToptanSatisTakip.Bll.Interfaces;
using ToptanSatisTakip.Data.Contexts;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;
using System.Linq;

namespace ToptanSatisTakip.Bll.General
{
    /// <summary>
    /// Muhasebe otomasyonu.
    /// Fatura/makbuz işlemlerinde otomatik muhasebe fişi oluşturur.
    ///
    /// KULLANIM:
    ///   SatisFaturaBll.Insert() çağrısından SONRA bu sınıf tetiklenir.
    ///   API veya WinForms fark etmez — iş mantığı burada.
    /// </summary>
    public class MuhasebeOtomasyonBll : BaseHareketBll<MuhasebeFisKalemleri, ToptanSatisContext>,
        IBaseHareketSelectBll<MuhasebeFisKalemleri>
    {
        /// <summary>
        /// Belirli bir muhasebe fişine ait kalemleri (borç/alacak satırlarını)
        /// listeler. MuhasebeFisiEditForm'daki salt-okunur kalem grid'i için
        /// kullanılır. Id auto-increment olduğundan Id'ye göre sıralamak,
        /// Kalem() çağrılarının (borç önce, alacak sonra) eklenme sırasını korur.
        /// </summary>
        public IEnumerable<BaseHareketEntity> List(Expression<Func<MuhasebeFisKalemleri, bool>> filter)
        {
            return List(filter, x => new MuhasebeFisKalemleriL
            {
                Id = x.Id,
                MuhasebeFisiId = x.MuhasebeFisiId,
                HesapPlaniId = x.HesapPlaniId,
                HesapKodu = x.HesapPlani.Kod,
                HesapAdi = x.HesapPlani.HesapAdi,
                BorcTutari = x.BorcTutari,
                AlacakTutari = x.AlacakTutari,
                CariId = x.CariId,
                CariAdi = x.Cari != null ? x.Cari.CariAdi : null,
                Aciklama = x.Aciklama
            }).OrderBy(x => x.Id).ToList();
        }

        // ── Hesap Planı Kodları (Config'den okunabilir hale getirilebilir) ───────
        private const string HESAP_ALICILAR = "120"; // Müşteri cari
        private const string HESAP_SATISLAR = "600"; // Yurt içi satışlar
        private const string HESAP_IADE = "610"; // Satıştan iadeler
        private const string HESAP_ISKONTO = "611"; // Satış iskontoları
        private const string HESAP_KDV_HESAP = "391"; // Hesaplanan KDV
        private const string HESAP_KDV_INDIRL = "191"; // İndirilecek KDV
        private const string HESAP_STOK = "153"; // Ticari mallar
        private const string HESAP_STMM = "620"; // Satılan mal maliyeti
        private const string HESAP_KASA = "100"; // Kasa
        private const string HESAP_BANKALAR = "102"; // Bankalar
        private const string HESAP_SATICILAR = "320"; // Tedarikçi cari

        // Masraf Merkezi gider hesapları — Tek Düzen Hesap Planı'nda bunların
        // hepsi 770 Genel Yönetim Giderleri altında alt hesap (770.01, 770.02
        // vb.) olarak tutulur; bu sistemde alt hesap desteği olmadığından
        // (bkz. HesapPlani — düz 3 haneli kod listesi) her masraf türü kendi
        // ana hesap kodunu alır. bkz. Data.Migrations.Configuration.Seed()
        // — bu kodlar HesapPlani'na orada eklenir.
        private const string HESAP_GIDER_MAAS = "770"; // Personel (maaş) gideri
        private const string HESAP_GIDER_ELEKTRIK = "771"; // Elektrik gideri
        private const string HESAP_GIDER_SU = "772"; // Su gideri
        private const string HESAP_GIDER_KIRA = "773"; // Kira gideri
        private const string HESAP_GIDER_TADILAT_TAMIRAT = "774"; // Tadilat/Tamirat gideri
        private const string HESAP_GIDER_DIGER = "775"; // Diğer genel yönetim gideri

        // ── Satış Faturası Fişi ──────────────────────────────────────────────────

        /// <summary>
        /// Satış faturası kesilince çağrılır.
        ///
        /// BORÇ  : 120 Alıcılar      = Fatura toplam (KDV dahil)
        /// ALACAK: 600 Yurt İçi Sat. = KDV hariç tutar
        /// ALACAK: 391 Hesap. KDV    = KDV tutarı
        /// </summary>
        public bool SatisFaturasiAcildi(SatisFatura fatura, long kullaniciId)
        {
            var fis = YeniFis("SF", fatura.FaturaTarihi, fatura.Id,
                fatura.Kod, fatura.SubeId, kullaniciId,
                string.Format("Satış Faturası: {0}", fatura.Kod));

            fis.Kalemler = new List<MuhasebeFisKalemleri>
            {
                // BORÇ — Alıcılar (müşteri bize borçlandı)
                Kalem(fis, HESAP_ALICILAR,  fatura.GenelToplam, 0,           fatura.CariId),
                // ALACAK — Satışlar
                Kalem(fis, HESAP_SATISLAR,  0, fatura.KdvHaricTutar,         null),
                // ALACAK — Hesaplanan KDV
                Kalem(fis, HESAP_KDV_HESAP, 0, fatura.KdvTutari,             null),
            };

            // İskonto varsa
            var iskonto = fatura.GenelToplam - fatura.KdvHaricTutar - fatura.KdvTutari;
            if (iskonto > 0)
                fis.Kalemler.Add(Kalem(fis, HESAP_ISKONTO, iskonto, 0, null));

            return FisiKaydet(fis);
        }

        /// <summary>
        /// Satış iade faturası kesilince — satış fişinin tersi.
        /// </summary>
        public bool SatisIadeFaturasiAcildi(SatisFatura iade, long kullaniciId)
        {
            var fis = YeniFis("IA", iade.FaturaTarihi, iade.Id,
                iade.Kod, iade.SubeId, kullaniciId,
                string.Format("İade Faturası: {0}", iade.Kod));

            fis.Kalemler = new List<MuhasebeFisKalemleri>
            {
                Kalem(fis, HESAP_IADE,      iade.KdvHaricTutar, 0,       null),
                Kalem(fis, HESAP_KDV_INDIRL, iade.KdvTutari,    0,       null),
                Kalem(fis, HESAP_ALICILAR,   0, iade.GenelToplam,        iade.CariId),
            };

            return FisiKaydet(fis);
        }

        // ── Tahsilat Fişi ────────────────────────────────────────────────────────

        /// <summary>
        /// Tahsilat makbuzu kesilince çağrılır.
        ///
        /// BORÇ  : 100 Kasa / 102 Banka = Tahsil edilen
        /// ALACAK: 120 Alıcılar         = Tahsil edilen
        /// </summary>
        public bool TahsilatMakbuzuKesildi(
            Makbuz makbuz,
            decimal tutar,
            long cariId,
            long kullaniciId)
        {
            var hesapKodu = makbuz.HesapTuru == Common.Enums.MakbuzHesapTuru.Kasa
                ? HESAP_KASA
                : HESAP_BANKALAR;

            var fis = YeniFis("TH", makbuz.Tarih, makbuz.Id,
                makbuz.Kod, makbuz.SubeId, kullaniciId,
                string.Format("Tahsilat: {0}", makbuz.Kod));

            fis.Kalemler = new List<MuhasebeFisKalemleri>
            {
                Kalem(fis, hesapKodu,      tutar, 0,    null),
                Kalem(fis, HESAP_ALICILAR, 0,     tutar, cariId),
            };

            return FisiKaydet(fis);
        }

        /// <summary>
        /// Müşteriye nakit/banka geri ödeme (iade) yapılınca çağrılır — fazla
        /// tahsilat veya iade faturası sonrası nakit iadesi. Tedarikçi ödemesi
        /// DEĞİLDİR — OdemeMakbuzuKesildi()'nin aksine 320 Satıcılar değil,
        /// TahsilatMakbuzuKesildi()'nin ters kaydı olarak 120 Alıcılar kullanır.
        ///
        /// BORÇ  : 120 Alıcılar          = Geri ödenen tutar
        /// ALACAK: 100 Kasa / 102 Banka  = Geri ödenen tutar
        /// </summary>
        public bool GeriOdemeYapildi(
            GeriOdemeBilgileri geriOdeme,
            long cariId,
            long subeId,
            long kullaniciId,
            string kaynakBelgeNo)
        {
            var hesapKodu = geriOdeme.HesapTuru == Common.Enums.MakbuzHesapTuru.Kasa
                ? HESAP_KASA
                : HESAP_BANKALAR;

            var fis = YeniFis("GO", geriOdeme.Tarih, geriOdeme.FaturaId, kaynakBelgeNo,
                subeId, kullaniciId,
                string.Format("Geri Ödeme: {0}", kaynakBelgeNo));

            fis.Kalemler = new List<MuhasebeFisKalemleri>
            {
                Kalem(fis, HESAP_ALICILAR, geriOdeme.Tutar, 0,               cariId),
                Kalem(fis, hesapKodu,      0,               geriOdeme.Tutar, null),
            };

            return FisiKaydet(fis);
        }

        /// <summary>
        /// Ödeme makbuzu kesilince çağrılır (tedarikçiye nakit/banka ödemesi).
        ///
        /// BORÇ  : 320 Satıcılar     = Ödenen tutar
        /// ALACAK: 100 Kasa / 102 Banka = Ödenen tutar
        /// </summary>
        public bool OdemeMakbuzuKesildi(Makbuz makbuz, decimal tutar, long cariId, long kullaniciId)
        {
            var hesapKodu = makbuz.HesapTuru == Common.Enums.MakbuzHesapTuru.Kasa
                ? HESAP_KASA
                : HESAP_BANKALAR;

            var fis = YeniFis("OD", makbuz.Tarih, makbuz.Id,
                makbuz.Kod, makbuz.SubeId, kullaniciId,
                string.Format("Ödeme: {0}", makbuz.Kod));

            fis.Kalemler = new List<MuhasebeFisKalemleri>
            {
                Kalem(fis, HESAP_SATICILAR, tutar, 0,     cariId),
                Kalem(fis, hesapKodu,       0,     tutar, null),
            };

            return FisiKaydet(fis);
        }

        /// <summary>
        /// Virman (Kasa ↔ Banka transferi) yapılınca çağrılır. Cari hesap
        /// etkilenmez — sadece iki öz kaynak hesabı arasında para hareketi olur.
        /// Makbuz.HesapTuru burada HEDEF hesabı belirtir (paranın gittiği yer);
        /// kaynak hesap otomatik olarak diğeri kabul edilir.
        ///
        /// BORÇ  : Hedef hesap (Kasa/Banka)
        /// ALACAK: Kaynak hesap (Banka/Kasa)
        /// </summary>
        public bool VirmanYapildi(Makbuz makbuz, decimal tutar, long kullaniciId)
        {
            var hedefHesap = makbuz.HesapTuru == Common.Enums.MakbuzHesapTuru.Kasa
                ? HESAP_KASA
                : HESAP_BANKALAR;
            var kaynakHesap = makbuz.HesapTuru == Common.Enums.MakbuzHesapTuru.Kasa
                ? HESAP_BANKALAR
                : HESAP_KASA;

            var fis = YeniFis("VR", makbuz.Tarih, makbuz.Id,
                makbuz.Kod, makbuz.SubeId, kullaniciId,
                string.Format("Virman: {0}", makbuz.Kod));

            fis.Kalemler = new List<MuhasebeFisKalemleri>
            {
                Kalem(fis, hedefHesap,  tutar, 0,     null),
                Kalem(fis, kaynakHesap, 0,     tutar, null),
            };

            return FisiKaydet(fis);
        }

        // ── Masraf Merkezi Fişi ──────────────────────────────────────────────────

        /// <summary>
        /// Masraf Merkezi harcama girişi kaydedilince çağrılır.
        ///
        /// BORÇ  : Masraf türüne göre gider hesabı = Tutar
        /// ALACAK: 100 Kasa / 102 Banka               = Tutar
        /// </summary>
        public bool MasrafGirisi(MasrafHareketi harcama, long kullaniciId)
        {
            var hesapKodu = GiderHesapKodu(harcama.MasrafTuru);
            var kasaBankaKodu = harcama.HesapTuru == Common.Enums.MakbuzHesapTuru.Kasa
                ? HESAP_KASA
                : HESAP_BANKALAR;

            var fis = YeniFis("MG", harcama.Tarih, harcama.Id,
                harcama.Kod, harcama.SubeId, kullaniciId,
                string.Format("Masraf Girişi: {0}", harcama.Kod));

            fis.Kalemler = new List<MuhasebeFisKalemleri>
            {
                Kalem(fis, hesapKodu,      harcama.Tutar, 0,             null),
                Kalem(fis, kasaBankaKodu,  0,             harcama.Tutar, null),
            };

            return FisiKaydet(fis);
        }

        /// <summary>MasrafTuru'nü ilgili gider hesap koduna eşler — bkz. HESAP_GIDER_* sabitleri.</summary>
        private static string GiderHesapKodu(Common.Enums.MasrafTuru tur)
        {
            switch (tur)
            {
                case Common.Enums.MasrafTuru.Maas: return HESAP_GIDER_MAAS;
                case Common.Enums.MasrafTuru.Elektrik: return HESAP_GIDER_ELEKTRIK;
                case Common.Enums.MasrafTuru.Su: return HESAP_GIDER_SU;
                case Common.Enums.MasrafTuru.Kira: return HESAP_GIDER_KIRA;
                case Common.Enums.MasrafTuru.TadilatTamirat: return HESAP_GIDER_TADILAT_TAMIRAT;
                default: return HESAP_GIDER_DIGER;
            }
        }

        // ── Satın Alma Fişi ──────────────────────────────────────────────────────

        /// <summary>
        /// Satın alma faturası gelince.
        ///
        /// BORÇ  : 153 Ticari Mallar = Mal tutarı (KDV hariç)
        /// BORÇ  : 191 İndir. KDV   = KDV tutarı
        /// ALACAK: 320 Satıcılar    = Toplam tutar
        /// </summary>
        public bool SatinAlmaFaturasiGeldi(SatinAlmaFatura fatura, long kullaniciId)
        {
            var fis = YeniFis("SA", fatura.FaturaTarihi, fatura.Id,
                fatura.Kod, fatura.SubeId, kullaniciId,
                string.Format("Satın Alma: {0}", fatura.Kod));

            fis.Kalemler = new List<MuhasebeFisKalemleri>
            {
                Kalem(fis, HESAP_STOK,       fatura.GenelToplam - fatura.KdvTutari, 0,         null),
                Kalem(fis, HESAP_KDV_INDIRL, fatura.KdvTutari,                      0,         null),
                Kalem(fis, HESAP_SATICILAR,  0,                                      fatura.GenelToplam, fatura.CariId),
            };

            return FisiKaydet(fis);
        }

        /// <summary>
        /// Satın alma faturası iptal edilince — SatinAlmaFaturasiGeldi fişinin
        /// tersi. Satış tarafında SatisFaturaBll.IptalEt bunu SatisIadeFaturasiAcildi
        /// ile yapıyor; satın alma tarafında ayrı bir "iade faturası" kavramı
        /// olmadığından burada doğrudan ters kayıt üretilir.
        ///
        /// BORÇ  : 320 Satıcılar    = Toplam tutar
        /// ALACAK: 153 Ticari Mallar = Mal tutarı (KDV hariç)
        /// ALACAK: 191 İndir. KDV   = KDV tutarı
        /// </summary>
        public bool SatinAlmaFaturasiIptalEdildi(SatinAlmaFatura fatura, long kullaniciId)
        {
            var fis = YeniFis("SI", fatura.FaturaTarihi, fatura.Id,
                fatura.Kod, fatura.SubeId, kullaniciId,
                string.Format("Satın Alma İptali: {0}", fatura.Kod));

            fis.Kalemler = new List<MuhasebeFisKalemleri>
            {
                Kalem(fis, HESAP_SATICILAR,  fatura.GenelToplam, 0,                                     fatura.CariId),
                Kalem(fis, HESAP_STOK,       0,                  fatura.GenelToplam - fatura.KdvTutari, null),
                Kalem(fis, HESAP_KDV_INDIRL, 0,                  fatura.KdvTutari,                      null),
            };

            return FisiKaydet(fis);
        }

        // ── Yardımcı Metodlar ────────────────────────────────────────────────────

        private MuhasebeFisi YeniFis(
            string fisTuru, DateTime tarih,
            long kaynakId, string kaynakNo,
            long subeId, long kullaniciId,
            string aciklama)
        {
            return new MuhasebeFisi
            {
                Id = YeniFisId(),   // Fiş başlığı için benzersiz Id — kalemler buna FK ile bağlanır
                Kod = string.Empty, // FisiKaydet() içinde YeniKodVer() ile doldurulacak
                FisTuru = fisTuru,
                FisTarihi = tarih,
                KaynakBelgeId = kaynakId,
                KaynakBelgeNo = kaynakNo,
                SubeId = subeId,
                KullaniciId = kullaniciId,
                Aciklama = aciklama,
                Kalemler = new List<MuhasebeFisKalemleri>()
            };
        }

        private MuhasebeFisKalemleri Kalem(
            MuhasebeFisi fis,
            string hesapKodu,
            decimal borc,
            decimal alacak,
            long? cariId)
        {
            // Hesap planı kodundan Id çek
            var hesap = ListEntity<HesapPlani, HesapPlani>(
                x => x.Kod == hesapKodu, x => x)
                .FirstOrDefault();

            if (hesap == null)
                throw new Exception(string.Format(
                    "Hesap planında '{0}' kodu bulunamadı. Lütfen hesap planını kontrol edin.", hesapKodu));

            return new MuhasebeFisKalemleri
            {
                MuhasebeFisiId = fis.Id, // ÖNEMLİ: bu alan hiç set edilmiyordu (0 kalıyordu) —
                                          // var olmayan bir MuhasebeFisi.Id=0'a FK ile bağlanmaya
                                          // çalışmak "Kart Silinemez" (SQL 547) hatasının kök nedeniydi.
                HesapPlaniId = hesap.Id,
                BorcTutari = borc,
                AlacakTutari = alacak,
                CariId = cariId,
                Aciklama = fis.Aciklama
            };
        }

        /// <summary>
        /// Fiş başlığını (MuhasebeFisi) VE kalemlerini (MuhasebeFisKalemleri)
        /// kaydeder. ÖNCE başlık kaydedilir — kalemler MuhasebeFisiId FK'sı ile
        /// buna bağlı olduğundan, başlık kaydedilmeden kalem eklemek FK ihlaline
        /// yol açar (bu metod daha önce SADECE kalemleri ekliyordu, başlığı hiç
        /// kaydetmiyordu — asıl hata buradaydı).
        /// </summary>
        private bool FisiKaydet(MuhasebeFisi fis)
        {
            using (var fisiBll = new MuhasebeFisiBll())
            {
                fis.Kod = fisiBll.YeniKodVer();
                if (!fisiBll.Insert(fis, x => x.Kod == fis.Kod))
                    return false;
            }

            var kalemler = new List<BaseHareketEntity>();
            foreach (var kalem in fis.Kalemler)
                kalemler.Add(kalem);

            return Insert(kalemler);
        }

        /// <summary>
        /// MuhasebeFisi için tarih-saat tabanlı benzersiz Id üretir. Bll
        /// katmanında IslemTuru.IdOlustur() uzantı metodu KULLANILAMAZ — o,
        /// UI.Win projesinde tanımlı ve Bll projesi UI katmanına bağımlı
        /// olamaz (yanlış yönde bağımlılık olurdu). Bu yüzden aynı algoritma
        /// (GeneralFunctions.IdOlustur ile birebir aynı format: yyyyMMddHHmmssfff
        /// + 2 rastgele rakam = 18 haneli long) burada bağımsız olarak uygulanıyor.
        /// </summary>
        private static long YeniFisId()
        {
            string SifirEkle(string deger) => deger.Length == 1 ? "0" + deger : deger;
            string UcBasamakYap(string deger)
            {
                switch (deger.Length)
                {
                    case 1: return "00" + deger;
                    case 2: return "0" + deger;
                    default: return deger;
                }
            }

            var now = DateTime.Now;
            var yil = now.Year.ToString();
            var ay = SifirEkle(now.Month.ToString());
            var gun = SifirEkle(now.Day.ToString());
            var saat = SifirEkle(now.Hour.ToString());
            var dakika = SifirEkle(now.Minute.ToString());
            var saniye = SifirEkle(now.Second.ToString());
            var milisaniye = UcBasamakYap(now.Millisecond.ToString());
            var random = SifirEkle(new Random().Next(0, 99).ToString());

            var idStr = yil + ay + gun + saat + dakika + saniye + milisaniye + random;
            return long.Parse(idStr);
        }
    }
}