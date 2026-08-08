// =============================================================================
// DOSYA   : MasrafMerkeziBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Masraf merkezi kartı iş mantığı.
//           Giderleri bölüme/departmana göre takip eder. Hesap planı gibi
//           hiyerarşiktir — üst masraf merkezi adı join ile doldurulur.
// =============================================================================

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
using System;

namespace ToptanSatisTakip.Bll.General
{
    /// <summary>
    /// Masraf merkezi kartı iş mantığı sınıfı.
    /// Üst masraf merkezi adı join ile doldurulur.
    /// </summary>
    public class MasrafMerkeziBll : BaseGenelBll<MasrafMerkezi>, IBaseGenelBll, IBaseCommonBll
    {
        public MasrafMerkeziBll() : base(KartTuru.MasrafMerkezi) { }
        public MasrafMerkeziBll(Control ctrl) : base(ctrl, KartTuru.MasrafMerkezi) { }

        /// <summary>
        /// Tek masraf merkezi kaydını düzenleme formuna uygun MasrafMerkeziS
        /// DTO ile döndürür. Üst masraf merkezi adı join ile doldurulur.
        /// </summary>
        public override BaseEntity Single(Expression<Func<MasrafMerkezi, bool>> filter)
        {
            return BaseSingle(filter, x => new MasrafMerkeziS
            {
                Id = x.Id,
                Kod = x.Kod,
                MasrafMerkeziAdi = x.MasrafMerkeziAdi,
                UstMasrafMerkeziId = x.UstMasrafMerkeziId,
                // Üst masraf merkezi yoksa (ana masraf merkezi) null döner
                UstMasrafMerkeziAdi = x.UstMasrafMerkezi != null
                    ? x.UstMasrafMerkezi.MasrafMerkeziAdi : null,
                Aciklama = x.Aciklama,
                Durum = x.Durum
            });
        }

        /// <summary>
        /// Masraf merkezi listesini grid görünümüne uygun MasrafMerkeziL DTO
        /// ile döndürür. Koda göre sıralıdır.
        /// </summary>
        public override IEnumerable<BaseEntity> List(Expression<Func<MasrafMerkezi, bool>> filter)
        {
            return BaseList(filter, x => new MasrafMerkeziL
            {
                Id = x.Id,
                Kod = x.Kod,
                MasrafMerkeziAdi = x.MasrafMerkeziAdi,
                UstMasrafMerkeziId = x.UstMasrafMerkeziId,
                UstMasrafMerkeziAdi = x.UstMasrafMerkezi != null
                    ? x.UstMasrafMerkezi.MasrafMerkeziAdi : null,
                Aciklama = x.Aciklama,
                Durum = x.Durum
            }).OrderBy(x => x.Kod).ToList();
        }
    }
}
