using System;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.DTO
{
    [NotMapped]
    public class MasrafHareketiS : MasrafHareketi
    {
        public string MasrafMerkeziAdi { get; set; }
        public string PlasiyerAdi { get; set; }
        public string HesapAdi { get; set; }
        public string SubeAdi { get; set; }
    }

    public class MasrafHareketiL : BaseEntity
    {
        public DateTime Tarih { get; set; }
        public string MasrafMerkeziAdi { get; set; }
        public MasrafTuru MasrafTuru { get; set; }
        public string PlasiyerAdi { get; set; }
        public MakbuzHesapTuru HesapTuru { get; set; }
        public string HesapAdi { get; set; }
        public decimal Tutar { get; set; }
        public long SubeId { get; set; }
        public string SubeAdi { get; set; }
        public string Aciklama { get; set; }
    }
}
