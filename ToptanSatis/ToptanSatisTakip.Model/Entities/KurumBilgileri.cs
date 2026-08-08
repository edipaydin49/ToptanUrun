using System.ComponentModel.DataAnnotations;
using ToptanSatisTakip.Model.Attributes;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    /// <summary>
    /// Firma/kurum bilgileri. Fatura başlığı, adres vb.
    /// Il/Ilce referansı kaldırıldı, string olarak tutulur.
    /// </summary>
    public class KurumBilgileri : BaseEntity
    {
        [Required, StringLength(50), ZorunluAlan("Kurum Adı", "txtKurumAdi")]
        public string KurumAdi { get; set; }

        [StringLength(20)]
        public string VergiNo { get; set; }

        [StringLength(50)]
        public string VergiDairesi { get; set; }

        [StringLength(255)]
        public string Adres { get; set; }

        [StringLength(50)]
        public string Sehir { get; set; }

        [StringLength(17)]
        public string Telefon { get; set; }

        [StringLength(17)]
        public string Fax { get; set; }

        [StringLength(50)]
        public string Email { get; set; }

        [StringLength(50)]
        public string Web { get; set; }
    }
}
