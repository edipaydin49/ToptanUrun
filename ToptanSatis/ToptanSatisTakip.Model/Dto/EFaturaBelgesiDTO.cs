using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base.Interfaces;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// e-Belge grid listesi DTO'su. Fatura no/cari adı join ile doldurulur.
    /// </summary>
    [NotMapped]
    public class EFaturaBelgesiL : EFaturaBelgesi, IBaseHareketEntity
    {
        public string FaturaNo { get; set; }
        public string CariAdi { get; set; }
        public string SubeAdi { get; set; }

        // Grid satır durum flag'leri — bu ekran salt okunur, kullanılmaz.
        public bool Insert { get; set; }
        public bool Update { get; set; }
        public bool Delete { get; set; }
    }
}
