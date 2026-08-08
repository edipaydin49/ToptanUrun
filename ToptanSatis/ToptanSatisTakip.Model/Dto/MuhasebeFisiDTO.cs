using System;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;
using ToptanSatisTakip.Model.Entities.Base.Interfaces;

namespace ToptanSatisTakip.Model.DTO
{
    [NotMapped]
    public class MuhasebeFisiS : MuhasebeFisi
    {
        public string SubeAdi { get; set; }
        public string KullaniciAdi { get; set; }
    }

    public class MuhasebeFisiL : BaseEntity
    {
        public string FisTuru { get; set; }
        public DateTime FisTarihi { get; set; }
        public string KaynakBelgeNo { get; set; }
        public string Aciklama { get; set; }
        public string SubeAdi { get; set; }
        public string KullaniciAdi { get; set; }
        public decimal ToplamBorc { get; set; }
        public decimal ToplamAlacak { get; set; }
    }

    [NotMapped]
    public class MuhasebeFisKalemleriL : MuhasebeFisKalemleri, IBaseHareketEntity
    {
        public string HesapKodu { get; set; }
        public string HesapAdi { get; set; }
        public string CariAdi { get; set; }
        public bool Insert { get; set; }
        public bool Update { get; set; }
        public bool Delete { get; set; }
    }
}