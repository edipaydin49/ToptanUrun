using System;
using System.ComponentModel.DataAnnotations;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    /// <summary>
    /// İşlem denetim izi (audit log) satırı — BaseBll.BaseInsert/BaseUpdate/
    /// BaseDelete tarafından, kayıt başarıyla kaydedildikten SONRA en iyi çaba
    /// (best-effort) ile yazılır. Bu yazma asla ana işlemi engellemez — hata
    /// olursa sessizce yutulur (bkz. BaseBll.IslemGunluguKaydet).
    /// Update'te her değişen alan için ayrı bir satır oluşur; Insert/Delete'te
    /// tek bir satır (Alan boş) oluşur.
    /// </summary>
    public class IslemGunlugu : BaseHareketEntity
    {
        [StringLength(100)]
        public string Tablo { get; set; }

        public long KayitId { get; set; }
        public IslemTuru IslemTuru { get; set; }

        /// <summary>Değişen alan adı — Insert/Delete'te boş kalır.</summary>
        [StringLength(100)]
        public string Alan { get; set; }

        [StringLength(500)]
        public string EskiDeger { get; set; }

        [StringLength(500)]
        public string YeniDeger { get; set; }

        public DateTime Tarih { get; set; }
        public long KullaniciId { get; set; }

        // Navigation
        public Kullanici Kullanici { get; set; }
    }
}
