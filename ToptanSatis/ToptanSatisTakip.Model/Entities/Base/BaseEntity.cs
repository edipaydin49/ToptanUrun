using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Attributes;
using ToptanSatisTakip.Model.Entities.Base.Interfaces;

namespace ToptanSatisTakip.Model.Entities.Base
{
    /// <summary>
    /// Tüm ana entity'lerin türediği temel sınıf.
    /// Id: manuel atanır (DatabaseGeneratedOption.None).
    /// Kod: max 20 karakter, zorunlu, mükerrer kontrollü.
    /// </summary>
    public class BaseEntity : IBaseEntity, ISenkronizeEdilebilir
    {
        [Column(Order = 0), Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long Id { get; set; }

        [Column(Order = 1), Required, StringLength(40),
         Kod("Kod", "txtKod"),
         ZorunluAlan("Kod", "txtKod")]
        public virtual string Kod { get; set; }

        /// <summary>
        /// Bu kayıt buluttaki merkezi veritabanına aktarıldı mı — SenkronizasyonBll
        /// tarafından kullanılır. Id manuel/tarih-tabanlı atandığından (bkz. Id
        /// yorum satırı) bulut senkronunda aynı Id ile eklenir, çakışma olmaz.
        /// </summary>
        public bool IsSenkronize { get; set; }
    }
}
