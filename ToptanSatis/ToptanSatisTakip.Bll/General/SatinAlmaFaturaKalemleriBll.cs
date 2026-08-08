// =============================================================================
// DOSYA   : SatinAlmaFaturaKalemleriBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Satın alma faturası kalemi (satır) iş mantığı.
//           Fatura formunun alt tablosundaki ürün satırlarını yönetir.
// BAĞIMLI : SatinAlmaFatura, Stok, Birim entity'lerine bağlıdır.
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
    /// Satın alma faturası kalemi iş mantığı sınıfı.
    /// </summary>
    public class SatinAlmaFaturaKalemleriBll : BaseHareketBll<SatinAlmaFaturaKalemleri, ToptanSatisContext>,
        IBaseHareketSelectBll<SatinAlmaFaturaKalemleri>
    {
        /// <summary>
        /// Satın alma fatura kalemlerini ekler VE her satır için
        /// Stok.StokMiktari'nı Miktar x Birim.Carpan kadar ARTIRIR (mal girişi
        /// — SatinAlmaFatura, SatisFatura'nın aksine sadece alım temsil eder,
        /// tür bazlı dallanmaya gerek yoktur).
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
        /// Satın alma fatura kalemi kaydını siler VE StokMiktari'ndaki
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
            var kalemler = entities.OfType<SatinAlmaFaturaKalemleri>().ToList();
            if (kalemler.Count == 0) return true;

            var faturaId = kalemler[0].SatinAlmaFaturaId;
            var fatura = ListEntity<SatinAlmaFatura, SatinAlmaFatura>(x => x.Id == faturaId, x => x)
                .FirstOrDefault();

            var stokBll = new StokBll();
            var hareketBll = new StokHareketleriBll();
            var basarili = true;
            foreach (var kalem in kalemler)
            {
                var birimCarpani = StokBll.BirimCarpaniGetir(kalem.BirimId);
                var miktar = yon * kalem.Miktar * birimCarpani;
                stokBll.StokMiktariGuncelle(kalem.StokId, miktar);

                if (fatura == null) continue;
                if (!hareketBll.IzlemeKaydiEkle(new StokHareketleri
                {
                    StokId = kalem.StokId,
                    SubeId = fatura.SubeId,
                    HareketTuru = StokHareketTuru.SatinAlmaGirisi,
                    HareketTarihi = fatura.FaturaTarihi,
                    Miktar = miktar,
                    BirimId = kalem.BirimId,
                    BirimMaliyet = kalem.BirimFiyat,
                    KaynakBelgeId = fatura.Id,
                    KaynakBelgeNo = fatura.Kod,
                    Aciklama = "Satın Alma Faturası — " + fatura.Kod,
                    KullaniciId = OturumBilgisi.KullaniciId
                })) basarili = false;
            }
            return basarili;
        }

        /// <summary>
        /// Satın alma fatura kalemlerini listeler.
        /// Stok adı, kodu ve birimi join ile doldurulur.
        /// </summary>
        public IEnumerable<BaseHareketEntity> List(Expression<Func<SatinAlmaFaturaKalemleri, bool>> filter)
        {
            return List(filter, x => new SatinAlmaFaturaKalemleriS
            {
                Id = x.Id,
                SatinAlmaFaturaId = x.SatinAlmaFaturaId,
                StokId = x.StokId,
                StokAdi = x.Stok.StokAdi,
                StokKodu = x.Stok.Kod,
                BirimId = x.BirimId,
                BirimAdi = x.Birim.BirimAdi,
                Miktar = x.Miktar,
                BirimFiyat = x.BirimFiyat,
                KdvTutari = x.KdvTutari,
                SatirToplami = x.SatirToplami,
                KdvOrani = x.KdvOrani
            }).OrderBy(x => x.StokAdi).ToList();
        }
    }
}
