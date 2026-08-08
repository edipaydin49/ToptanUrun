// =============================================================================
// DOSYA   : GecikmeAciklamalariDTO.cs
// KATMAN  : ToptanSatisTakip.Model / DTO
// AMAÇ    : Gecikme açıklaması veri transfer nesneleri.
//           GecikmeAciklamalariS → Düzenleme formu için (kullanıcı adı join ile)
//           GecikmeAciklamalariL → Grid listesi için
//           Vadesi geçen ödeme belgelerine eklenen görüşme notlarını taşır.
//           Örnek: "Müşteriyle görüşüldü, hafta sonu ödeme yapacak."
// =============================================================================

using System;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// Gecikme açıklaması düzenleme formu DTO'su.
    /// KullaniciAdi join ile GecikmeAciklamalariBll.Single() tarafından doldurulur.
    /// </summary>
    [NotMapped]
    public class GecikmeAciklamalariS : GecikmeAciklamalari
    {
        /// <summary>Açıklamayı ekleyen kullanıcının adı soyadı — join ile doldurulur.</summary>
        public string KullaniciAdi { get; set; }
    }

    /// <summary>
    /// Gecikme açıklaması grid listesi DTO'su.
    /// Belge detayları (cari, fatura, vade, bekleyen tutar) join ile doldurulur.
    /// Tarihe göre azalan sırada gelir — en son görüşme önce.
    /// </summary>
    public class GecikmeAciklamalariL : BaseEntity
    {
        /// <summary>Bağlı olduğu ödeme belgesi Id'si — EditForm'u açarken kullanılır.</summary>
        public int OdemeBilgileriId { get; set; }

        /// <summary>Görüşmenin yapıldığı tarih ve saat.</summary>
        public DateTime TarihSaat { get; set; }

        /// <summary>Görüşme notu veya ödeme vaadi açıklaması.</summary>
        public string Aciklama { get; set; }

        /// <summary>Görüşmeyi yapan kullanıcının adı soyadı.</summary>
        public string KullaniciAdi { get; set; }

        /// <summary>İlgili müşteri cari adı — fatura üzerinden join.</summary>
        public string CariAdi { get; set; }

        /// <summary>Geciken ödemeye ait fatura numarası.</summary>
        public string FaturaNo { get; set; }

        /// <summary>Ödeme belgesinin vadesi.</summary>
        public DateTime Vade { get; set; }

        /// <summary>Henüz tahsil edilmemiş tutar.</summary>
        public decimal BekleyenTutar { get; set; }
    }
}