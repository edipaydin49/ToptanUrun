// =============================================================================
// DOSYA   : IndirimTuruBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : İndirim türü kartı iş mantığı.
//           İndirim tiplerini tanımlar. Örn: Sezon İndirimi, Toplu Alım İndirimi
//           İndirim kartı bu türe bağlıdır.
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
    /// İndirim türü kartı iş mantığı sınıfı.
    /// </summary>
    public class IndirimTuruBll : BaseGenelBll<IndirimTuru>, IBaseGenelBll, IBaseCommonBll
    {
        public IndirimTuruBll() : base(KartTuru.IndirimTuru) { }
        public IndirimTuruBll(Control ctrl) : base(ctrl, KartTuru.IndirimTuru) { }

        /// <summary>
        /// Tek indirim türü kaydını düzenleme formuna uygun IndirimTuruS DTO ile döndürür.
        /// </summary>
        public override BaseEntity Single(Expression<Func<IndirimTuru, bool>> filter)
        {
            return BaseSingle(filter, x => new IndirimTuruS
            {
                Id = x.Id,
                Kod = x.Kod,
                IndirimTuruAdi = x.IndirimTuruAdi,
                Aciklama = x.Aciklama,
                Durum = x.Durum
            });
        }

        /// <summary>
        /// İndirim türü listesini grid görünümüne uygun IndirimTuruL DTO ile döndürür.
        /// NOT: Daha önce bu override yoktu — BolgeBll'deki ile aynı hata:
        /// BaseGenelBll'in varsayılan List() metodu ham IndirimTuru entity'sini
        /// döndürüyordu; IndirimEditForm.SecimYap() seçilen satırı
        /// "as IndirimTuruL" ile cast ettiği için (IndirimTuru, IndirimTuruL'den
        /// türemediğinden) bu cast her zaman null dönüyor ve seçilen indirim
        /// türü forma yazılmıyordu.
        /// </summary>
        public override IEnumerable<BaseEntity> List(Expression<Func<IndirimTuru, bool>> filter)
        {
            return BaseList(filter, x => new IndirimTuruL
            {
                Id = x.Id,
                Kod = x.Kod,
                IndirimTuruAdi = x.IndirimTuruAdi,
                Aciklama = x.Aciklama
            }).OrderBy(x => x.IndirimTuruAdi).ToList();
        }
    }
}