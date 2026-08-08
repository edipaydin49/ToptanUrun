// =============================================================================
// DOSYA   : SatisFatura.cs
// KATMAN  : ToptanSatisTakip.Model / Entities
// AMAÇ    : Satış faturası ana kartı.
//           Müşterilere kesilen satış ve iade faturalarını tutar.
//           Iptal = true yapılınca fatura geçersiz sayılır, silinemez.
//           OdemeBilgileri ve FaturaKalemleri bu kartla ilişkilidir.
// =============================================================================

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Attributes;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    public class SatisFatura : BaseEntity
    {
        [Index("IX_Kod", IsUnique = false),
         Kod("Fatura No", "txtFaturaNo"),
         ZorunluAlan("Fatura No", "txtFaturaNo")]
        public override string Kod { get; set; }

        /// <summary>Satış faturası veya satış iade faturası.</summary>
        public FaturaTuru FaturaTuru { get; set; } = FaturaTuru.SatisFaturasi;

        [Column(TypeName = "date")]
        public DateTime FaturaTarihi { get; set; }

        [ZorunluAlan("Cari", "txtCari")]
        public long CariId { get; set; }

        /// <summary>Kaynaklandığı sipariş (opsiyonel — direkt fatura kesilebilir).</summary>
        public long? SiparisId { get; set; }
        public long? PlasiyerId { get; set; }

        [ZorunluAlan("Şube", "txtSube")]
        public long SubeId { get; set; }

        /// <summary>Fatura üzerinde görünecek teslimat adresi.</summary>
        [StringLength(255)]
        public string FaturaAdres { get; set; }

        [Column(TypeName = "money")]
        public decimal AraToplam { get; set; }

        [Column(TypeName = "money")]
        public decimal IndirimTutari { get; set; }

        [Column(TypeName = "money")]
        public decimal KdvHaricTutar { get; set; }

        [Column(TypeName = "money")]
        public decimal KdvTutari { get; set; }

        [Column(TypeName = "money")]
        public decimal GenelToplam { get; set; }

        public KdvSekli KdvSekli { get; set; } = KdvSekli.Haric;

        /// <summary>İptal durumu. true = iptal edildi, fatura geçersiz.</summary>
        public bool Iptal { get; set; }

        /// <summary>
        /// İptal tarihi.
        /// Iptal = true ise bu tarih doldurulur.
        /// Raporlarda iptal edilen faturaların takibi için kullanılır.
        /// </summary>
        [Column(TypeName = "date")]
        public DateTime? IptalTarihi { get; set; }

        [StringLength(500)]
        public string Aciklama { get; set; }

        public long? OzelKod1Id { get; set; }
        public long? OzelKod2Id { get; set; }

        // Navigation
        public Cari Cari { get; set; }
        public Siparis Siparis { get; set; }
        public Plasiyer Plasiyer { get; set; }
        public Sube Sube { get; set; }
        public OzelKod OzelKod1 { get; set; }
        public OzelKod OzelKod2 { get; set; }

        [InverseProperty("Fatura")]
        public ICollection<SatisFaturaKalemleri> FaturaKalemleri { get; set; }

        [InverseProperty("Fatura")]
        public ICollection<OdemeBilgileri> OdemeBilgileri { get; set; }
    }
}