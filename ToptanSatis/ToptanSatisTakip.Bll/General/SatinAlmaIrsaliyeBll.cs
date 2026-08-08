// =============================================================================
// DOSYA   : SatinAlmaIrsaliyeBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Satın alma irsaliyesi iş mantığı.
//           Tedarikçiden gelen malların depoya girişini belgeler.
//           İrsaliye kaydedilince stok hareketi oluşturulabilir.
// BAĞIMLI : Cari, SatinAlmaSiparis, SatinAlmaFatura, Sube entity'lerine bağlıdır.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Windows.Forms;
using ToptanSatisTakip.Bll.Base;
using ToptanSatisTakip.Bll.Interfaces;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Bll.General
{
    /// <summary>
    /// Satın alma irsaliyesi iş mantığı sınıfı.
    /// </summary>
    public class SatinAlmaIrsaliyeBll : BaseGenelBll<SatinAlmaIrsaliye>, IBaseCommonBll
    {
        public SatinAlmaIrsaliyeBll() : base(KartTuru.SatinAlmaIrsaliyesi) { }
        public SatinAlmaIrsaliyeBll(Control ctrl) : base(ctrl, KartTuru.SatinAlmaIrsaliyesi) { }

        /// <summary>
        /// Şubeye kilitli kullanıcının sadece kendi şubesi adına satın alma
        /// irsaliyesi oluşturabilmesini garanti eder — arayüz kilidine ek
        /// sunucu tarafı kontrolü, bkz. OturumBilgisi.SubeUyumluMu.
        /// </summary>
        public override bool Insert(BaseEntity entity, Expression<Func<SatinAlmaIrsaliye, bool>> filter)
        {
            var irsaliye = (SatinAlmaIrsaliye)entity;
            if (!OturumBilgisi.SubeUyumluMu(irsaliye.SubeId))
            {
                Messages.UyariMesaji("Sadece kendi şubeniz adına kayıt oluşturabilirsiniz.");
                return false;
            }
            return base.Insert(entity, filter);
        }

        /// <summary>
        /// Tek satın alma irsaliyesini düzenleme formuna uygun DTO ile döndürür.
        /// </summary>
        public override BaseEntity Single(Expression<Func<SatinAlmaIrsaliye, bool>> filter)
        {
            return BaseSingle(filter, x => new SatinAlmaIrsaliyeS
            {
                Id = x.Id,
                Kod = x.Kod,
                IrsaliyeTarihi = x.IrsaliyeTarihi,
                CariId = x.CariId,
                CariAdi = x.Cari.CariAdi,
                SatinAlmaSiparisId = x.SatinAlmaSiparisId,
                SatinAlmaFaturaId = x.SatinAlmaFaturaId,
                SubeId = x.SubeId,
                SubeAdi = x.Sube.SubeAdi,
                Aciklama = x.Aciklama
            });
        }

        /// <summary>
        /// Satın alma irsaliye listesini grid görünümüne uygun DTO ile döndürür.
        /// </summary>
        public override IEnumerable<BaseEntity> List(Expression<Func<SatinAlmaIrsaliye, bool>> filter)
        {
            var list = BaseList(filter, x => new SatinAlmaIrsaliyeL
            {
                Id = x.Id,
                Kod = x.Kod,
                IrsaliyeTarihi = x.IrsaliyeTarihi,
                CariAdi = x.Cari.CariAdi,
                SubeId = x.SubeId,
                SubeAdi = x.Sube.SubeAdi,
                Aciklama = x.Aciklama
            }).OrderByDescending(x => x.IrsaliyeTarihi).ToList();

            return OturumBilgisi.SubeId.HasValue
                ? list.Where(x => x.SubeId == OturumBilgisi.SubeId.Value).ToList()
                : list;
        }
    }
}