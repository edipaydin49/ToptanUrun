using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Entities;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// Masraf merkezi düzenleme formu DTO'su.
    /// Üst masraf merkezi adı join ile MasrafMerkeziBll.Single() tarafından doldurulur.
    /// </summary>
    [NotMapped]
    public class MasrafMerkeziS : MasrafMerkezi
    {
        public string UstMasrafMerkeziAdi { get; set; }
    }

    /// <summary>
    /// Masraf merkezi listesi formu DTO'su.
    /// </summary>
    public class MasrafMerkeziL : Entities.Base.BaseEntity
    {
        public string MasrafMerkeziAdi { get; set; }
        public long? UstMasrafMerkeziId { get; set; }
        public string UstMasrafMerkeziAdi { get; set; }
        public string Aciklama { get; set; }
        public bool Durum { get; set; }
    }
}
