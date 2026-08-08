// =============================================================================
// DOSYA   : SatisFaturaKalemleriiBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Satış faturası kalemi iş mantığı.
//           Fatura formunun alt tablosundaki ürün satırlarını yönetir.
//           Her satır: stok, miktar, birim fiyat, indirim, KDV bilgisi içerir.
// BAĞIMLI : SatisFatura, Stok, Birim entity'lerine bağlıdır.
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
    /// Satış faturası kalemi iş mantığı sınıfı.
    /// </summary>
    public class SatisFaturaKalemleriiBll : BaseHareketBll<SatisFaturaKalemleri, ToptanSatisContext>,
        IBaseHareketSelectBll<SatisFaturaKalemleri>
    {
        /// <summary>
        /// FaturaTuru'ne göre stok yönü çarpanı: satış = düşüm (-1), satış
        /// iadesi/satın alma = artış (+1), proforma = gerçek stok hareketi
        /// DEĞİL (0). SatisFatura entity'si hem satış hem satın alma
        /// faturalarını (ve iadelerini) TEK tabloda tutuyor — bkz. FaturaTuru enum'ı.
        /// </summary>
        private static decimal FaturaTuruCarpani(FaturaTuru tur)
        {
            switch (tur)
            {
                case FaturaTuru.SatisFaturasi: return -1;
                case FaturaTuru.SatisIadeFaturasi: return 1;
                case FaturaTuru.SatinAlmaFaturasi: return 1;
                case FaturaTuru.SatinAlmaIadeFaturasi: return -1;
                default: return 0; // ProformaFatura — gerçek stok hareketi değil
            }
        }

        /// <summary>StokHareketleri denetim satırında görünecek hareket türü.</summary>
        private static StokHareketTuru? HareketTuruBelirle(FaturaTuru tur)
        {
            switch (tur)
            {
                case FaturaTuru.SatisFaturasi: return StokHareketTuru.SatisCikisi;
                case FaturaTuru.SatisIadeFaturasi: return StokHareketTuru.IadeGirisiMusteri;
                case FaturaTuru.SatinAlmaFaturasi: return StokHareketTuru.SatinAlmaGirisi;
                case FaturaTuru.SatinAlmaIadeFaturasi: return StokHareketTuru.IadeCikisiTedarikci;
                default: return null;
            }
        }

        /// <summary>
        /// Fatura kalemlerini ekler VE her satır için Stok.StokMiktari'nı
        /// Miktar x Birim.Carpan x FaturaTuruCarpani kadar günceller.
        /// TÜM satırlar aynı FaturaId'ye ait olduğundan üst faturanın
        /// FaturaTuru'ü TEK sorguda okunur.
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
        /// Fatura kalemi kaydını siler VE StokMiktari'ndaki etkisini TERS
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
            var kalemler = entities.OfType<SatisFaturaKalemleri>().ToList();
            if (kalemler.Count == 0) return true;

            var faturaId = kalemler[0].FaturaId;
            var fatura = ListEntity<SatisFatura, SatisFatura>(x => x.Id == faturaId, x => x).FirstOrDefault();
            if (fatura == null) return true;

            var faturaCarpani = FaturaTuruCarpani(fatura.FaturaTuru);
            if (faturaCarpani == 0) return true;

            var hareketTuru = HareketTuruBelirle(fatura.FaturaTuru);

            var stokBll = new StokBll();
            var hareketBll = new StokHareketleriBll();
            var basarili = true;
            foreach (var kalem in kalemler)
            {
                var birimCarpani = StokBll.BirimCarpaniGetir(kalem.BirimId);
                var miktar = yon * faturaCarpani * kalem.Miktar * birimCarpani;
                stokBll.StokMiktariGuncelle(kalem.StokId, miktar);

                if (hareketTuru == null) continue;
                if (!hareketBll.IzlemeKaydiEkle(new StokHareketleri
                {
                    StokId = kalem.StokId,
                    SubeId = fatura.SubeId,
                    HareketTuru = hareketTuru.Value,
                    HareketTarihi = fatura.FaturaTarihi,
                    Miktar = miktar,
                    BirimId = kalem.BirimId,
                    BirimMaliyet = kalem.BirimFiyat,
                    KaynakBelgeId = fatura.Id,
                    KaynakBelgeNo = fatura.Kod,
                    Aciklama = fatura.FaturaTuru.ToName() + " — " + fatura.Kod,
                    KullaniciId = OturumBilgisi.KullaniciId
                })) basarili = false;
            }
            return basarili;
        }

        /// <summary>
        /// Fatura kalemlerini listeler.
        /// Stok adı, kodu ve birimi join ile doldurulur.
        /// </summary>
        public IEnumerable<BaseHareketEntity> List(Expression<Func<SatisFaturaKalemleri, bool>> filter)
        {
            return List(filter, x => new SatisFaturaKalemleriS
            {
                Id = x.Id,
                FaturaId = x.FaturaId,
                StokId = x.StokId,
                StokAdi = x.Stok.StokAdi,
                StokKodu = x.Stok.Kod,
                BirimId = x.BirimId,
                BirimAdi = x.Birim.BirimAdi,
                Miktar = x.Miktar,
                BirimFiyat = x.BirimFiyat,
                IndirimOrani = x.IndirimOrani,
                IndirimTutari = x.IndirimTutari,
                KdvHaricTutar = x.KdvHaricTutar,
                KdvTutari = x.KdvTutari,
                SatirToplami = x.SatirToplami,
                KdvSekli = x.KdvSekli,
                KdvOrani = x.KdvOrani
            }).OrderBy(x => x.StokAdi).ToList();
        }

        /// <summary>
        /// Satış raporu — belirtilen tarih aralığındaki tüm fatura kalemlerini
        /// satır bazında (fatura + cari + stok bilgisiyle) döndürür.
        /// </summary>
        public IEnumerable<SatisRaporuL> SatisRaporu(DateTime baslangic, DateTime bitis)
        {
            return List(
                x => x.Fatura.FaturaTarihi >= baslangic && x.Fatura.FaturaTarihi <= bitis,
                x => new SatisRaporuL
                {
                    FaturaId = x.FaturaId,
                    FaturaNo = x.Fatura.Kod,
                    FaturaTuru = x.Fatura.FaturaTuru,
                    FaturaTarihi = x.Fatura.FaturaTarihi,
                    CariAdi = x.Fatura.Cari.CariAdi,
                    CariKodu = x.Fatura.Cari.Kod,
                    PlasiyerAdi = x.Fatura.Plasiyer != null
                        ? x.Fatura.Plasiyer.Adi + " " + x.Fatura.Plasiyer.Soyadi
                        : string.Empty,
                    SubeAdi = x.Fatura.Sube.SubeAdi,
                    StokAdi = x.Stok.StokAdi,
                    StokKodu = x.Stok.Kod,
                    UrunGrubuAdi = x.Stok.UrunGrubu.UrunGrubuAdi,
                    BirimAdi = x.Birim.BirimAdi,
                    Miktar = x.Miktar,
                    BirimFiyat = x.BirimFiyat,
                    IndirimTutari = x.IndirimTutari,
                    KdvTutari = x.KdvTutari,
                    SatirToplami = x.SatirToplami,
                    GenelToplam = x.Fatura.GenelToplam,
                    Iptal = x.Fatura.Iptal
                })
                .OrderByDescending(x => x.FaturaTarihi)
                .ToList();
        }
    }
}