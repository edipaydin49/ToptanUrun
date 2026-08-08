// =============================================================================
// DOSYA   : PlasiyerBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Plasiyer (saha satış temsilcisi) kartı iş mantığı.
//           Cari kartlarına ve siparişlere atanan satış temsilcisini yönetir.
//           Plasiyer bazlı satış raporu filtrelemesinde kullanılır.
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
    /// Plasiyer kartı iş mantığı sınıfı.
    /// Bölge ve özel kod alanları join ile doldurulur.
    /// </summary>
    public class PlasiyerBll : BaseGenelBll<Plasiyer>, IBaseGenelBll, IBaseCommonBll
    {
        public PlasiyerBll() : base(KartTuru.Plasiyer) { }
        public PlasiyerBll(Control ctrl) : base(ctrl, KartTuru.Plasiyer) { }

        /// <summary>
        /// Tek plasiyer kaydını düzenleme formuna uygun PlasiyerS DTO ile döndürür.
        /// </summary>
        public override BaseEntity Single(Expression<Func<Plasiyer, bool>> filter)
        {
            return BaseSingle(filter, x => new PlasiyerS
            {
                Id = x.Id,
                Kod = x.Kod,
                Adi = x.Adi,
                Soyadi = x.Soyadi,
                Telefon = x.Telefon,
                Email = x.Email,
                Bolge = x.Bolge,
                OzelKod1Id = x.OzelKod1Id,
                OzelKod1Adi = x.OzelKod1 != null ? x.OzelKod1.OzelKodAdi : null,
                OzelKod2Id = x.OzelKod2Id,
                OzelKod2Adi = x.OzelKod2 != null ? x.OzelKod2.OzelKodAdi : null,
                Aciklama = x.Aciklama,
                Durum = x.Durum
            });
        }

        /// <summary>
        /// Plasiyer listesini grid görünümüne uygun PlasiyerL DTO ile döndürür.
        /// Soyad + Ada göre sıralıdır.
        /// </summary>
        public override IEnumerable<BaseEntity> List(Expression<Func<Plasiyer, bool>> filter)
        {
            return BaseList(filter, x => new PlasiyerL
            {
                Id = x.Id,
                Kod = x.Kod,
                Adi = x.Adi,
                Soyadi = x.Soyadi,
                Telefon = x.Telefon,
                Email = x.Email,
                Bolge = x.Bolge,
                OzelKod1Adi = x.OzelKod1 != null ? x.OzelKod1.OzelKodAdi : null,
                OzelKod2Adi = x.OzelKod2 != null ? x.OzelKod2.OzelKodAdi : null,
                Aciklama = x.Aciklama
            }).OrderBy(x => x.Soyadi).ThenBy(x => x.Adi).ToList();
        }
    }
}