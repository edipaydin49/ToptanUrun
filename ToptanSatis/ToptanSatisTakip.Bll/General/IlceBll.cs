// =============================================================================
// DOSYA   : IlceBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : İlçe kartı iş mantığı.
//           Türkiye ilçelerini yönetir.
//           Şube adres seçiminde, il seçildikten sonra
//           IleGoreListele() ile sadece o ile ait ilçeler listelenir.
//           IlceListForm'u besler.
// BAĞIMLI : Ilce entity, IlceL DTO, IlceS DTO, Il (JOIN ile IlAdi getirilir)
// KartTuru: KartTuru.Ilce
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
    /// İlçe kartı iş mantığı sınıfı.
    /// BaseEntity'den türediğinden Durum alanı yoktur — aktif/pasif filtresi yapılmaz.
    /// IleGoreListele() ile seçilen ile ait ilçeler filtrelenebilir.
    /// </summary>
    public class IlceBll : BaseGenelBll<Ilce>, IBaseGenelBll, IBaseCommonBll
    {
        /// <summary>Liste formu için parametresiz constructor.</summary>
        public IlceBll() : base(KartTuru.Ilce) { }

        /// <summary>Edit formu için — BLL doğrulama mesajlarını forma iletir.</summary>
        /// <param name="ctrl">Mesajların gösterileceği form kontrolü (her zaman "this").</param>
        public IlceBll(Control ctrl) : base(ctrl, KartTuru.Ilce) { }

        /// <summary>
        /// Tek ilçe kaydını düzenleme formuna uygun IlceS DTO ile döndürür.
        /// NesneyiKontrollereBagla içinde (IlceS) cast ile kullanılır.
        /// </summary>
        /// <param name="filter">Id veya Kod bazlı filtre ifadesi.</param>
        /// <returns>IlceS DTO — Ilce entity'sinden miras alır.</returns>
        public override BaseEntity Single(Expression<Func<Ilce, bool>> filter)
            => BaseSingle(filter, x => new IlceS
            {
                Id = x.Id,
                Kod = x.Kod,
                IlId = x.IlId,
                IlceAdi = x.IlceAdi,
                IlAdi = x.Il != null ? x.Il.IlAdi : null
            });

        /// <summary>
        /// İlçe listesini grid görünümüne uygun IlceL DTO ile döndürür.
        /// IlAdi, JOIN ile Il tablosundan getirilir.
        /// İl adına, sonra ilçe adına göre sıralıdır.
        /// </summary>
        /// <param name="filter">x => true (tüm ilçeler) veya IlId bazlı filtre.</param>
        /// <returns>IlceL DTO listesi — il adı ve ilçe adına göre sıralı.</returns>
        public override IEnumerable<BaseEntity> List(Expression<Func<Ilce, bool>> filter)
            => BaseList(filter, x => new IlceL
            {
                Id = x.Id,
                Kod = x.Kod,
                IlceAdi = x.IlceAdi,
                IlAdi = x.Il != null ? x.Il.IlAdi : null,
                IlId = x.IlId
            }).OrderBy(x => x.IlAdi).ThenBy(x => x.IlceAdi).ToList();

        /// <summary>
        /// Seçilen ile ait ilçeleri listeler.
        /// SubeEditForm'da il seçildikten sonra bu metot çağrılarak
        /// yalnızca o ile bağlı ilçeler IlceListForm'da gösterilir.
        /// </summary>
        /// <param name="ilId">Filtrelenecek ilin Id değeri.</param>
        /// <returns>O ile ait IlceL DTO listesi.</returns>
        public IEnumerable<BaseEntity> IleGoreListele(long ilId)
            => List(x => x.IlId == ilId);
    }
}