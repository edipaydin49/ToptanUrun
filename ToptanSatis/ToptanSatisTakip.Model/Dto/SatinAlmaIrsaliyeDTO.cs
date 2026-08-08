// =============================================================================
// DOSYA   : SatinAlmaIrsaliyeDTO.cs
// KATMAN  : ToptanSatisTakip.Model / DTO
// AMAÇ    : Satın alma irsaliyesi veri transfer nesneleri.
//           SatinAlmaIrsaliyeS → Düzenleme formu için
//           SatinAlmaIrsaliyeL → Grid listesi için
//           Tedarikçiden gelen malların depoya girişini belgeler.
// =============================================================================

using System;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// Satın alma irsaliyesi düzenleme formu DTO'su.
    /// Tedarikçi ve şube adları join ile doldurulur.
    /// </summary>
    [NotMapped]
    public class SatinAlmaIrsaliyeS : SatinAlmaIrsaliye
    {
        /// <summary>Tedarikçi cari adı — join ile doldurulur.</summary>
        public string CariAdi { get; set; }

        /// <summary>Şube adı — join ile doldurulur.</summary>
        public string SubeAdi { get; set; }
    }

    /// <summary>
    /// Satın alma irsaliyesi grid listesi DTO'su.
    /// Tarihe göre azalan sırada gelir.
    /// </summary>
    public class SatinAlmaIrsaliyeL : BaseEntity
    {
        public DateTime IrsaliyeTarihi { get; set; }
        public string CariAdi { get; set; }
        public long SubeId { get; set; }
        public string SubeAdi { get; set; }
        public IrsaliyeTuru IrsaliyeTuru { get; set; }
        public string Aciklama { get; set; }
    }
}