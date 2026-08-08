// =============================================================================
// DOSYA   : SatinAlmaSiparisKalemleriBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Satın alma sipariş kalemi (satır) iş mantığı.
//           SatinAlmaSiparisEditForm'un alt tablosundaki ürün satırlarını
//           yönetir. Her satır bir stok kartı, miktar ve birim fiyat içerir.
// BAĞIMLI : SatinAlmaSiparis, Stok, Birim entity'lerine bağlıdır.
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
    /// Satın alma sipariş kalemi iş mantığı sınıfı.
    /// Grid üzerinde Insert/Update/Delete işlemleri IBaseHareketEntity ile yönetilir.
    /// </summary>
    public class SatinAlmaSiparisKalemleriBll : BaseHareketBll<SatinAlmaSiparisKalemleri, ToptanSatisContext>,
        IBaseHareketSelectBll<SatinAlmaSiparisKalemleri>
    {
        /// <summary>
        /// Satın alma sipariş kalemlerini listeler.
        /// Stok adı, kodu ve birimi join ile doldurulur.
        /// </summary>
        public IEnumerable<BaseHareketEntity> List(Expression<Func<SatinAlmaSiparisKalemleri, bool>> filter)
        {
            return List(filter, x => new SatinAlmaSiparisKalemleriS
            {
                Id = x.Id,
                SatinAlmaSiparisId = x.SatinAlmaSiparisId,
                StokId = x.StokId,
                StokAdi = x.Stok.StokAdi,
                StokKodu = x.Stok.Kod,
                BirimId = x.BirimId,
                BirimAdi = x.Birim.BirimAdi,
                Miktar = x.Miktar,
                TeslimEdilen = x.TeslimEdilen,
                // Kalan teslim = Sipariş miktarı - teslim edilen
                KalanMiktar = x.Miktar - x.TeslimEdilen,
                BirimFiyat = x.BirimFiyat,
                SatirToplami = x.SatirToplami
            }).OrderBy(x => x.StokAdi).ToList();
        }
    }
}
