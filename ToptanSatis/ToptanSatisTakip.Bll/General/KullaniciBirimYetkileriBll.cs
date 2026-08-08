// =============================================================================
// DOSYA   : KullaniciBirimYetkileriBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Kullanıcı birim (şube) yetkileri iş mantığı.
//           Kullanıcının hangi şubede hangi kartlara erişebileceğini tanımlar.
//           Çok şubeli yapılarda şube bazlı erişim kontrolü için kullanılır.
//           KullaniciSubeleri() ile GeneralFunctions.SubeYetkiKontrolu()
//           (UI.Win) tarafından okunur.
// BAĞIMLI : Kullanici, Sube entity'lerine bağlıdır.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using ToptanSatisTakip.Bll.Base;
using ToptanSatisTakip.Bll.Interfaces;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.Data.Contexts;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Bll.General
{
    /// <summary>
    /// Kullanıcı birim yetkileri iş mantığı sınıfı.
    /// KartTuru adı enum açıklamasından doldurulur.
    /// </summary>
    public class KullaniciBirimYetkileriBll : BaseHareketBll<KullaniciBirimYetkileri, ToptanSatisContext>,
        IBaseHareketSelectBll<KullaniciBirimYetkileri>
    {
        /// <summary>
        /// Kullanıcı birim yetkilerini listeler.
        /// Kullanıcı adı, şube adı ve kart türü adı join ile doldurulur.
        /// </summary>
        public IEnumerable<BaseHareketEntity> List(Expression<Func<KullaniciBirimYetkileri, bool>> filter)
        {
            var liste = List(filter, x => new KullaniciBirimYetkileriL
            {
                Id = x.Id,
                KullaniciId = x.KullaniciId,
                KullaniciAdi = x.Kullanici.Adi + " " + x.Kullanici.Soyadi,
                KartTuru = x.KartTuru,
                SubeId = x.SubeId,
                SubeAdi = x.Sube != null ? x.Sube.SubeAdi : null
            }).ToList();

            // Kart türünün Türkçe açıklaması — ToName() reflection kullanıyor,
            // LINQ to Entities'e çevrilemez, bu yüzden sorgu materialize
            // olduktan sonra bellekte doldurulur.
            foreach (var item in liste)
                item.KartTuruAdi = item.KartTuru.ToName();

            return liste.OrderBy(x => x.KullaniciAdi).ThenBy(x => x.KartTuruAdi).ToList();
        }

        /// <summary>
        /// Kullanıcının belirli bir kart türü için erişebileceği şube Id'lerini
        /// döndürür. Boş liste = kısıtlama YOK, kullanıcı tüm şubeleri
        /// görebilir; en az bir kayıt varsa kullanıcı SADECE bu şubelere
        /// erişebilir. GeneralFunctions.SubeYetkiKontrolu() tarafından kullanılır.
        /// </summary>
        public IEnumerable<long> KullaniciSubeleri(long kullaniciId, KartTuru kartTuru)
        {
            return List(x => x.KullaniciId == kullaniciId && x.KartTuru == kartTuru)
                .Cast<KullaniciBirimYetkileriL>()
                .Where(x => x.SubeId != null)
                .Select(x => x.SubeId.Value)
                .ToList();
        }
    }
}