// =============================================================================
// DOSYA   : RolYetkileriBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Rol yetkileri iş mantığı.
//           Her role hangi kart türünde ne işlem yapabileceğini tanımlar.
//           Görüntüleme, ekleme, değiştirme, silme yetkileri ayrı ayrı verilir.
// BAĞIMLI : Rol entity'sine bağlıdır.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using ToptanSatisTakip.Bll.Base;
using ToptanSatisTakip.Bll.Interfaces;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.Data.Contexts;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Bll.General
{
    /// <summary>
    /// Rol yetkileri iş mantığı sınıfı.
    /// KartTuru enum açıklaması kullanıcıya gösterilir.
    /// </summary>
    public class RolYetkileriBll : BaseHareketBll<RolYetkileri, ToptanSatisContext>,
        IBaseHareketSelectBll<RolYetkileri>
    {
        /// <summary>
        /// Belirli bir role ait yetkileri listeler.
        /// KartTuru adına göre sıralıdır.
        /// </summary>
        public IEnumerable<BaseHareketEntity> List(Expression<Func<RolYetkileri, bool>> filter)
        {
            var liste = List(filter, x => new RolYetkileriL
            {
                Id = x.Id,
                RolId = x.RolId,
                KartTuru = x.KartTuru,
                Gorebilir = x.Gorebilir,
                Ekleyebilir = x.Ekleyebilir,
                Degistirebilir = x.Degistirebilir,
                Silebilir = x.Silebilir
            }).ToList();

            // Grid'in "Kart Türü" kolonu bu alana bağlı (colKartTuruAdi.FieldName =
            // "KartTuruAdi"). ToName() reflection kullanıyor, LINQ to Entities'e
            // çevrilemez — sorgu materialize olduktan sonra bellekte doldurulur,
            // ardından Türkçe alfabeye göre sıralanır.
            foreach (var item in liste)
                item.KartTuruAdi = item.KartTuru.ToName();

            return liste.OrderBy(x => x.KartTuruAdi).ToList();
        }

        /// <summary>
        /// Belirli bir rolün belirli bir kart türündeki yetkisini döndürür.
        /// Ekran açılışında yetki kontrolü için kullanılır.
        /// </summary>
        public RolYetkileriL RolYetkisi(long rolId, Common.Enums.KartTuru kartTuru)
        {
            return List(x => x.RolId == rolId && x.KartTuru == kartTuru)
                .FirstOrDefault() as RolYetkileriL;
        }
    }
}