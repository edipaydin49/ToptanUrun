using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Attributes;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    public class Cari : BaseEntityDurum
    {
        [Index("IX_Kod", IsUnique = false)]
        public override string Kod { get; set; }

        [Required, StringLength(50), ZorunluAlan("Cari Adı", "txtCariAdi")]
        public string CariAdi { get; set; }

        public CariTuru CariTuru { get; set; } = CariTuru.Musteri;

        [StringLength(14)]
        public string TcKimlikNo { get; set; }

        [StringLength(11)]
        public string VergiNo { get; set; }

        [StringLength(50)]
        public string VergiDairesi { get; set; }

        [StringLength(17)]
        public string Telefon1 { get; set; }

        [StringLength(17)]
        public string Telefon2 { get; set; }

        [StringLength(17)]
        public string Telefon3 { get; set; }

        [StringLength(17)]
        public string Telefon4 { get; set; }

        [StringLength(17)]
        public string Fax { get; set; }

        [StringLength(50)]
        public string Email { get; set; }

        [StringLength(50)]
        public string Web { get; set; }

        [StringLength(255)]
        public string Adres { get; set; }

        [StringLength(50)]
        public string Sehir { get; set; }

        // ── Coğrafi Adres FK'ları (PDF şartnamesi: Cari.IlId / Cari.IlceId) ──

        /// <summary>Bağlı ilin Id'si — CariEditForm'da IlListForm ile seçilir.</summary>
        public long? IlId { get; set; }

        /// <summary>Bağlı ilçenin Id'si — il seçildikten sonra IlceListForm'dan seçilir.</summary>
        public long? IlceId { get; set; }

        [Column(TypeName = "money")]
        public decimal KrediLimiti { get; set; }

        /// <summary>
        /// Açık hesap satışlarda fatura tarihinden kaç gün sonra vade
        /// dolacağı. Satış faturası kesilince (iade hariç) SatisFaturaBll
        /// bu alana göre otomatik bir OdemeBilgileri (Açık Hesap) kaydı
        /// oluşturur — Vadesi Geçen Ödemeler / Gecikme Açıklaması takibi
        /// bu kayıt üzerinden çalışır. 0 = vade takibi yapılmaz.
        /// </summary>
        public int VadeGunSayisi { get; set; }

        [StringLength(32)]
        public string IbanNo { get; set; }

        public long? PlasiyerId { get; set; }
        public long? BolgeId { get; set; }
        public long? OzelKod1Id { get; set; }
        public long? OzelKod2Id { get; set; }

        [StringLength(500)]
        public string Aciklama { get; set; }

        // Navigation — FK
        /// <summary>İl navigation — IlId FK üzerinden.</summary>
        [ForeignKey("IlId")]
        public Il Il { get; set; }

        /// <summary>İlçe navigation — IlceId FK üzerinden.</summary>
        [ForeignKey("IlceId")]
        public Ilce Ilce { get; set; }

        public Plasiyer Plasiyer { get; set; }
        public Bolge Bolge { get; set; }
        public OzelKod OzelKod1 { get; set; }
        public OzelKod OzelKod2 { get; set; }

        // Navigation — Inverse (Bakiye hesaplama için)
        [InverseProperty("Cari")]
        public ICollection<SatisFatura> SatisFaturalari { get; set; }

        [InverseProperty("CariHesap")]
        public ICollection<Makbuz> Makbuzlar { get; set; }

        // GeriOdemeler navigation property geçici olarak kaldırıldı
        // public ICollection<GeriOdemeBilgileri> GeriOdemeler { get; set; }
    }
}