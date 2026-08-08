// =============================================================================
// DOSYA   : VaryantBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Stok varyant kartı iş mantığı.
//           Ürün beden/renk gibi varyasyonlarını yönetir.
//           Tayt: S-M-L-XL (standart veya karışık beden)
//           Pijama: S-M-L-XL karışık paket (her bedenden 1-2 adet)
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
    /// Varyant kartı iş mantığı sınıfı.
    /// BedenTuru enum'u ile hangi beden tipinde olduğu belirlenir.
    /// Ürün grubuna göre filtrelenebilir.
    /// </summary>
    public class VaryantBll : BaseGenelBll<Varyant>, IBaseGenelBll, IBaseCommonBll
    {
        public VaryantBll() : base(KartTuru.Varyant) { }
        public VaryantBll(Control ctrl) : base(ctrl, KartTuru.Varyant) { }

        /// <summary>
        /// Tek varyant kaydını düzenleme formuna uygun VaryantS DTO ile döndürür.
        /// Ürün grubu adı join ile doldurulur.
        /// </summary>
        public override BaseEntity Single(Expression<Func<Varyant, bool>> filter)
        {
            return BaseSingle(filter, x => new VaryantS
            {
                Id = x.Id,
                Kod = x.Kod,
                VaryantAdi = x.VaryantAdi,
                BedenTuru = x.BedenTuru,
                UrunGrubuId = x.UrunGrubuId,
                UrunGrubuAdi = x.UrunGrubu.UrunGrubuAdi,
                Aciklama = x.Aciklama,
                Durum = x.Durum
            });
        }

        /// <summary>
        /// Varyant listesini grid görünümüne uygun VaryantL DTO ile döndürür.
        /// Ürün grubuna ve beden türüne göre sıralıdır.
        /// </summary>
        public override IEnumerable<BaseEntity> List(Expression<Func<Varyant, bool>> filter)
        {
            return BaseList(filter, x => new VaryantL
            {
                Id = x.Id,
                Kod = x.Kod,
                VaryantAdi = x.VaryantAdi,
                BedenTuru = x.BedenTuru,
                UrunGrubuAdi = x.UrunGrubu.UrunGrubuAdi,
                Aciklama = x.Aciklama
            }).OrderBy(x => x.UrunGrubuAdi).ThenBy(x => x.BedenTuru).ToList();
        }

        /// <summary>
        /// Belirli bir ürün grubuna ait varyantları listeler.
        /// Stok formunda grup seçilince varyant seçimi için kullanılır.
        /// </summary>
        public IEnumerable<BaseEntity> GrubaGoreListele(long urunGrubuId)
        {
            return List(x => x.Durum && x.UrunGrubuId == urunGrubuId);
        }
    }
}