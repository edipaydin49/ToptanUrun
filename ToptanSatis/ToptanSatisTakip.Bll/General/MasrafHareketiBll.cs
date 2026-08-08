// =============================================================================
// DOSYA   : MasrafHareketiBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Masraf Merkezi harcama girişi iş mantığı.
//           Maaş, Elektrik, Su, Kira, Tadilat/Tamirat, Diğer gider türlerini
//           bir Masraf Merkezi kartına bağlayarak kaydeder. MakbuzBll.Insert
//           ile aynı desen: Kaydedilince otomatik muhasebe fişi (bkz.
//           MuhasebeOtomasyonBll.MasrafGirisi) VE ilgili Kasa/Banka Hareketleri
//           defterine bir çıkış satırı (MakbuzId=null, GeriOdemeBilgileriBll.
//           GeriOdemeYap ile aynı teknik) oluşturulur.
// BAĞIMLI : MasrafMerkezi, Plasiyer, Kasa, BankaHesap, Sube entity'lerine bağlıdır.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Windows.Forms;
using ToptanSatisTakip.Bll.Base;
using ToptanSatisTakip.Bll.Interfaces;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Bll.General
{
    /// <summary>
    /// Masraf Merkezi harcama girişi iş mantığı sınıfı.
    /// Kaydedilen harcama DEĞİŞTİRİLEMEZ — muhasebe fişi ve kasa/banka
    /// hareketi zaten oluşturulduğundan (MakbuzBll ile aynı gerekçe).
    /// </summary>
    public class MasrafHareketiBll : BaseGenelBll<MasrafHareketi>, IBaseCommonBll
    {
        public MasrafHareketiBll() : base(KartTuru.MasrafHareketi) { }
        public MasrafHareketiBll(Control ctrl) : base(ctrl, KartTuru.MasrafHareketi) { }

        /// <summary>
        /// Tek harcama kaydını düzenleme formuna uygun MasrafHareketiS DTO ile
        /// döndürür. HesapAdi, HesapTuru'na göre Kasa/BankaHesap'tan doldurulur.
        /// </summary>
        public override BaseEntity Single(Expression<Func<MasrafHareketi, bool>> filter)
        {
            return BaseSingle(filter, x => new MasrafHareketiS
            {
                Id = x.Id,
                Kod = x.Kod,
                Tarih = x.Tarih,
                MasrafMerkeziId = x.MasrafMerkeziId,
                MasrafMerkeziAdi = x.MasrafMerkezi.MasrafMerkeziAdi,
                MasrafTuru = x.MasrafTuru,
                PlasiyerId = x.PlasiyerId,
                PlasiyerAdi = x.Plasiyer != null ? x.Plasiyer.Adi + " " + x.Plasiyer.Soyadi : null,
                HesapTuru = x.HesapTuru,
                KasaId = x.KasaId,
                BankaHesapId = x.BankaHesapId,
                HesapAdi = x.HesapTuru == MakbuzHesapTuru.Kasa
                    ? x.Kasa.KasaAdi
                    : x.BankaHesap.HesapAdi,
                Tutar = x.Tutar,
                SubeId = x.SubeId,
                SubeAdi = x.Sube.SubeAdi,
                Aciklama = x.Aciklama
            });
        }

        /// <summary>
        /// Harcama listesini grid görünümüne uygun MasrafHareketiL DTO ile
        /// döndürür. Tarihe göre azalan sırada gelir.
        /// </summary>
        public override IEnumerable<BaseEntity> List(Expression<Func<MasrafHareketi, bool>> filter)
        {
            var list = BaseList(filter, x => new MasrafHareketiL
            {
                Id = x.Id,
                Kod = x.Kod,
                Tarih = x.Tarih,
                MasrafMerkeziAdi = x.MasrafMerkezi.MasrafMerkeziAdi,
                MasrafTuru = x.MasrafTuru,
                PlasiyerAdi = x.Plasiyer != null ? x.Plasiyer.Adi + " " + x.Plasiyer.Soyadi : null,
                HesapTuru = x.HesapTuru,
                HesapAdi = x.HesapTuru == MakbuzHesapTuru.Kasa
                    ? x.Kasa.KasaAdi
                    : x.BankaHesap.HesapAdi,
                Tutar = x.Tutar,
                SubeId = x.SubeId,
                SubeAdi = x.Sube.SubeAdi,
                Aciklama = x.Aciklama
            }).OrderByDescending(x => x.Tarih).ToList();

            return OturumBilgisi.SubeId.HasValue
                ? list.Where(x => x.SubeId == OturumBilgisi.SubeId.Value).ToList()
                : list;
        }

        // ── Kaydetme (Otomatik Muhasebe + Kasa/Banka Hareketi Tetiklemeli) ───────

        /// <summary>
        /// Yeni harcama girişini kaydeder, muhasebe fişi oluşturur VE ilgili
        /// Kasa/Banka Hareketleri defterine bir çıkış satırı ekler.
        /// </summary>
        /// <param name="harcama">Kaydedilecek masraf harcaması</param>
        /// <param name="kullaniciId">İşlemi yapan kullanıcı Id — muhasebe fişinde/hareket kaydında kayıt altına alınır</param>
        public bool Insert(MasrafHareketi harcama, long kullaniciId)
        {
            // Şubeye kilitli kullanıcının sadece kendi şubesi adına harcama
            // girebilmesini garanti eder — arayüz kilidine ek sunucu tarafı
            // kontrolü, bkz. OturumBilgisi.SubeUyumluMu.
            if (!OturumBilgisi.SubeUyumluMu(harcama.SubeId))
            {
                Messages.UyariMesaji("Sadece kendi şubeniz adına kayıt oluşturabilirsiniz.");
                return false;
            }

            var kaydedildi = BaseInsert(harcama, x => x.Kod == harcama.Kod);
            if (!kaydedildi) return false;

            using (var muhBll = new MuhasebeOtomasyonBll())
            {
                if (!muhBll.MasrafGirisi(harcama, kullaniciId))
                    Messages.UyariMesaji(
                        "Harcama kaydedildi ancak muhasebe fişi oluşturulamadı. " +
                        "Lütfen muhasebe fişlerini manuel kontrol ediniz.");
            }

            if (!KasaBankaHareketiOlustur(harcama, kullaniciId))
                Messages.UyariMesaji(
                    "Harcama kaydedildi ancak kasa/banka hareketi oluşturulamadı. " +
                    "Lütfen kasa/banka hareketlerini manuel kontrol ediniz.");

            return true;
        }

        /// <summary>
        /// HesapTuru=Kasa ise KasaHareketleri, HesapTuru=Banka ise
        /// BankaHareketleri defterine MakbuzTuru.OdemeMakbuzu türünde (çıkış)
        /// bir satır ekler — MakbuzId=null (bu harcamanın arkasında gerçek bir
        /// Makbuz kaydı yoktur, bkz. GeriOdemeBilgileriBll.GeriOdemeYap ile
        /// aynı teknik).
        /// </summary>
        private static bool KasaBankaHareketiOlustur(MasrafHareketi harcama, long kullaniciId)
        {
            var aciklama = "Masraf Girişi: " + harcama.Kod;

            if (harcama.HesapTuru == MakbuzHesapTuru.Kasa && harcama.KasaId != null)
            {
                using (var kasaBll = new KasaHareketleriBll())
                {
                    return kasaBll.InsertSingle(new KasaHareketleri
                    {
                        KasaId = harcama.KasaId.Value,
                        MakbuzId = null,
                        IslemTutari = harcama.Tutar,
                        IslemTuru = MakbuzTuru.OdemeMakbuzu,
                        IslemTarihi = harcama.Tarih,
                        KullaniciId = kullaniciId,
                        Aciklama = aciklama
                    });
                }
            }

            if (harcama.HesapTuru == MakbuzHesapTuru.Banka && harcama.BankaHesapId != null)
            {
                using (var bankaBll = new BankaHareketleriBll())
                {
                    return bankaBll.InsertSingle(new BankaHareketleri
                    {
                        BankaHesapId = harcama.BankaHesapId.Value,
                        MakbuzId = null,
                        IslemTutari = harcama.Tutar,
                        IslemTuru = MakbuzTuru.OdemeMakbuzu,
                        IslemTarihi = harcama.Tarih,
                        KullaniciId = kullaniciId,
                        Aciklama = aciklama
                    });
                }
            }

            return true;
        }
    }
}
