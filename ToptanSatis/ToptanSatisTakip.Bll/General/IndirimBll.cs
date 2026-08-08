// =============================================================================
// DOSYA   : IndirimBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : İndirim kartı iş mantığı.
//           Belirli ürün veya ürün gruplarına uygulanan indirimleri yönetir.
//           IndirimUrunBilgileri alt tablosuyla hangi ürünlere uygulandığı belirlenir.
// BAĞIMLI : IndirimTuru, OzelKod entity'lerine bağlıdır.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Windows.Forms;
using ToptanSatisTakip.Bll.Base;
using ToptanSatisTakip.Bll.Interfaces;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Bll.General
{
    /// <summary>
    /// İndirim kartı iş mantığı sınıfı.
    /// IndirimOrani: 0-100 arası yüzde değer. 0 ise tutar bazlı indirim uygulanır.
    /// </summary>
    public class IndirimBll : BaseGenelBll<Indirim>, IBaseCommonBll
    {
        public IndirimBll() : base(KartTuru.Indirim) { }
        public IndirimBll(Control ctrl) : base(ctrl, KartTuru.Indirim) { }

        /// <summary>
        /// Tek indirim kaydını düzenleme formuna uygun IndirimS DTO ile döndürür.
        /// İndirim türü ve özel kod adları join ile doldurulur.
        /// </summary>
        public override BaseEntity Single(Expression<Func<Indirim, bool>> filter)
        {
            return BaseSingle(filter, x => new IndirimS
            {
                Id = x.Id,
                Kod = x.Kod,
                IndirimAdi = x.IndirimAdi,
                IndirimTuruId = x.IndirimTuruId,
                IndirimTuruAdi = x.IndirimTuru.IndirimTuruAdi,
                IndirimOrani = x.IndirimOrani,
                OzelKod1Id = x.OzelKod1Id,
                OzelKod1Adi = x.OzelKod1 != null ? x.OzelKod1.OzelKodAdi : null,
                OzelKod2Id = x.OzelKod2Id,
                OzelKod2Adi = x.OzelKod2 != null ? x.OzelKod2.OzelKodAdi : null,
                Aciklama = x.Aciklama,
                Durum = x.Durum
            });
        }

        /// <summary>
        /// İndirim listesini grid görünümüne uygun IndirimL DTO ile döndürür.
        /// </summary>
        public override IEnumerable<BaseEntity> List(Expression<Func<Indirim, bool>> filter)
        {
            return BaseList(filter, x => new IndirimL
            {
                Id = x.Id,
                Kod = x.Kod,
                IndirimAdi = x.IndirimAdi,
                IndirimTuruAdi = x.IndirimTuru.IndirimTuruAdi,
                IndirimOrani = x.IndirimOrani,
                OzelKod1Adi = x.OzelKod1 != null ? x.OzelKod1.OzelKodAdi : null,
                OzelKod2Adi = x.OzelKod2 != null ? x.OzelKod2.OzelKodAdi : null,
                Aciklama = x.Aciklama
            }).OrderBy(x => x.Kod).ToList();
        }
    }

    /// <summary>
    /// İndirim ürün bilgileri (alt tablo) iş mantığı.
    /// IndirimUrunBilgileri : BaseHareketEntity olduğundan
    /// BaseGenelBll DEĞİL, BaseHareketBll tabanlıdır
    /// (BaseGenelBll where T : BaseEntity kısıtına takılır).
    /// </summary>
    public class IndirimUrunBilgileriBll
        : BaseHareketBll<IndirimUrunBilgileri, ToptanSatisTakip.Data.Contexts.ToptanSatisContext>
    {
        /// <summary>
        /// Alt tablo satırlarını IndirimUrunBilgileriL DTO ile döndürür.
        /// Stok, ÜrünGrubu ve Kategori adları JOIN ile doldurulur.
        /// BaseHareketBll.List(filter, selector) protected metodu kullanılır.
        /// </summary>
        public IEnumerable<BaseHareketEntity> List(
            Expression<Func<IndirimUrunBilgileri, bool>> filter)
        {
            return List(filter, x => new IndirimUrunBilgileriL
            {
                Id = x.Id,
                IndirimId = x.IndirimId,
                StokId = x.StokId,
                StokAdi = x.Stok != null ? x.Stok.StokAdi : null,
                StokKodu = x.Stok != null ? x.Stok.Kod : null,
                UrunGrubuId = x.UrunGrubuId,
                UrunGrubuAdi = x.UrunGrubu != null ? x.UrunGrubu.UrunGrubuAdi : null,
                UrunKategorisiId = x.UrunKategorisiId,
                UrunKategorisiAdi = x.UrunKategorisi != null
                                        ? x.UrunKategorisi.KategoriAdi : null
            }).ToList();
        }
    }
}