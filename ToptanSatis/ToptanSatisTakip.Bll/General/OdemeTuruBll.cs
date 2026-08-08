// =============================================================================
// DOSYA   : OdemeTuruBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Ödeme türü kartı iş mantığı.
//           Nakit, çek, senet, havale, EFT gibi ödeme yöntemlerini tanımlar.
//           OdemeBilgileri kaydında hangi ödeme yöntemiyle ödeme yapıldığını belirtir.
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
    /// Ödeme türü kartı iş mantığı sınıfı.
    /// BaseGenelBll'in varsayılan Single/List metodları yeterli olduğundan
    /// sadece OdemeTipi alanını da listede gösterecek şekilde override edildi.
    /// </summary>
    public class OdemeTuruBll : BaseGenelBll<OdemeTuru>, IBaseGenelBll, IBaseCommonBll
    {
        public OdemeTuruBll() : base(KartTuru.OdemeTuru) { }
        public OdemeTuruBll(Control ctrl) : base(ctrl, KartTuru.OdemeTuru) { }

        /// <summary>
        /// Ödeme türü listesini OdemeTuruL DTO ile döndürür.
        /// OdemeTipi enum açıklaması da doldurulur.
        /// </summary>
        public override IEnumerable<BaseEntity> List(Expression<Func<OdemeTuru, bool>> filter)
        {
            return BaseList(filter, x => new OdemeTuruL
            {
                Id = x.Id,
                Kod = x.Kod,
                OdemeTuruAdi = x.OdemeTuruAdi,
                OdemeTipi = x.OdemeTipi,
                Aciklama = x.Aciklama
            }).OrderBy(x => x.Kod).ToList();
        }
    }
}