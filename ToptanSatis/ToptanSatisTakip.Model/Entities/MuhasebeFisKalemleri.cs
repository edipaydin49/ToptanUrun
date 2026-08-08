using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    /// <summary>
    /// Muhasebe fişi satırı (borç/alacak kalemi).
    /// </summary>
    public class MuhasebeFisKalemleri : BaseHareketEntity
    {
        public long MuhasebeFisiId { get; set; }
        public long HesapPlaniId { get; set; }

        /// <summary>Borç tutarı (0 ise alacak)</summary>
        [Column(TypeName = "money")]
        public decimal BorcTutari { get; set; }

        /// <summary>Alacak tutarı (0 ise borç)</summary>
        [Column(TypeName = "money")]
        public decimal AlacakTutari { get; set; }

        /// <summary>İlgili cari (müşteri/tedarikçi)</summary>
        public long? CariId { get; set; }

        public string Aciklama { get; set; }

        // Navigation
        public MuhasebeFisi MuhasebeFisi { get; set; }
        public HesapPlani HesapPlani { get; set; }
        public Cari Cari { get; set; }
    }
}