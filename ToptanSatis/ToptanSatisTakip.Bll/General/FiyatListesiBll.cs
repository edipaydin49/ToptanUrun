// =============================================================================
// DOSYA   : FiyatListesiBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Fiyat listesi kartı iş mantığı.
//           Cari adı join ile doldurulur (CariId null ise genel liste).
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
    /// Fiyat listesi kartı iş mantığı sınıfı.
    /// </summary>
    public class FiyatListesiBll : BaseGenelBll<FiyatListesi>, IBaseGenelBll, IBaseCommonBll
    {
        public FiyatListesiBll() : base(KartTuru.FiyatListesi) { }
        public FiyatListesiBll(Control ctrl) : base(ctrl, KartTuru.FiyatListesi) { }

        /// <summary>
        /// Tek fiyat listesi kaydını düzenleme formuna uygun FiyatListesiS
        /// DTO ile döndürür. Cari adı join ile doldurulur.
        /// </summary>
        public override BaseEntity Single(Expression<Func<FiyatListesi, bool>> filter)
        {
            return BaseSingle(filter, x => new FiyatListesiS
            {
                Id = x.Id,
                Kod = x.Kod,
                Ad = x.Ad,
                CariId = x.CariId,
                CariAdi = x.Cari != null ? x.Cari.CariAdi : null,
                BaslangicTarihi = x.BaslangicTarihi,
                BitisTarihi = x.BitisTarihi,
                Aciklama = x.Aciklama,
                Durum = x.Durum
            });
        }

        /// <summary>
        /// Fiyat listesi grid listesini FiyatListesiL DTO ile döndürür.
        /// Koda göre sıralıdır.
        /// </summary>
        public override IEnumerable<BaseEntity> List(Expression<Func<FiyatListesi, bool>> filter)
        {
            return BaseList(filter, x => new FiyatListesiL
            {
                Id = x.Id,
                Kod = x.Kod,
                Ad = x.Ad,
                CariId = x.CariId,
                CariAdi = x.Cari != null ? x.Cari.CariAdi : null,
                BaslangicTarihi = x.BaslangicTarihi,
                BitisTarihi = x.BitisTarihi,
                Aciklama = x.Aciklama,
                Durum = x.Durum
            }).OrderBy(x => x.Kod).ToList();
        }
    }
}
