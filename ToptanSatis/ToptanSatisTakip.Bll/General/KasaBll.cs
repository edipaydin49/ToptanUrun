// =============================================================================
// DOSYA   : KasaBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Kasa kartı iş mantığı.
//           Şirkete ait nakit kasaları yönetir.
//           Makbuz formunda nakit tahsilat/ödeme hesabı olarak seçilir.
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
    /// Kasa kartı iş mantığı sınıfı.
    /// Her kasa bir şubeye aittir.
    /// Nakit para hareketleri KasaHareketleriBll üzerinden takip edilir.
    /// </summary>
    public class KasaBll : BaseGenelBll<Kasa>, IBaseCommonBll
    {
        public KasaBll() : base(KartTuru.Kasa) { }
        public KasaBll(Control ctrl) : base(ctrl, KartTuru.Kasa) { }

        /// <summary>
        /// Tek kasa kaydını düzenleme formuna uygun KasaS DTO ile döndürür.
        /// Şube adı ve özel kod adları join ile doldurulur.
        /// </summary>
        public override BaseEntity Single(Expression<Func<Kasa, bool>> filter)
        {
            return BaseSingle(filter, x => new KasaS
            {
                Id = x.Id,
                Kod = x.Kod,
                KasaAdi = x.KasaAdi,
                SubeId = x.SubeId,
                SubeAdi = x.Sube.SubeAdi,
                OzelKod1Id = x.OzelKod1Id,
                OzelKod1Adi = x.OzelKod1 != null ? x.OzelKod1.OzelKodAdi : null,
                OzelKod2Id = x.OzelKod2Id,
                OzelKod2Adi = x.OzelKod2 != null ? x.OzelKod2.OzelKodAdi : null,
                Aciklama = x.Aciklama,
                Durum = x.Durum
            });
        }

        /// <summary>
        /// Kasa listesini grid görünümüne uygun KasaL DTO ile döndürür.
        /// Şubeye ve koda göre sıralıdır.
        /// </summary>
        public override IEnumerable<BaseEntity> List(Expression<Func<Kasa, bool>> filter)
        {
            var list = BaseList(filter, x => new KasaL
            {
                Id = x.Id,
                Kod = x.Kod,
                KasaAdi = x.KasaAdi,
                SubeId = x.SubeId,
                SubeAdi = x.Sube.SubeAdi,
                OzelKod1Adi = x.OzelKod1 != null ? x.OzelKod1.OzelKodAdi : null,
                OzelKod2Adi = x.OzelKod2 != null ? x.OzelKod2.OzelKodAdi : null,
                Aciklama = x.Aciklama
            }).OrderBy(x => x.SubeAdi).ThenBy(x => x.Kod).ToList();

            // Şubeye kilitli kullanıcı, Makbuz'da Kasa hesabı seçerken sadece
            // kendi şubesinin kasasını görmeli — bkz. OturumBilgisi.SubeId,
            // diğer Bll.List() metodlarıyla aynı desen.
            return OturumBilgisi.SubeId.HasValue
                ? list.Where(x => x.SubeId == OturumBilgisi.SubeId.Value).ToList()
                : list;
        }
    }
}