using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Attributes;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    /// <summary>
    /// Muhasebe hesap planı kartı.
    /// 
    /// TOPTAN SATIŞ İÇİN TEMEL HESAPLAR:
    /// 100 - Kasa
    /// 102 - Bankalar
    /// 120 - Alıcılar (Müşteri Cari)
    /// 320 - Satıcılar (Tedarikçi Cari)
    /// 153 - Ticari Mallar (Stok)
    /// 600 - Yurt İçi Satışlar (Satış Faturası)
    /// 610 - Satıştan İadeler
    /// 611 - Satış İskontoları
    /// 620 - Satılan Ticari Malların Maliyeti
    /// 391 - Hesaplanan KDV
    /// 191 - İndirilecek KDV
    /// 
    /// Her fatura kesildiğinde otomatik muhasebe fişi oluşturulur.
    /// </summary>
    public class HesapPlani : BaseEntityDurum
    {
        [Index("IX_Kod", IsUnique = true)]
        public override string Kod { get; set; }

        [Required, StringLength(100), ZorunluAlan("Hesap Adı", "txtHesapAdi")]
        public string HesapAdi { get; set; }

        /// <summary>
        /// Hesap tipi:
        /// A = Aktif  (Kasa, Banka, Stok, Alıcılar)
        /// P = Pasif  (Satıcılar, KDV)
        /// G = Gelir  (Satışlar)
        /// G = Gider  (STMM, İskonto)
        /// </summary>
        [Required, StringLength(1)]
        public string HesapTipi { get; set; }

        /// <summary>Ana hesap mı, alt hesap mı?</summary>
        public long? UstHesapId { get; set; }

        [StringLength(500)]
        public string Aciklama { get; set; }

        // Navigation
        public HesapPlani UstHesap { get; set; }

        [InverseProperty("UstHesap")]
        public ICollection<HesapPlani> AltHesaplar { get; set; }
    }
}