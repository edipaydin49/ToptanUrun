using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Attributes;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    public class Depo : BaseEntityDurum
    {
        [Index("IX_Kod", IsUnique = true)]
        public override string Kod { get; set; }

        [Required, StringLength(50), ZorunluAlan("Depo Adı", "txtDepoAdi")]
        public string DepoAdi { get; set; }

        [ZorunluAlan("Şube", "txtSubeAdi")]
        public long SubeId { get; set; }

        [StringLength(500)]
        public string Aciklama { get; set; }

        /// <summary>
        /// Depo konumu (harita üzerinden seçilir) — PİLOT özellik, önce Depo'da
        /// deneniyor, olumlu sonuç alınırsa Cari/Sube kartlarına da uygulanacak.
        /// double kullanıldı (decimal yerine) — EF6'da decimal alanlar için
        /// precision/scale annotation'ı gerekirken (ör. HasPrecision Fluent API),
        /// double SQL 'float' tipine sorunsuz eşleniyor ve GPS koordinatı için
        /// (6-7 ondalık basamak) fazlasıyla yeterli hassasiyet sağlıyor.
        /// </summary>
        public double? Enlem { get; set; }
        public double? Boylam { get; set; }

        public Sube Sube { get; set; }
    }
}