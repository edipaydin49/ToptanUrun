// =============================================================================
// DOSYA   : RaporBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Rapor kartı iş mantığı.
//           DevExpress XtraReport şablonlarını veritabanında saklar ve yönetir.
//           Rapor tasarımı bu kart üzerinden yapılır.
//           Rapor türüne göre (satış, stok, tahsilat vb.) filtrelenebilir.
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
    /// Rapor kartı iş mantığı sınıfı.
    /// Rapor şablonu byte[] olarak Dosya alanında saklanır.
    /// List metodunda Dosya alanı DTO'ya aktarılmaz (performans için).
    /// </summary>
    public class RaporBll : BaseGenelBll<Rapor>, IBaseGenelBll, IBaseCommonBll
    {
        public RaporBll() : base(KartTuru.RaporTasarim) { }
        public RaporBll(Control ctrl) : base(ctrl, KartTuru.RaporTasarim) { }

        /// <summary>
        /// Rapor listesini grid görünümüne uygun RaporL DTO ile döndürür.
        /// Dosya alanı liste DTO'suna dahil edilmez (büyük binary veri).
        /// </summary>
        public override IEnumerable<BaseEntity> List(Expression<Func<Rapor, bool>> filter)
        {
            return BaseList(filter, x => new RaporL
            {
                Id = x.Id,
                Kod = x.Kod,
                RaporAdi = x.RaporAdi,
                Aciklama = x.Aciklama
            }).OrderBy(x => x.RaporAdi).ToList();
        }
    }
}