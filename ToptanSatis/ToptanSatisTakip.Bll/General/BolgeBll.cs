// =============================================================================
// DOSYA   : BolgeBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Bölge kartı iş mantığı.
//           Müşteri ve plasiyer coğrafi bölge gruplandırması için kullanılır.
//           Bölge bazlı satış raporu filtrelemesinde kullanılır.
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
    /// Bölge kartı iş mantığı sınıfı.
    /// </summary>
    public class BolgeBll : BaseGenelBll<Bolge>, IBaseGenelBll, IBaseCommonBll
    {
        public BolgeBll() : base(KartTuru.Bolge) { }
        public BolgeBll(Control ctrl) : base(ctrl, KartTuru.Bolge) { }

        /// <summary>
        /// Tek bölge kaydını düzenleme formuna uygun BolgeS DTO ile döndürür.
        /// </summary>
        public override BaseEntity Single(Expression<Func<Bolge, bool>> filter)
        {
            return BaseSingle(filter, x => new BolgeS
            {
                Id = x.Id,
                Kod = x.Kod,
                BolgeAdi = x.BolgeAdi,
                Aciklama = x.Aciklama,
                Durum = x.Durum
            });
        }

        /// <summary>
        /// Bölge listesini grid görünümüne uygun BolgeL DTO ile döndürür.
        /// NOT: Daha önce bu override yoktu — BaseGenelBll'in varsayılan
        /// List() metodu ham Bolge entity'sini döndürüyordu. CariEditForm/
        /// PlasiyerEditForm gibi formların SecimYap() metodları seçilen
        /// satırı "as BolgeL" ile cast ediyor; Bolge, BolgeL'den türemediği
        /// için bu cast her zaman null dönüyor ve seçilen bölge forma hiç
        /// yazılmıyordu ("seçtiğim bölge görünmüyor" hatası).
        /// </summary>
        public override IEnumerable<BaseEntity> List(Expression<Func<Bolge, bool>> filter)
        {
            return BaseList(filter, x => new BolgeL
            {
                Id = x.Id,
                Kod = x.Kod,
                BolgeAdi = x.BolgeAdi,
                Aciklama = x.Aciklama
            }).OrderBy(x => x.BolgeAdi).ToList();
        }
    }
}