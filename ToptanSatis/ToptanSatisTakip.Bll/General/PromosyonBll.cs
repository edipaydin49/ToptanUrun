// =============================================================================
// DOSYA   : PromosyonBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Promosyon kartı iş mantığı.
//           Belirli dönemlerde uygulanan promosyon kampanyalarını yönetir.
//           Şubeye özel promosyonlar tanımlanabilir.
// BAĞIMLI : Sube entity'sine bağlıdır.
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
    /// Promosyon kartı iş mantığı sınıfı.
    /// Şube adı join ile doldurulur.
    /// </summary>
    public class PromosyonBll : BaseGenelBll<Promosyon>, IBaseCommonBll
    {
        public PromosyonBll() : base(KartTuru.Promosyon) { }
        public PromosyonBll(Control ctrl) : base(ctrl, KartTuru.Promosyon) { }

        /// <summary>
        /// Tek promosyon kaydını düzenleme formuna uygun PromosyonS DTO ile döndürür.
        /// </summary>
        public override BaseEntity Single(Expression<Func<Promosyon, bool>> filter)
        {
            return BaseSingle(filter, x => new PromosyonS
            {
                Id = x.Id,
                Kod = x.Kod,
                PromosyonAdi = x.PromosyonAdi,
                SubeId = x.SubeId,
                SubeAdi = x.Sube.SubeAdi,
                Aciklama = x.Aciklama,
                Durum = x.Durum
            });
        }

        /// <summary>
        /// Promosyon listesini grid görünümüne uygun PromosyonL DTO ile döndürür.
        /// </summary>
        public override IEnumerable<BaseEntity> List(Expression<Func<Promosyon, bool>> filter)
        {
            return BaseList(filter, x => new PromosyonL
            {
                Id = x.Id,
                Kod = x.Kod,
                PromosyonAdi = x.PromosyonAdi,
                SubeAdi = x.Sube.SubeAdi,
                Aciklama = x.Aciklama
            }).OrderBy(x => x.Kod).ToList();
        }
    }
}