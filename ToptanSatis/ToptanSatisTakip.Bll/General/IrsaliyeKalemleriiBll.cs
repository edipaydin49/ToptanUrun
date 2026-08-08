// =============================================================================
// DOSYA   : IrsaliyeKalemleriiBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : İrsaliye kalemi iş mantığı.
//           İrsaliye formunun alt tablosundaki ürün sevk satırlarını yönetir.
// BAĞIMLI : Irsaliye, Stok, Birim entity'lerine bağlıdır.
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
    /// İrsaliye kalemi iş mantığı sınıfı.
    /// </summary>
    public class IrsaliyeKalemleriiBll : BaseHareketBll<IrsaliyeKalemleri, ToptanSatisContext>,
        IBaseHareketSelectBll<IrsaliyeKalemleri>
    {
        /// <summary>
        /// IrsaliyeTuru'ne göre stok yönü çarpanı: satış sevkiyatı = düşüm (-1),
        /// satın alma/iade (müşteriden geri dönen mal) = artış (+1), şubeler
        /// arası transfer = toplam şirket stoku değişmez (0, StokMiktari
        /// şube ayrımı olmayan tek/toplam bir alan olduğundan).
        /// </summary>
        private static decimal IrsaliyeTuruCarpani(IrsaliyeTuru tur)
        {
            switch (tur)
            {
                case IrsaliyeTuru.SatisIrsaliyesi: return -1;
                case IrsaliyeTuru.SatinAlmaIrsaliyesi: return 1;
                case IrsaliyeTuru.IadeIrsaliyesi: return 1;
                default: return 0; // TransferIrsaliyesi
            }
        }

        /// <summary>StokHareketleri denetim satırında görünecek hareket türü.</summary>
        private static StokHareketTuru? HareketTuruBelirle(IrsaliyeTuru tur)
        {
            switch (tur)
            {
                case IrsaliyeTuru.SatisIrsaliyesi: return StokHareketTuru.SatisCikisi;
                case IrsaliyeTuru.SatinAlmaIrsaliyesi: return StokHareketTuru.SatinAlmaGirisi;
                case IrsaliyeTuru.IadeIrsaliyesi: return StokHareketTuru.IadeGirisiMusteri;
                default: return null;
            }
        }

        /// <summary>
        /// İrsaliye kalemlerini ekler VE her satır için Stok.StokMiktari'nı
        /// Miktar x Birim.Carpan x IrsaliyeTuruCarpani kadar günceller.
        /// </summary>
        public override bool Insert(IList<BaseHareketEntity> entities)
        {
            if (!base.Insert(entities)) return false;
            if (!StokMiktariniGuncelle(entities, 1))
                Messages.UyariMesaji(
                    "Stok miktarı güncellendi ancak stok hareketi izleme kaydı oluşturulamadı. " +
                    "Lütfen stok hareketlerini manuel kontrol ediniz.");
            return true;
        }

        /// <summary>
        /// İrsaliye kalemi kaydını siler VE StokMiktari'ndaki etkisini TERS
        /// yönde geri alır.
        /// </summary>
        public override bool Delete(IList<BaseHareketEntity> entities)
        {
            if (!base.Delete(entities)) return false;
            if (!StokMiktariniGuncelle(entities, -1))
                Messages.UyariMesaji(
                    "Stok miktarı güncellendi ancak stok hareketi izleme kaydı oluşturulamadı. " +
                    "Lütfen stok hareketlerini manuel kontrol ediniz.");
            return true;
        }

        /// <summary>
        /// Stok.StokMiktari'nı ve StokHareketleri izleme kaydını günceller.
        /// Dönüş değeri: izleme kaydı satırlarının TÜMÜ başarıyla eklendiyse
        /// true — Stok.StokMiktari her durumda güncellenir (izleme kaydı
        /// hatası stok miktarını etkilemez), false dönerse çağıran taraf
        /// kullanıcıyı uyarır (bkz. Insert/Delete).
        /// </summary>
        private bool StokMiktariniGuncelle(IList<BaseHareketEntity> entities, decimal yon)
        {
            var kalemler = entities.OfType<IrsaliyeKalemleri>().ToList();
            if (kalemler.Count == 0) return true;

            var irsaliyeId = kalemler[0].IrsaliyeId;
            var irsaliye = ListEntity<Irsaliye, Irsaliye>(x => x.Id == irsaliyeId, x => x).FirstOrDefault();
            if (irsaliye == null) return true;

            var irsaliyeCarpani = IrsaliyeTuruCarpani(irsaliye.IrsaliyeTuru);
            if (irsaliyeCarpani == 0) return true;

            var hareketTuru = HareketTuruBelirle(irsaliye.IrsaliyeTuru);

            var stokBll = new StokBll();
            var hareketBll = new StokHareketleriBll();
            var basarili = true;
            foreach (var kalem in kalemler)
            {
                var birimCarpani = StokBll.BirimCarpaniGetir(kalem.BirimId);
                var miktar = yon * irsaliyeCarpani * kalem.Miktar * birimCarpani;
                stokBll.StokMiktariGuncelle(kalem.StokId, miktar);

                if (hareketTuru == null) continue;
                if (!hareketBll.IzlemeKaydiEkle(new StokHareketleri
                {
                    StokId = kalem.StokId,
                    SubeId = irsaliye.SubeId,
                    HareketTuru = hareketTuru.Value,
                    HareketTarihi = irsaliye.IrsaliyeTarihi,
                    Miktar = miktar,
                    BirimId = kalem.BirimId,
                    BirimMaliyet = kalem.BirimFiyat,
                    KaynakBelgeId = irsaliye.Id,
                    KaynakBelgeNo = irsaliye.Kod,
                    Aciklama = irsaliye.IrsaliyeTuru.ToName() + " — " + irsaliye.Kod,
                    KullaniciId = OturumBilgisi.KullaniciId
                })) basarili = false;
            }
            return basarili;
        }

        /// <summary>
        /// İrsaliye kalemlerini listeler.
        /// Stok ve birim adları join ile doldurulur.
        /// </summary>
        public IEnumerable<BaseHareketEntity> List(Expression<Func<IrsaliyeKalemleri, bool>> filter)
        {
            return List(filter, x => new IrsaliyeKalemleriS
            {
                Id = x.Id,
                IrsaliyeId = x.IrsaliyeId,
                StokId = x.StokId,
                StokAdi = x.Stok.StokAdi,
                StokKodu = x.Stok.Kod,
                BirimId = x.BirimId,
                BirimAdi = x.Birim.BirimAdi,
                Miktar = x.Miktar,
                BirimFiyat = x.BirimFiyat
            }).OrderBy(x => x.StokAdi).ToList();
        }
    }
}