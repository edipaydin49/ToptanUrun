// =============================================================================
// DOSYA   : SatinAlmaFaturaBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Satın alma faturası iş mantığı.
//           Tedarikçilerden gelen faturaları yönetir.
//
//           OTOMATIK MUHASEBE AKIŞI:
//           Insert() çağrıldığında MuhasebeOtomasyonBll.SatinAlmaFaturasiGeldi()
//           otomatik tetiklenir:
//             BORÇ  : 153 Ticari Mallar = Mal tutarı (KDV hariç)
//             BORÇ  : 191 İndir. KDV   = KDV tutarı
//             ALACAK: 320 Satıcılar    = Toplam tutar
//
//           İptal edilen fatura silinemez — Iptal=true işaretlenir. IptalEt()
//           çağrıldığında MuhasebeOtomasyonBll.SatinAlmaFaturasiIptalEdildi()
//           ile ters muhasebe fişi de otomatik oluşturulur (Satış Faturası'nın
//           SatisIadeFaturasiAcildi ile ters kayıt üretmesiyle aynı desen).
// BAĞIMLI : Cari (Tedarikçi), SatinAlmaSiparis, Sube entity'lerine bağlıdır.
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
    /// Satın alma faturası iş mantığı sınıfı.
    /// Stok girişi bu fatura üzerinden yapılır.
    /// KDV indirilecek KDV hesabına işlenir.
    /// </summary>
    public class SatinAlmaFaturaBll : BaseGenelBll<SatinAlmaFatura>, IBaseCommonBll
    {
        public SatinAlmaFaturaBll() : base(KartTuru.SatinAlmaFaturasi) { }
        public SatinAlmaFaturaBll(Control ctrl) : base(ctrl, KartTuru.SatinAlmaFaturasi) { }

        /// <summary>
        /// Tek satın alma faturasını düzenleme formuna uygun DTO ile döndürür.
        /// </summary>
        public override BaseEntity Single(Expression<Func<SatinAlmaFatura, bool>> filter)
        {
            return BaseSingle(filter, x => new SatinAlmaFaturaS
            {
                Id = x.Id,
                Kod = x.Kod,
                FaturaTarihi = x.FaturaTarihi,
                CariId = x.CariId,
                CariAdi = x.Cari.CariAdi,
                SatinAlmaSiparisId = x.SatinAlmaSiparisId,
                SubeId = x.SubeId,
                SubeAdi = x.Sube.SubeAdi,
                KdvHaricTutar = x.GenelToplam - x.KdvTutari,
                KdvTutari = x.KdvTutari,
                GenelToplam = x.GenelToplam,
                KdvSekli = x.KdvSekli,
                Iptal = x.Iptal,
                Aciklama = x.Aciklama
            });
        }

        /// <summary>
        /// Satın alma fatura listesini grid görünümüne uygun DTO ile döndürür.
        /// </summary>
        public override IEnumerable<BaseEntity> List(Expression<Func<SatinAlmaFatura, bool>> filter)
        {
            var list = BaseList(filter, x => new SatinAlmaFaturaL
            {
                Id = x.Id,
                Kod = x.Kod,
                FaturaTarihi = x.FaturaTarihi,
                CariAdi = x.Cari.CariAdi,
                SubeId = x.SubeId,
                SubeAdi = x.Sube.SubeAdi,
                GenelToplam = x.GenelToplam,
                KdvTutari = x.KdvTutari,
                KdvSekli = x.KdvSekli,
                Iptal = x.Iptal,
                Aciklama = x.Aciklama
            }).OrderByDescending(x => x.FaturaTarihi).ToList();

            return OturumBilgisi.SubeId.HasValue
                ? list.Where(x => x.SubeId == OturumBilgisi.SubeId.Value).ToList()
                : list;
        }

        // ── Kaydetme (Otomatik Muhasebe Tetiklemeli) ─────────────────────────────

        /// <summary>
        /// Yeni satın alma faturasını kaydeder ve otomatik muhasebe fişi oluşturur.
        /// </summary>
        /// <param name="fatura">Kaydedilecek satın alma faturası</param>
        /// <param name="kullaniciId">İşlemi yapan kullanıcı Id — muhasebe fişinde kayıt altına alınır</param>
        public bool Insert(SatinAlmaFatura fatura, long kullaniciId)
        {
            // Şubeye kilitli kullanıcının sadece kendi şubesi adına fatura
            // oluşturabilmesini garanti eder — arayüz kilidine ek sunucu
            // tarafı kontrolü, bkz. OturumBilgisi.SubeUyumluMu.
            if (!OturumBilgisi.SubeUyumluMu(fatura.SubeId))
            {
                Messages.UyariMesaji("Sadece kendi şubeniz adına kayıt oluşturabilirsiniz.");
                return false;
            }

            var faturaKaydedildi = BaseInsert(fatura, x => x.Kod == fatura.Kod);
            if (!faturaKaydedildi) return false;

            using (var muhBll = new MuhasebeOtomasyonBll())
            {
                if (!muhBll.SatinAlmaFaturasiGeldi(fatura, kullaniciId))
                    Messages.UyariMesaji(
                        "Fatura kaydedildi ancak muhasebe fişi oluşturulamadı. " +
                        "Lütfen muhasebe fişlerini manuel kontrol ediniz.");
            }

            return true;
        }

        // ── İptal ────────────────────────────────────────────────────────────────

        /// <summary>
        /// Faturayı iptal eder (Iptal = true) VE ters muhasebe fişi oluşturur
        /// (bkz. MuhasebeOtomasyonBll.SatinAlmaFaturasiIptalEdildi — Satış
        /// Faturası'nın IptalEt'iyle aynı desen). Önceden bu fiş hiç
        /// oluşturulmuyordu; kullanıcı manuel düzeltme girmek zorundaydı.
        /// </summary>
        /// <param name="faturaId">İptal edilecek fatura Id'si</param>
        /// <param name="kullaniciId">İptal işlemini yapan kullanıcı Id'si</param>
        public bool IptalEt(long faturaId, long kullaniciId)
        {
            if (Messages.IptalMesaj("Fatura") != DialogResult.Yes)
                return false;

            var fatura = BaseSingle(x => x.Id == faturaId, x => x) as SatinAlmaFatura;
            if (fatura == null) return false;

            if (fatura.Iptal)
            {
                Messages.UyariMesaji("Bu fatura zaten iptal edilmiştir.");
                return false;
            }

            var eskiFatura = fatura.EntityConvert<SatinAlmaFatura>();
            fatura.Iptal = true;

            var iptalSonuc = BaseUpdate(eskiFatura, fatura, x => x.Kod == fatura.Kod);
            if (!iptalSonuc) return false;

            using (var muhBll = new MuhasebeOtomasyonBll())
            {
                if (!muhBll.SatinAlmaFaturasiIptalEdildi(fatura, kullaniciId))
                    Messages.UyariMesaji(
                        "Fatura iptal edildi ancak ters muhasebe fişi oluşturulamadı. " +
                        "Lütfen muhasebe fişlerini manuel kontrol ediniz.");
            }

            return true;
        }

        // ── Tahakkuk ─────────────────────────────────────────────────────────────

        /// <summary>
        /// Faturayı tahakkuk ettirir — normalde Insert() sırasında otomatik
        /// oluşturulan muhasebe fişi bir nedenle (otomasyon hatası, toplu/SQL
        /// import ile eklenmiş fatura vb.) hiç oluşmamışsa, SatinAlmaFaturaListForm
        /// "Tahakkuk Yap" butonuyla bunu sonradan tetikler. Zaten fişi olan bir
        /// fatura için tekrar çağrılırsa mükerrer fiş oluşturmadan false döner.
        /// </summary>
        /// <param name="faturaId">Tahakkuk ettirilecek fatura Id'si</param>
        /// <param name="kullaniciId">İşlemi yapan kullanıcı Id — muhasebe fişinde kayıt altına alınır</param>
        public bool Tahakkuk(long faturaId, long kullaniciId)
        {
            using (var fisBll = new MuhasebeFisiBll())
            {
                if (fisBll.FisVarMi("SA", faturaId))
                {
                    Messages.UyariMesaji("Bu fatura zaten tahakkuk ettirilmiş — muhasebe fişi mevcut.");
                    return false;
                }
            }

            var fatura = BaseSingle(x => x.Id == faturaId, x => x) as SatinAlmaFatura;
            if (fatura == null) return false;

            using (var muhBll = new MuhasebeOtomasyonBll())
            {
                if (!muhBll.SatinAlmaFaturasiGeldi(fatura, kullaniciId))
                {
                    Messages.UyariMesaji("Tahakkuk fişi oluşturulamadı.");
                    return false;
                }
            }

            Messages.BilgiMesaji("Fatura tahakkuk ettirildi — muhasebe fişi oluşturuldu.");
            return true;
        }

        // ── Yardımcı Sorgular ────────────────────────────────────────────────────

        /// <summary>
        /// Belirli bir tedarikçiye ait faturaları listeler.
        /// </summary>
        /// <param name="cariId">Faturaları listelenecek tedarikçi cari Id'si</param>
        /// <param name="iptalDahil">true = iptal edilen faturalar da dahil edilir</param>
        public IEnumerable<BaseEntity> CariFaturalari(long cariId, bool iptalDahil = false)
        {
            return iptalDahil
                ? List(x => x.CariId == cariId)
                : List(x => x.CariId == cariId && !x.Iptal);
        }
    }
}
