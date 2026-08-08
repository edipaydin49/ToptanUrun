using System;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;
using ToptanSatisTakip.Model.Entities.Base.Interfaces;

namespace ToptanSatisTakip.Model.DTO
{
    [NotMapped]
    public class SiparisS : Siparis
    {
        public string CariAdi { get; set; }
        public string PlasiyerAdi { get; set; }
        public string SubeAdi { get; set; }
        public string OzelKod1Adi { get; set; }
        public string OzelKod2Adi { get; set; }
    }

    public class SiparisL : BaseEntity
    {
        public DateTime SiparisTarihi { get; set; }
        public DateTime? TeslimTarihi { get; set; }
        public string CariAdi { get; set; }
        public string PlasiyerAdi { get; set; }
        public long SubeId { get; set; }
        public string SubeAdi { get; set; }
        public SiparisDurumu SiparisDurumu { get; set; }
        public decimal GenelToplam { get; set; }
        public string Aciklama { get; set; }
    }

    [NotMapped]
    public class SiparisKalemleriL : SiparisKalemleri, IBaseHareketEntity
    {
        public string StokAdi { get; set; }
        public string StokKodu { get; set; }
        public string BirimAdi { get; set; }
        public bool Insert { get; set; }
        public bool Update { get; set; }
        public bool Delete { get; set; }
    }
}