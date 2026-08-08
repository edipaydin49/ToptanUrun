using System;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;
using ToptanSatisTakip.Model.Entities.Base.Interfaces;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// Fiyat listesi düzenleme formu DTO'su.
    /// Cari adı join ile FiyatListesiBll.Single() tarafından doldurulur.
    /// </summary>
    [NotMapped]
    public class FiyatListesiS : FiyatListesi
    {
        public string CariAdi { get; set; }
    }

    /// <summary>
    /// Fiyat listesi grid listesi DTO'su.
    /// </summary>
    public class FiyatListesiL : BaseEntity
    {
        public string Kod { get; set; }
        public string Ad { get; set; }
        public long? CariId { get; set; }
        public string CariAdi { get; set; }
        public DateTime BaslangicTarihi { get; set; }
        public DateTime? BitisTarihi { get; set; }
        public string Aciklama { get; set; }
        public bool Durum { get; set; }
    }

    /// <summary>
    /// Fiyat listesi kalemi grid düzenleme DTO'su.
    /// FiyatListesiEditForm üzerindeki kalem tablosunda kullanılır.
    /// </summary>
    [NotMapped]
    public class FiyatListesiKalemleriS : FiyatListesiKalemleri, IBaseHareketEntity
    {
        /// <summary>Stok adı — join ile doldurulur.</summary>
        public string StokAdi { get; set; }

        /// <summary>Stok kodu — join ile doldurulur.</summary>
        public string StokKodu { get; set; }

        /// <summary>Birim adı — join ile doldurulur.</summary>
        public string BirimAdi { get; set; }

        // Grid satır durum flag'leri
        public bool Insert { get; set; }
        public bool Update { get; set; }
        public bool Delete { get; set; }
    }
}
