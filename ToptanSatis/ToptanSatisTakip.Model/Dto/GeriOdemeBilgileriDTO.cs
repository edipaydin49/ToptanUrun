// =============================================================================
// DOSYA   : GeriOdemeBilgileriDTO.cs
// KATMAN  : ToptanSatisTakip.Model / DTO
// AMAÇ    : Geri ödeme veri transfer nesnesi.
//           GeriOdemeBilgileriL → Grid düzenleme için (Insert/Update/Delete flag'li)
//           Fazla tahsilat veya iade faturasına bağlı geri ödemeleri gösterir.
//           HesapAdi: Kasa veya banka hesabından biri doldurulur.
// =============================================================================

using System;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base.Interfaces;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// Geri ödeme grid düzenleme DTO'su.
    /// GeriOdemeBilgileriBll.List() tarafından doldurulur.
    /// </summary>
    [NotMapped]
    public class GeriOdemeBilgileriL : GeriOdemeBilgileri, IBaseHareketEntity
    {
        /// <summary>İlgili fatura numarası — join ile doldurulur.</summary>
        public string FaturaNo { get; set; }

        /// <summary>İlgili müşteri cari adı — join ile doldurulur.</summary>
        public string CariAdi { get; set; }

        /// <summary>
        /// Ödemenin yapıldığı hesap adı.
        /// Kasa ise KasaAdi, Banka ise BankaHesap.HesapAdi doldurulur.
        /// </summary>
        public string HesapAdi { get; set; }

        // Grid satır durum flag'leri
        public bool Insert { get; set; }
        public bool Update { get; set; }
        public bool Delete { get; set; }
    }
}