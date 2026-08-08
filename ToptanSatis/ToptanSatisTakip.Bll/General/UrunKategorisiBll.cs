// =============================================================================
// DOSYA   : UrunKategorisiBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Ürün kategorisi kartı iş mantığı.
//           Ürün grubunun alt kategorilerini yönetir.
//           Örnek: Pijama grubu → "Kısa Kol Pijama", "Uzun Kol Pijama"
//           Stok kartı bu kategoriye bağlıdır.
// BAĞIMLI : UrunGrubu entity'sine bağlıdır.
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
    /// Ürün kategorisi kartı iş mantığı sınıfı.
    /// Her kategori bir ürün grubuna aittir.
    /// Stok formunda grup seçildikten sonra bu kategoriler filtrelenerek gelir.
    /// </summary>
    public class UrunKategorisiBll : BaseGenelBll<UrunKategorisi>, IBaseGenelBll, IBaseCommonBll
    {
        public UrunKategorisiBll() : base(KartTuru.UrunKategorisi) { }
        public UrunKategorisiBll(Control ctrl) : base(ctrl, KartTuru.UrunKategorisi) { }

        /// <summary>
        /// Tek kategori kaydını düzenleme formuna uygun UrunKategorisiS DTO ile döndürür.
        /// Ürün grubu adı join ile doldurulur.
        /// </summary>
        public override BaseEntity Single(Expression<Func<UrunKategorisi, bool>> filter)
        {
            return BaseSingle(filter, x => new UrunKategorisiS
            {
                Id = x.Id,
                Kod = x.Kod,
                KategoriAdi = x.KategoriAdi,
                UrunGrubuId = x.UrunGrubuId,
                UrunGrubuAdi = x.UrunGrubu.UrunGrubuAdi,
                Aciklama = x.Aciklama,
                Durum = x.Durum
            });
        }

        /// <summary>
        /// Kategori listesini grid görünümüne uygun UrunKategorisiL DTO ile döndürür.
        /// Grup adına ve koda göre sıralıdır.
        /// </summary>
        public override IEnumerable<BaseEntity> List(Expression<Func<UrunKategorisi, bool>> filter)
        {
            return BaseList(filter, x => new UrunKategorisiL
            {
                Id = x.Id,
                Kod = x.Kod,
                KategoriAdi = x.KategoriAdi,
                UrunGrubuAdi = x.UrunGrubu.UrunGrubuAdi,
                Aciklama = x.Aciklama
            }).OrderBy(x => x.UrunGrubuAdi).ThenBy(x => x.Kod).ToList();
        }

        /// <summary>
        /// Belirli bir ürün grubuna ait kategorileri listeler.
        /// Stok formunda grup seçilince bu metot çağrılır.
        /// </summary>
        /// <param name="urunGrubuId">Filtrelenecek ürün grubu Id'si</param>
        public IEnumerable<BaseEntity> GrubaGoreListele(long urunGrubuId)
        {
            return List(x => x.Durum && x.UrunGrubuId == urunGrubuId);
        }
    }
}