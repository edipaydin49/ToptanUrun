// =============================================================================
// DOSYA   : BankaBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Banka kartı iş mantığı.
//           Bankaları listeleme, ekleme, güncelleme ve silme işlemlerini yönetir.
//           BankaSube kartı bu sınıfa bağımlıdır.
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
    /// Banka kartı iş mantığı sınıfı.
    /// BaseGenelBll üzerinden CRUD operasyonlarını gerçekleştirir.
    /// Single: düzenleme formuna; List: grid listesine veri sağlar.
    /// </summary>
    public class BankaBll : BaseGenelBll<Banka>, IBaseGenelBll, IBaseCommonBll
    {
        // Parametre almayan constructor — API katmanı için (UI bağımlılığı yok)
        public BankaBll() : base(KartTuru.Banka) { }

        // Control alan constructor — WinForms validation için
        public BankaBll(Control ctrl) : base(ctrl, KartTuru.Banka) { }

        /// <summary>
        /// Tek banka kaydını düzenleme formuna uygun BankaS (Single) DTO ile döndürür.
        /// OzelKod alanları join ile doldurulur.
        /// </summary>
        public override BaseEntity Single(Expression<Func<Banka, bool>> filter)
        {
            return BaseSingle(filter, x => new BankaS
            {
                Id = x.Id,
                Kod = x.Kod,
                BankaAdi = x.BankaAdi,
                OzelKod1Id = x.OzelKod1Id,
                OzelKod1Adi = x.OzelKod1 != null ? x.OzelKod1.OzelKodAdi : null,
                OzelKod2Id = x.OzelKod2Id,
                OzelKod2Adi = x.OzelKod2 != null ? x.OzelKod2.OzelKodAdi : null,
                Aciklama = x.Aciklama,
                Durum = x.Durum
            });
        }

        /// <summary>
        /// Banka listesini grid görünümüne uygun BankaL (List) DTO ile döndürür.
        /// Kod'a göre sıralıdır.
        /// </summary>
        public override IEnumerable<BaseEntity> List(Expression<Func<Banka, bool>> filter)
        {
            return BaseList(filter, x => new BankaL
            {
                Id = x.Id,
                Kod = x.Kod,
                BankaAdi = x.BankaAdi,
                OzelKod1Adi = x.OzelKod1 != null ? x.OzelKod1.OzelKodAdi : null,
                OzelKod2Adi = x.OzelKod2 != null ? x.OzelKod2.OzelKodAdi : null,
                Aciklama = x.Aciklama
            }).OrderBy(x => x.Kod).ToList();
        }
    }
}