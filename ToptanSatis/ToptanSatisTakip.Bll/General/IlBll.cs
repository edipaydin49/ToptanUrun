// =============================================================================
// DOSYA   : IlBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : İl kartı iş mantığı.
//           Türkiye illerini yönetir.
//           Şube adres seçiminde IlListForm'u besler.
//           IlceBll tarafından ilçe filtrelemesinde kullanılır.
// BAĞIMLI : Il entity, IlL DTO, IlS DTO
// KartTuru: KartTuru.Il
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
    /// İl kartı iş mantığı sınıfı.
    /// Şube formunda il seçimi için IlListForm'u besler.
    /// BaseEntity'den türediğinden Durum alanı yoktur — aktif/pasif filtresi yapılmaz.
    /// </summary>
    public class IlBll : BaseGenelBll<Il>, IBaseGenelBll, IBaseCommonBll
    {
        /// <summary>Liste formu için parametresiz constructor.</summary>
        public IlBll() : base(KartTuru.Il) { }

        /// <summary>Edit formu için — BLL doğrulama mesajlarını forma iletir.</summary>
        /// <param name="ctrl">Mesajların gösterileceği form kontrolü (her zaman "this").</param>
        public IlBll(Control ctrl) : base(ctrl, KartTuru.Il) { }

        /// <summary>
        /// Tek il kaydını düzenleme formuna uygun IlS DTO ile döndürür.
        /// NesneyiKontrollereBagla içinde (IlS) cast ile kullanılır.
        /// </summary>
        /// <param name="filter">Id veya Kod bazlı filtre ifadesi.</param>
        /// <returns>IlS DTO — Il entity'sinden miras alır.</returns>
        public override BaseEntity Single(Expression<Func<Il, bool>> filter)
            => BaseSingle(filter, x => new IlS
            {
                Id = x.Id,
                Kod = x.Kod,
                IlAdi = x.IlAdi,
                PlakKodu = x.PlakKodu
            });

        /// <summary>
        /// İl listesini grid görünümüne uygun IlL DTO ile döndürür.
        /// Alfabetik il adına göre sıralıdır.
        /// </summary>
        /// <param name="filter">x => true şeklinde tüm kayıtlar veya özel filtre.</param>
        /// <returns>IlL DTO listesi — il adına göre sıralı.</returns>
        public override IEnumerable<BaseEntity> List(Expression<Func<Il, bool>> filter)
            => BaseList(filter, x => new IlL
            {
                Id = x.Id,
                Kod = x.Kod,
                IlAdi = x.IlAdi,
                PlakKodu = x.PlakKodu
            }).OrderBy(x => x.IlAdi).ToList();
    }
}