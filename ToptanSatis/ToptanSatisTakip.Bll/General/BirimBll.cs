// =============================================================================
// DOSYA   : BirimBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Stok birimi kartı iş mantığı.
//           Ürünlerin satış/stok birimlerini yönetir.
//           Toptan satışta kullanılan birimler:
//             - Adet
//             - Paket (12'li → Pijama, 50'li → Tayt)
//             - Çuval (~45 paket → Pijama)
//           Birimler arası dönüşüm için Carpan alanı kullanılır.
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
    /// Stok birimi kartı iş mantığı sınıfı.
    /// BirimTuru enum'u ile hangi birim tipinde olduğu belirlenir.
    /// Örn: 1 Çuval = 45 Paket → Carpan = 45
    /// </summary>
    public class BirimBll : BaseGenelBll<Birim>, IBaseGenelBll, IBaseCommonBll
    {
        public BirimBll() : base(KartTuru.Birim) { }
        public BirimBll(Control ctrl) : base(ctrl, KartTuru.Birim) { }

        /// <summary>
        /// Tek birim kaydını düzenleme formuna uygun BirimS DTO ile döndürür.
        /// </summary>
        public override BaseEntity Single(Expression<Func<Birim, bool>> filter)
        {
            return BaseSingle(filter, x => new BirimS
            {
                Id = x.Id,
                Kod = x.Kod,
                BirimAdi = x.BirimAdi,
                BirimTuru = x.BirimTuru,
                Carpan = x.Carpan,
                Aciklama = x.Aciklama,
                Durum = x.Durum
            });
        }

        /// <summary>
        /// Birim listesini grid görünümüne uygun BirimL DTO ile döndürür.
        /// Stok ve fatura formlarında birim seçimi için kullanılır.
        /// </summary>
        public override IEnumerable<BaseEntity> List(Expression<Func<Birim, bool>> filter)
        {
            return BaseList(filter, x => new BirimL
            {
                Id = x.Id,
                Kod = x.Kod,
                BirimAdi = x.BirimAdi,
                BirimTuru = x.BirimTuru,
                Carpan = x.Carpan,
                Aciklama = x.Aciklama
            }).OrderBy(x => x.Kod).ToList();
        }
    }
}