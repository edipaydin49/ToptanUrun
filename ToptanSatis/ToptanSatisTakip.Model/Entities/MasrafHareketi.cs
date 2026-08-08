using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Attributes;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    /// <summary>
    /// Masraf Merkezi harcama girişi — MakbuzEditForm ile birebir aynı desen
    /// (Hesap Türü Kasa/Banka seçimine göre txtHesap dinamik olarak Kasa veya
    /// BankaHesap seçtirir). MasrafTuru.Maas seçilince PlasiyerId zorunlu
    /// olur (bkz. MasrafHareketiEditForm.PlasiyerGerekliMi) — hangi personel
    /// için maaş gideri girildiğini işaretler.
    /// </summary>
    public class MasrafHareketi : BaseEntity
    {
        [Index("IX_Kod", IsUnique = false),
         Kod("Masraf No", "txtMasrafNo"),
         ZorunluAlan("Masraf No", "txtMasrafNo")]
        public override string Kod { get; set; }

        [Column(TypeName = "date")]
        public DateTime Tarih { get; set; }

        [ZorunluAlan("Masraf Merkezi", "txtMasrafMerkezi")]
        public long MasrafMerkeziId { get; set; }

        public MasrafTuru MasrafTuru { get; set; } = MasrafTuru.Diger;

        /// <summary>Yalnızca MasrafTuru.Maas iken doludur — hangi personelin maaş gideri.</summary>
        public long? PlasiyerId { get; set; }

        public MakbuzHesapTuru HesapTuru { get; set; } = MakbuzHesapTuru.Kasa;

        public long? BankaHesapId { get; set; }
        public long? KasaId { get; set; }

        [Column(TypeName = "money")]
        public decimal Tutar { get; set; }

        public long SubeId { get; set; }

        [StringLength(500)]
        public string Aciklama { get; set; }

        // Navigation
        public MasrafMerkezi MasrafMerkezi { get; set; }
        public Plasiyer Plasiyer { get; set; }
        public BankaHesap BankaHesap { get; set; }
        public Kasa Kasa { get; set; }
        public Sube Sube { get; set; }
    }
}
