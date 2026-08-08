using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Attributes;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    /// <summary>
    /// Stok birimi tanım kartı.
    /// Adet, 12'li Paket (Pijama), 50'li Paket (Tayt), Çuval vb.
    /// </summary>
    public class Birim : BaseEntityDurum
    {
        [Index("IX_Kod", IsUnique = true)]
        public override string Kod { get; set; }

        [Required, StringLength(50), ZorunluAlan("Birim Adı", "txtBirimAdi")]
        public string BirimAdi { get; set; }

        public BirimTuru BirimTuru { get; set; } = BirimTuru.Adet;

        /// <summary>
        /// Çarpan: 1 Çuval = 45 Paket gibi dönüşüm için
        /// </summary>
        public decimal Carpan { get; set; } = 1;

        [StringLength(500)]
        public string Aciklama { get; set; }
    }
}
