// =============================================================================
// DOSYA   : FiyatListesi.cs
// KATMAN  : ToptanSatisTakip.Model / Entities
// AMAÇ    : Kademeli (miktar bazlı) ve isteğe bağlı cari bazlı fiyat listesi
//           başlığı. CariId null ise liste tüm carilere açık "genel liste"
//           olarak değerlendirilir; dolu ise sadece o cariye özeldir.
// =============================================================================

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Attributes;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    public class FiyatListesi : BaseEntityDurum
    {
        [Index("IX_Kod", IsUnique = true)]
        public override string Kod { get; set; }

        [Required, StringLength(150), ZorunluAlan("Fiyat Listesi Adı", "txtAd")]
        public string Ad { get; set; }

        /// <summary>Null = genel liste (tüm cariler). Dolu ise sadece bu cariye özel liste.</summary>
        public long? CariId { get; set; }

        [Column(TypeName = "date")]
        public DateTime BaslangicTarihi { get; set; }

        [Column(TypeName = "date")]
        public DateTime? BitisTarihi { get; set; }

        [StringLength(500)]
        public string Aciklama { get; set; }

        // Navigation
        public Cari Cari { get; set; }

        [InverseProperty("FiyatListesi")]
        public ICollection<FiyatListesiKalemleri> FiyatListesiKalemleri { get; set; }
    }
}
