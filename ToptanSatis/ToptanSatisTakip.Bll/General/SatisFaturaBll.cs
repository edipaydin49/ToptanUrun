// =============================================================================
// DOSYA   : SatisFaturaBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Satış faturası iş mantığı.
//           Müşterilere kesilen satış ve iade faturalarını yönetir.
//
//           OTOMATIK MUHASEbE AKIŞI:
//           Insert() çağrıldığında MuhasebeOtomasyonBll otomatik tetiklenir:
//             Satış Faturası → BORÇ 120 Alıcılar / ALACAK 600 Satışlar + 391 KDV
//             İade Faturası  → BORÇ 610 İade + 191 İndir.KDV / ALACAK 120 Alıcılar
//
//           İptal edilen fatura silinemez — Iptal=true + IptalTarihi doldurulur.
//           İptal sonrası ters muhasebe fişi IptalEt() tarafından oluşturulur.
//
// BAĞIMLI : Cari, Siparis, Plasiyer, Sube, OzelKod entity'lerine bağlıdır.
//           MuhasebeOtomasyonBll — otomatik muhasebe fişi için.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Windows.Forms;
using ToptanSatisTakip.Bll.Base;
using ToptanSatisTakip.Bll.Functions;
using ToptanSatisTakip.Bll.Interfaces;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Bll.General
{
    /// <summary>
    /// Satış faturası iş mantığı sınıfı.
    /// FaturaTuru: SatisFaturasi veya SatisIadeFaturasi olabilir.
    ///
    /// KAYDETME AKIŞI:
    ///   1. Insert(fatura, kullaniciId) çağrılır
    ///   2. Fatura veritabanına kaydedilir
    ///   3. MuhasebeOtomasyonBll otomatik tetiklenir
    ///   4. Borç/Alacak muhasebe fişi oluşturulur
    /// </summary>
    public class SatisFaturaBll : BaseGenelBll<SatisFatura>, IBaseCommonBll
    {
        public SatisFaturaBll() : base(KartTuru.SatisFaturasi) { }
        public SatisFaturaBll(Control ctrl) : base(ctrl, KartTuru.SatisFaturasi) { }

        // ── Sorgulama ────────────────────────────────────────────────────────────

        /// <summary>
        /// Tek fatura kaydını düzenleme formuna uygun SatisFaturaS DTO ile döndürür.
        /// Cari, plasiyer, şube ve özel kod adları join ile doldurulur.
        /// </summary>
        public override BaseEntity Single(Expression<Func<SatisFatura, bool>> filter)
        {
            return BaseSingle(filter, x => new SatisFaturaS
            {
                Id = x.Id,
                Kod = x.Kod,
                FaturaTuru = x.FaturaTuru,
                FaturaTarihi = x.FaturaTarihi,
                CariId = x.CariId,
                CariAdi = x.Cari.CariAdi,
                SiparisId = x.SiparisId,
                PlasiyerId = x.PlasiyerId,
                PlasiyerAdi = x.Plasiyer != null
                    ? x.Plasiyer.Adi + " " + x.Plasiyer.Soyadi : null,
                SubeId = x.SubeId,
                SubeAdi = x.Sube.SubeAdi,
                FaturaAdres = x.FaturaAdres,
                AraToplam = x.AraToplam,
                IndirimTutari = x.IndirimTutari,
                KdvHaricTutar = x.KdvHaricTutar,
                KdvTutari = x.KdvTutari,
                GenelToplam = x.GenelToplam,
                KdvSekli = x.KdvSekli,
                Iptal = x.Iptal,
                IptalTarihi = x.IptalTarihi,
                OzelKod1Id = x.OzelKod1Id,
                OzelKod1Adi = x.OzelKod1 != null ? x.OzelKod1.OzelKodAdi : null,
                OzelKod2Id = x.OzelKod2Id,
                OzelKod2Adi = x.OzelKod2 != null ? x.OzelKod2.OzelKodAdi : null,
                Aciklama = x.Aciklama
            });
        }

        /// <summary>
        /// Fatura listesini grid görünümüne uygun SatisFaturaL DTO ile döndürür.
        /// İptal edilen faturalar IptalTarihi ile birlikte gösterilir.
        /// Tarihe göre azalan sırada gelir (en yeni önce).
        /// </summary>
        public override IEnumerable<BaseEntity> List(Expression<Func<SatisFatura, bool>> filter)
        {
            var list = BaseList(filter, x => new SatisFaturaL
            {
                Id = x.Id,
                Kod = x.Kod,
                FaturaTuru = x.FaturaTuru,
                FaturaTarihi = x.FaturaTarihi,
                CariAdi = x.Cari.CariAdi,
                PlasiyerAdi = x.Plasiyer != null
                    ? x.Plasiyer.Adi + " " + x.Plasiyer.Soyadi : null,
                SubeId = x.SubeId,
                SubeAdi = x.Sube.SubeAdi,
                GenelToplam = x.GenelToplam,
                KdvTutari = x.KdvTutari,
                Iptal = x.Iptal,
                IptalTarihi = x.IptalTarihi,
                Aciklama = x.Aciklama
            }).OrderByDescending(x => x.FaturaTarihi).ToList();

            return OturumBilgisi.SubeId.HasValue
                ? list.Where(x => x.SubeId == OturumBilgisi.SubeId.Value).ToList()
                : list;
        }

        // ── Kaydetme (Otomatik Muhasebe Tetiklemeli) ─────────────────────────────

        /// <summary>
        /// Yeni satış faturasını kaydeder ve otomatik muhasebe fişi oluşturur.
        ///
        /// AKIŞ:
        ///   1. KrediLimitiKontrol → Müşteri limiti doluysa kaydetme
        ///   2. BaseInsert         → Fatura veritabanına yazılır
        ///   3. FaturaTurune göre  → MuhasebeOtomasyonBll tetiklenir
        ///      • SatisFaturasi     → SatisFaturasiAcildi() (120 Dr / 600+391 Cr)
        ///      • SatisIadeFaturasi → SatisIadeFaturasiAcildi() (610+191 Dr / 120 Cr)
        ///
        /// </summary>
        /// <param name="fatura">Kaydedilecek satış faturası</param>
        /// <param name="kullaniciId">İşlemi yapan kullanıcı Id — muhasebe fişinde kayıt altına alınır</param>
        public bool Insert(SatisFatura fatura, long kullaniciId)
        {
            // Şubeye kilitli kullanıcının sadece kendi şubesi adına fatura
            // oluşturabilmesini garanti eder — arayüz kilidine ek sunucu
            // tarafı kontrolü, bkz. OturumBilgisi.SubeUyumluMu.
            if (!OturumBilgisi.SubeUyumluMu(fatura.SubeId))
            {
                Messages.UyariMesaji("Sadece kendi şubeniz adına kayıt oluşturabilirsiniz.");
                return false;
            }

            // Adım 1: Faturayı veritabanına kaydet
            var faturaKaydedildi = BaseInsert(fatura, x => x.Kod == fatura.Kod);
            if (!faturaKaydedildi)
            {
                // Fatura kaydedilemedi — hata mesajı BaseInsert tarafından gösterildi
                return false;
            }

            // Adım 2: Fatura türüne göre otomatik muhasebe fişi oluştur
            using (var muhBll = new MuhasebeOtomasyonBll())
            {
                bool fisOlusturuldu;

                if (fatura.FaturaTuru == FaturaTuru.SatisFaturasi)
                {
                    // Satış faturası:
                    // BORÇ   120 Alıcılar        = GenelToplam (KDV dahil)
                    // ALACAK 600 Yurt İçi Satışlar = KDV hariç tutar
                    // ALACAK 391 Hesaplanan KDV   = KDV tutarı
                    fisOlusturuldu = muhBll.SatisFaturasiAcildi(fatura, kullaniciId);
                }
                else
                {
                    // İade faturası:
                    // BORÇ   610 Satıştan İadeler = KDV hariç tutar
                    // BORÇ   191 İndirilecek KDV  = KDV tutarı
                    // ALACAK 120 Alıcılar         = GenelToplam (KDV dahil)
                    fisOlusturuldu = muhBll.SatisIadeFaturasiAcildi(fatura, kullaniciId);
                }

                if (!fisOlusturuldu)
                {
                    // Muhasebe fişi oluşturulamadı — kullanıcıyı bilgilendir
                    Messages.UyariMesaji(
                        "Fatura kaydedildi ancak muhasebe fişi oluşturulamadı. " +
                        "Lütfen muhasebe fişlerini manuel kontrol ediniz.");
                }
            }

            // Adım 3: Açık hesap vade takibi — sadece satış faturasında (iade
            // borcu artırmaz, bu yüzden vade takibi gerektirmez). Carinin
            // VadeGunSayisi'ne göre bir OdemeBilgileri (Açık Hesap) kaydı
            // oluşturulur; bu kayıt vadesi geçince "Vadesi Geçen Ödemeler"
            // ekranında görünür ve üzerine Gecikme Açıklaması eklenebilir.
            if (fatura.FaturaTuru == FaturaTuru.SatisFaturasi)
                AcikHesapVadesiOlustur(fatura);

            return true;
        }

        /// <summary>
        /// Carinin VadeGunSayisi'ne göre (0 ise vade takibi istenmiyor demektir,
        /// hiçbir kayıt oluşturulmaz) faturaya bağlı bir OdemeBilgileri (Açık
        /// Hesap) satırı oluşturur. Sistemde OdemeTipi.AcikHesap için bir
        /// Ödeme Türü kartı yoksa sessizce atlanır (fatura kaydı bundan
        /// etkilenmez — bu yalnızca bir takip/hatırlatma katmanıdır).
        /// </summary>
        private void AcikHesapVadesiOlustur(SatisFatura fatura)
        {
            var cari = new CariBll().Single(x => x.Id == fatura.CariId) as CariS;
            if (cari == null || cari.VadeGunSayisi <= 0) return;

            var odemeTuru = new OdemeTuruBll().List(x => x.OdemeTipi == OdemeTipi.AcikHesap)
                .Cast<OdemeTuruL>().FirstOrDefault();
            if (odemeTuru == null) return;

            var vade = fatura.FaturaTarihi.AddDays(cari.VadeGunSayisi);

            var eklendi = new OdemeBilgileriBll().InsertSingle(new OdemeBilgileri
            {
                FaturaId = fatura.Id,
                OdemeTuruId = odemeTuru.Id,
                OdemeTipi = OdemeTipi.AcikHesap,
                GirisTarihi = fatura.FaturaTarihi,
                Vade = vade,
                HesabaGecisTarihi = vade,
                Tutar = fatura.GenelToplam,
                BelgeNo = fatura.Kod,
                Aciklama = "Açık hesap vadesi — otomatik oluşturuldu."
            });

            if (!eklendi)
                Messages.UyariMesaji(
                    "Fatura kaydedildi ancak açık hesap vade takip kaydı oluşturulamadı. " +
                    "Lütfen Vadesi Geçen Ödemeler ekranını manuel kontrol ediniz.");
        }

        // ── İptal ────────────────────────────────────────────────────────────────

        /// <summary>
        /// Faturayı iptal eder.
        ///
        /// AKIŞ:
        ///   1. Kullanıcıdan onay alır
        ///   2. Iptal = true, IptalTarihi = bugün yapılır
        ///   3. Ters muhasebe fişi oluşturulur:
        ///      • Satış Faturası iptali   → SatisIadeFaturasiAcildi() ile ters kayıt
        ///      • İade Faturası iptali    → SatisFaturasiAcildi() ile ters kayıt
        ///
        /// NOT: İptal edilen fatura veritabanından silinmez.
        ///      Yasal zorunluluk gereği kayıt tutulur.
        /// </summary>
        /// <param name="faturaId">İptal edilecek fatura Id'si</param>
        /// <param name="kullaniciId">İptal işlemini yapan kullanıcı Id'si</param>
        public bool IptalEt(long faturaId, long kullaniciId)
        {
            // Kullanıcıdan iptal onayı al
            if (Messages.IptalMesaj("Fatura") != DialogResult.Yes)
                return false;

            // Mevcut faturayı yükle
            var fatura = BaseSingle(x => x.Id == faturaId, x => x) as SatisFatura;
            if (fatura == null) return false;

            // Zaten iptal edilmiş faturayı tekrar iptal etme
            if (fatura.Iptal)
            {
                Messages.UyariMesaji("Bu fatura zaten iptal edilmiştir.");
                return false;
            }

            // Faturayı iptal olarak işaretle
            var eskiFatura = fatura.EntityConvert<SatisFatura>();
            fatura.Iptal = true;
            fatura.IptalTarihi = DateTime.Today; // İptal tarihi bugün olarak kaydedilir

            var iptalSonuc = BaseUpdate(eskiFatura, fatura, x => x.Kod == fatura.Kod);
            if (!iptalSonuc) return false;

            // Ters muhasebe fişi oluştur
            using (var muhBll = new MuhasebeOtomasyonBll())
            {
                // bkz. Insert() — aynı desende, fiş oluşturma başarısızlığı
                // burada da kullanıcıya bildirilir (önceden sessizce yutuluyordu).
                bool fisOlusturuldu;

                if (fatura.FaturaTuru == FaturaTuru.SatisFaturasi)
                {
                    // Satış faturası iptal edildi → İade faturası mantığıyla ters kayıt
                    fisOlusturuldu = muhBll.SatisIadeFaturasiAcildi(fatura, kullaniciId);
                }
                else
                {
                    // İade faturası iptal edildi → Satış faturası mantığıyla ters kayıt
                    fisOlusturuldu = muhBll.SatisFaturasiAcildi(fatura, kullaniciId);
                }

                if (!fisOlusturuldu)
                    Messages.UyariMesaji(
                        "Fatura iptal edildi ancak ters muhasebe fişi oluşturulamadı. " +
                        "Lütfen muhasebe fişlerini manuel kontrol ediniz.");
            }

            return true;
        }

        // ── Yardımcı Sorgular ────────────────────────────────────────────────────

        /// <summary>
        /// Belirli bir cariye ait faturaları listeler.
        /// Cari ekstre ekranı ve bakiye hesaplamasında kullanılır.
        /// </summary>
        /// <param name="cariId">Faturaları listelenecek cari Id'si</param>
        /// <param name="iptalDahil">true = iptal edilen faturalar da dahil edilir</param>
        public IEnumerable<BaseEntity> CariFaturalari(long cariId, bool iptalDahil = false)
        {
            return iptalDahil
                ? List(x => x.CariId == cariId)
                : List(x => x.CariId == cariId && !x.Iptal);
        }
    }
}