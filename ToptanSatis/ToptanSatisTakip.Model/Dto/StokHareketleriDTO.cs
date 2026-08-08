using System;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base.Interfaces;

namespace ToptanSatisTakip.Model.DTO
{
    [NotMapped]
    public class StokHareketleriL : StokHareketleri, IBaseHareketEntity
    {
        public string StokAdi { get; set; }
        public string StokKodu { get; set; }
        public string SubeAdi { get; set; }
        public string DepoAdi { get; set; }
        public string BirimAdi { get; set; }
        public string HareketTuruAdi { get; set; }
        public string KaynakBelgeNo { get; set; }
        public string KullaniciAdi { get; set; }
        public bool Insert { get; set; }
        public bool Update { get; set; }
        public bool Delete { get; set; }
    }
}