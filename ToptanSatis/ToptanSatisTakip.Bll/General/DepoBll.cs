// =============================================================================
// DOSYA   : DepoBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Depo kartı iş mantığı.
//           Stok fiziksel depolama alanlarını yönetir.
//           Her depo bir şubeye bağlıdır.
//           Stok hareketleri depo bazında takip edilir.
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
    /// Depo kartı iş mantığı sınıfı.
    /// Şube adı join ile doldurulur.
    /// </summary>
    public class DepoBll : BaseGenelBll<Depo>, IBaseGenelBll, IBaseCommonBll
    {
        public DepoBll() : base(KartTuru.Depo) { }
        public DepoBll(Control ctrl) : base(ctrl, KartTuru.Depo) { }

        /// <summary>
        /// Tek depo kaydını düzenleme formuna uygun DepoS DTO ile döndürür.
        /// </summary>
        public override BaseEntity Single(Expression<Func<Depo, bool>> filter)
        {
            return BaseSingle(filter, x => new DepoS
            {
                Id = x.Id,
                Kod = x.Kod,
                DepoAdi = x.DepoAdi,
                SubeId = x.SubeId,
                SubeAdi = x.Sube.SubeAdi,
                Aciklama = x.Aciklama,
                Durum = x.Durum,
                Enlem = x.Enlem,
                Boylam = x.Boylam
            });
        }

        /// <summary>
        /// Depo listesini grid görünümüne uygun DepoL DTO ile döndürür.
        /// </summary>
        public override IEnumerable<BaseEntity> List(Expression<Func<Depo, bool>> filter)
        {
            return BaseList(filter, x => new DepoL
            {
                Id = x.Id,
                Kod = x.Kod,
                DepoAdi = x.DepoAdi,
                SubeAdi = x.Sube.SubeAdi,
                Aciklama = x.Aciklama
            }).OrderBy(x => x.SubeAdi).ThenBy(x => x.Kod).ToList();
        }
    }
}