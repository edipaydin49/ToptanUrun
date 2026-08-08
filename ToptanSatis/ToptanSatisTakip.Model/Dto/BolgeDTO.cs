// =============================================================================
// DOSYA   : BolgeDTO.cs
// KATMAN  : ToptanSatisTakip.Model / DTO
// AMAÇ    : Bölge kartı veri transfer nesneleri.
//           BolgeS → Düzenleme formu için
//           BolgeL → Grid listesi için
// NOT     : Basit bir kart olduğundan az alan içerir.
//           Cari ve plasiyer kartlarında bölge seçimi için kullanılır.
// =============================================================================

using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// Bölge düzenleme formu DTO'su.
    /// BaseEntityDurum türevi olduğundan Durum alanı otomatik gelir.
    /// </summary>
    [NotMapped]
    public class BolgeS : Bolge { }

    /// <summary>
    /// Bölge grid listesi DTO'su.
    /// Satış raporlarında bölge bazlı filtreleme için kullanılır.
    /// </summary>
    public class BolgeL : BaseEntity
    {
        public string BolgeAdi { get; set; }
        public string Aciklama { get; set; }
    }
}