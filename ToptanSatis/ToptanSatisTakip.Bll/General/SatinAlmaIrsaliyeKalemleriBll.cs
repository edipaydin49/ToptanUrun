// =============================================================================
// DOSYA   : SatinAlmaIrsaliyeKalemleriBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Satın alma irsaliyesi kalemi (satır) iş mantığı.
//           SatinAlmaIrsaliyeEditForm'un alt tablosundaki mal giriş
//           satırlarını yönetir.
// BAĞIMLI : SatinAlmaIrsaliye, Stok, Birim entity'lerine bağlıdır.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using ToptanSatisTakip.Bll.Base;
using ToptanSatisTakip.Bll.Interfaces;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Data.Contexts;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Bll.General
{
    /// <summary>
    /// Satın alma irsaliyesi kalemi iş mantığı sınıfı.
    /// Grid üzerinde Insert/Update/Delete işlemleri IBaseHareketEntity ile yönetilir.
    /// </summary>
    public class SatinAlmaIrsaliyeKalemleriBll : BaseHareketBll<SatinAlmaIrsaliyeKalemleri, ToptanSatisContext>,
        IBaseHareketSelectBll<SatinAlmaIrsaliyeKalemleri>
    {
        /// <summary>
        /// Satın alma irsaliyesi kalemlerini ekler VE her satır için
        /// Stok.StokMiktari'nı Miktar x Birim.Carpan kadar ARTIRIR (mal girişi).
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
        /// Satın alma irsaliyesi kalemi kaydını siler VE StokMiktari'ndaki
        /// etkisini TERS yönde geri alır.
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
            var kalemler = entities.OfType<SatinAlmaIrsaliyeKalemleri>().ToList();
            if (kalemler.Count == 0) return true;

            var irsaliyeId = kalemler[0].SatinAlmaIrsaliyeId;
            var irsaliye = ListEntity<SatinAlmaIrsaliye, SatinAlmaIrsaliye>(x => x.Id == irsaliyeId, x => x)
                .FirstOrDefault();

            var stokBll = new StokBll();
            var hareketBll = new StokHareketleriBll();
            var basarili = true;
            foreach (var kalem in kalemler)
            {
                var birimCarpani = StokBll.BirimCarpaniGetir(kalem.BirimId);
                var miktar = yon * kalem.Miktar * birimCarpani;
                stokBll.StokMiktariGuncelle(kalem.StokId, miktar);

                if (irsaliye == null) continue;
                if (!hareketBll.IzlemeKaydiEkle(new StokHareketleri
                {
                    StokId = kalem.StokId,
                    SubeId = irsaliye.SubeId,
                    HareketTuru = StokHareketTuru.SatinAlmaGirisi,
                    HareketTarihi = irsaliye.IrsaliyeTarihi,
                    Miktar = miktar,
                    BirimId = kalem.BirimId,
                    BirimMaliyet = kalem.BirimFiyat,
                    KaynakBelgeId = irsaliye.Id,
                    KaynakBelgeNo = irsaliye.Kod,
                    Aciklama = "Satın Alma İrsaliyesi — " + irsaliye.Kod,
                    KullaniciId = OturumBilgisi.KullaniciId
                })) basarili = false;
            }
            return basarili;
        }

        /// <summary>
        /// Satın alma irsaliyesi kalemlerini listeler.
        /// Stok adı, kodu ve birimi join ile doldurulur.
        /// </summary>
        public IEnumerable<BaseHareketEntity> List(Expression<Func<SatinAlmaIrsaliyeKalemleri, bool>> filter)
        {
            return List(filter, x => new SatinAlmaIrsaliyeKalemleriS
            {
                Id = x.Id,
                SatinAlmaIrsaliyeId = x.SatinAlmaIrsaliyeId,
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
