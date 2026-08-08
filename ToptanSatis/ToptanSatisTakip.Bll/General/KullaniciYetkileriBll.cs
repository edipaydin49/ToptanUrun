// =============================================================================
// DOSYA   : KullaniciYetkileriBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Kullanıcı yetkileri iş mantığı.
//           Her kullanıcı için (Rol'ünden BAĞIMSIZ, kişiye özel) hangi kart
//           türünde ne işlem yapabileceğini tanımlar. Görüntüleme, ekleme,
//           değiştirme, silme yetkileri ayrı ayrı verilir.
// BAĞIMLI : Kullanici entity'sine bağlıdır.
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
    /// Kullanıcı yetkileri iş mantığı sınıfı.
    /// KartTuru enum açıklaması kullanıcıya gösterilir.
    /// </summary>
    public class KullaniciYetkileriBll : BaseHareketBll<KullaniciYetkileri, ToptanSatisContext>,
        IBaseHareketSelectBll<KullaniciYetkileri>
    {
        /// <summary>
        /// Belirli bir kullanıcıya ait (kişiye özel) yetkileri listeler.
        /// KartTuru adına göre sıralıdır.
        /// </summary>
        public IEnumerable<BaseHareketEntity> List(Expression<Func<KullaniciYetkileri, bool>> filter)
        {
            var liste = List(filter, x => new KullaniciYetkileriL
            {
                Id = x.Id,
                KullaniciId = x.KullaniciId,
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
        /// Belirli bir kullanıcının belirli bir kart türündeki KİŞİYE ÖZEL
        /// (Rol'den bağımsız) yetki override'ını döndürür — satır yoksa null
        /// döner ve çağıran taraf (GeneralFunctions.YetkiKontrolu) Rol'e düşer.
        /// </summary>
        public KullaniciYetkileriL KullaniciYetkisi(long kullaniciId, Common.Enums.KartTuru kartTuru)
        {
            return List(x => x.KullaniciId == kullaniciId && x.KartTuru == kartTuru)
                .FirstOrDefault() as KullaniciYetkileriL;
        }
    }
}
