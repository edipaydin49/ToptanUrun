// =============================================================================
// DOSYA   : MuhasebeFisiBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Muhasebe fişi iş mantığı.
//           Muhasebe fişlerini listeler ve yönetir.
//           Fişler genellikle MuhasebeOtomasyonBll tarafından otomatik oluşturulur.
//           Manuel fiş girişi de desteklenir.
//           Her fişin borç/alacak toplamları eşit olmalıdır.
// BAĞIMLI : Sube, Kullanici, HesapPlani entity'lerine bağlıdır.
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
    /// Muhasebe fişi iş mantığı sınıfı.
    /// FisTuru: SF=Satış Faturası, TH=Tahsilat, OD=Ödeme, SA=Satın Alma
    /// Fiş kaydedilmeden önce borç=alacak kontrolü yapılır.
    /// </summary>
    public class MuhasebeFisiBll : BaseGenelBll<MuhasebeFisi>, IBaseCommonBll
    {
        public MuhasebeFisiBll() : base(KartTuru.MuhasebeFisi) { }
        public MuhasebeFisiBll(Control ctrl) : base(ctrl, KartTuru.MuhasebeFisi) { }

        /// <summary>
        /// Fiş türü kısa kodunu ("SF" vb.) Türkçe açıklamaya çevirir.
        /// MuhasebeFisiListForm (grid kolonu) ve MuhasebeFisiEditForm
        /// (başlık alanı) tarafından ortak kullanılır.
        /// </summary>
        public static string FisTuruAdi(string fisTuru)
        {
            switch (fisTuru)
            {
                case "SF": return "Satış Faturası";
                case "IA": return "Satış İade Faturası";
                case "TH": return "Tahsilat Makbuzu";
                case "OD": return "Ödeme Makbuzu";
                case "VR": return "Virman";
                case "SA": return "Satın Alma Faturası";
                default: return fisTuru;
            }
        }

        /// <summary>
        /// Tek muhasebe fişini düzenleme formuna uygun MuhasebeFisiS DTO ile döndürür.
        /// Şube ve kullanıcı adı join ile doldurulur.
        /// </summary>
        public override BaseEntity Single(Expression<Func<MuhasebeFisi, bool>> filter)
        {
            return BaseSingle(filter, x => new MuhasebeFisiS
            {
                Id = x.Id,
                Kod = x.Kod,
                FisTuru = x.FisTuru,
                FisTarihi = x.FisTarihi,
                KaynakBelgeId = x.KaynakBelgeId,
                KaynakBelgeNo = x.KaynakBelgeNo,
                Aciklama = x.Aciklama,
                SubeId = x.SubeId,
                SubeAdi = x.Sube.SubeAdi,
                KullaniciId = x.KullaniciId,
                KullaniciAdi = x.Kullanici.Adi + " " + x.Kullanici.Soyadi
            });
        }

        /// <summary>
        /// Muhasebe fişi listesini grid görünümüne uygun MuhasebeFisiL DTO ile döndürür.
        /// Borç ve alacak toplamları hesaplanarak doldurulur.
        /// Tarihe göre azalan sırada gelir.
        /// </summary>
        public override IEnumerable<BaseEntity> List(Expression<Func<MuhasebeFisi, bool>> filter)
        {
            return BaseList(filter, x => new MuhasebeFisiL
            {
                Id = x.Id,
                Kod = x.Kod,
                FisTuru = x.FisTuru,
                FisTarihi = x.FisTarihi,
                KaynakBelgeNo = x.KaynakBelgeNo,
                Aciklama = x.Aciklama,
                SubeAdi = x.Sube.SubeAdi,
                KullaniciAdi = x.Kullanici.Adi + " " + x.Kullanici.Soyadi,
                // Toplam borç: tüm kalemlerin borç tutarları toplamı.
                // EF6: IQueryable<decimal>.Sum() sıfır satır eşleşince SQL SUM()
                // NULL döner, non-nullable decimal'e materialize edilemez —
                // (decimal?) cast + ?? 0 ile aynı StokHareketleriBll deseni.
                ToplamBorc = x.Kalemler.Sum(k => (decimal?)k.BorcTutari) ?? 0,
                // Toplam alacak: tüm kalemlerin alacak tutarları toplamı
                ToplamAlacak = x.Kalemler.Sum(k => (decimal?)k.AlacakTutari) ?? 0
            }).OrderByDescending(x => x.FisTarihi).ToList();
        }

        /// <summary>
        /// Belirtilen kaynak belge için (FisTuru + KaynakBelgeId) daha önce bir
        /// muhasebe fişi oluşturulup oluşturulmadığını kontrol eder.
        /// SatinAlmaFaturaBll.Tahakkuk() aynı fatura için mükerrer fiş
        /// üretilmesini önlemek için kullanır.
        /// </summary>
        public bool FisVarMi(string fisTuru, long kaynakBelgeId)
        {
            return BaseList(x => x.FisTuru == fisTuru && x.KaynakBelgeId == kaynakBelgeId, x => x.Id).Any();
        }

        /// <summary>
        /// Kaydedilmeden önce borç/alacak dengesi kontrolü yapar.
        /// Muhasebe kuralı: Her fişte toplam borç = toplam alacak olmalıdır.
        /// </summary>
        /// <param name="kalemler">Kontrol edilecek fiş kalemleri</param>
        /// <returns>true = denge sağlandı, false = denge sağlanamadı</returns>
        public bool DengeKontrol(IEnumerable<MuhasebeFisKalemleriL> kalemler)
        {
            var toplamBorc = kalemler.Sum(x => x.BorcTutari);
            var toplamAlacak = kalemler.Sum(x => x.AlacakTutari);

            if (toplamBorc != toplamAlacak)
            {
                Messages.HataMesaji(string.Format(
                    "Fiş kaydedilemez: Borç ({0:N2}) ≠ Alacak ({1:N2}). " +
                    "Fark: {2:N2}",
                    toplamBorc, toplamAlacak, toplamBorc - toplamAlacak));
                return false;
            }
            return true;
        }
    }
}