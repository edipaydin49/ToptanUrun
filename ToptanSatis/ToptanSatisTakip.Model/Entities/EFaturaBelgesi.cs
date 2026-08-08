// =============================================================================
// DOSYA   : EFaturaBelgesi.cs
// KATMAN  : ToptanSatisTakip.Model / Entities
// AMAÇ    : Bir satış faturasının e-Fatura/e-Arşiv/e-İrsaliye gönderim
//           takibini tutar. Gerçek GİB entegrasyonu tamamlanana kadar
//           IEFaturaEntegrasyonServisi stub implementasyonu her gönderimi
//           Hata durumunda bırakır — bu tablo o denemelerin geçmişini
//           tutar, entegrasyon tamamlanınca aynı akış gerçek sonuçları
//           kaydetmeye devam eder.
// =============================================================================

using System;
using System.ComponentModel.DataAnnotations;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    public class EFaturaBelgesi : BaseHareketEntity
    {
        /// <summary>Bağlı olduğu satış faturası Id'si.</summary>
        public long FaturaId { get; set; }

        public EFaturaBelgeTuru BelgeTuru { get; set; }
        public EFaturaDurumu Durum { get; set; } = EFaturaDurumu.Taslak;

        /// <summary>GİB tarafından atanan evrensel benzersiz kimlik (UUID).</summary>
        [StringLength(50)]
        public string Uuid { get; set; }

        /// <summary>Elektronik Ticari Tebligat Numarası veya entegratör referans no.</summary>
        [StringLength(50)]
        public string EttnNo { get; set; }

        public DateTime? GonderimTarihi { get; set; }

        [StringLength(500)]
        public string HataMesaji { get; set; }

        // Navigation
        public SatisFatura Fatura { get; set; }
    }
}
