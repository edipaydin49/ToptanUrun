// =============================================================================
// DOSYA   : BankaSubeBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Banka şubesi kartı iş mantığı.
//           BankaBll'e bağımlıdır; her şube mutlaka bir bankaya ait olmalıdır.
//           BankaHesap kartı bu sınıfa bağımlıdır.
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
    /// Banka şubesi kartı iş mantığı sınıfı.
    /// Banka seçildikten sonra o bankaya ait şubeleri filtreler.
    /// </summary>
    public class BankaSubeBll : BaseGenelBll<BankaSube>, IBaseGenelBll, IBaseCommonBll
    {
        public BankaSubeBll() : base(KartTuru.BankaSube) { }
        public BankaSubeBll(Control ctrl) : base(ctrl, KartTuru.BankaSube) { }

        /// <summary>
        /// Tek şube kaydını düzenleme formuna uygun BankaSubeS DTO ile döndürür.
        /// Banka adı join ile doldurulur.
        /// </summary>
        public override BaseEntity Single(Expression<Func<BankaSube, bool>> filter)
        {
            return BaseSingle(filter, x => new BankaSubeS
            {
                Id = x.Id,
                Kod = x.Kod,
                SubeAdi = x.SubeAdi,
                BankaId = x.BankaId,
                BankaAdi = x.Banka.BankaAdi,
                Aciklama = x.Aciklama,
                Durum = x.Durum
            });
        }

        /// <summary>
        /// Şube listesini grid görünümüne uygun BankaSubeL DTO ile döndürür.
        /// Banka adına göre sıralıdır.
        /// </summary>
        public override IEnumerable<BaseEntity> List(Expression<Func<BankaSube, bool>> filter)
        {
            return BaseList(filter, x => new BankaSubeL
            {
                Id = x.Id,
                Kod = x.Kod,
                SubeAdi = x.SubeAdi,
                BankaAdi = x.Banka.BankaAdi,
                Aciklama = x.Aciklama
            }).OrderBy(x => x.BankaAdi).ThenBy(x => x.Kod).ToList();
        }
    }
}