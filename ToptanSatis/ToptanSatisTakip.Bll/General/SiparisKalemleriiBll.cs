// =============================================================================
// DOSYA   : SiparisKalemleriiBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Sipariş kalemi (satır) iş mantığı.
//           Sipariş formunun alt tablosundaki ürün satırlarını yönetir.
//           Her satır bir stok kartı, miktar ve fiyat içerir.
//           SevkEdilen alanı ile kısmi sevk takibi yapılır.
// BAĞIMLI : Siparis, Stok, Birim entity'lerine bağlıdır.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using ToptanSatisTakip.Bll.Base;
using ToptanSatisTakip.Bll.Interfaces;
using ToptanSatisTakip.Data.Contexts;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Bll.General
{
    /// <summary>
    /// Sipariş kalemi iş mantığı sınıfı.
    /// Grid üzerinde Insert/Update/Delete işlemleri IBaseHareketEntity ile yönetilir.
    /// </summary>
    public class SiparisKalemleriiBll : BaseHareketBll<SiparisKalemleri, ToptanSatisContext>,
        IBaseHareketSelectBll<SiparisKalemleri>
    {
        /// <summary>
        /// Sipariş kalemlerini listeler.
        /// Stok adı, kodu ve birimi join ile doldurulur.
        /// </summary>
        public IEnumerable<BaseHareketEntity> List(Expression<Func<SiparisKalemleri, bool>> filter)
        {
            return List(filter, x => new SiparisKalemleriS
            {
                Id = x.Id,
                SiparisId = x.SiparisId,
                StokId = x.StokId,
                StokAdi = x.Stok.StokAdi,
                StokKodu = x.Stok.Kod,
                BirimId = x.BirimId,
                BirimAdi = x.Birim.BirimAdi,
                Miktar = x.Miktar,
                // Sevk edilen miktar — kısmi sevk takibi için
                SevkEdilen = x.SevkEdilen,
                // Kalan sevk = Sipariş miktarı - sevk edilen
                KalanMiktar = x.Miktar - x.SevkEdilen,
                BirimFiyat = x.BirimFiyat,
                IndirimOrani = x.IndirimOrani,
                IndirimTutari = x.IndirimTutari,
                SatirToplami = x.SatirToplami,
                KdvSekli = x.KdvSekli,
                KdvOrani = x.KdvOrani
            }).OrderBy(x => x.StokAdi).ToList();
        }
    }
}