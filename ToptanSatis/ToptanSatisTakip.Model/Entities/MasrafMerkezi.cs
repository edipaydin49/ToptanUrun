using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Attributes;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    /// <summary>
    /// Masraf merkezi kartı. Giderleri bölüme/departmana göre takip eder
    /// (ör. "Satış", "Depo", "Yönetim"). Hesap planı gibi hiyerarşiktir —
    /// bir masraf merkezinin alt masraf merkezleri olabilir.
    /// </summary>
    public class MasrafMerkezi : BaseEntityDurum
    {
        [Index("IX_Kod", IsUnique = true)]
        public override string Kod { get; set; }

        [Required, StringLength(100), ZorunluAlan("Masraf Merkezi Adı", "txtMasrafMerkeziAdi")]
        public string MasrafMerkeziAdi { get; set; }

        /// <summary>Ana masraf merkezi mi, alt masraf merkezi mi?</summary>
        public long? UstMasrafMerkeziId { get; set; }

        [StringLength(500)]
        public string Aciklama { get; set; }

        // Navigation
        public MasrafMerkezi UstMasrafMerkezi { get; set; }

        [InverseProperty("UstMasrafMerkezi")]
        public ICollection<MasrafMerkezi> AltMasrafMerkezleri { get; set; }
    }
}
