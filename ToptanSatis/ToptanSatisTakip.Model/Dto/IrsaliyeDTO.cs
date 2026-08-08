using System;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;
using ToptanSatisTakip.Model.Entities.Base.Interfaces;

namespace ToptanSatisTakip.Model.DTO
{
    [NotMapped]
    public class IrsaliyeS : Irsaliye
    {
        public string CariAdi { get; set; }
        public string SubeAdi { get; set; }

        /// <summary>FaturaId dolu ise, bağlı faturanın Kod'u — ekranda "Faturalandı: X" göstermek için.</summary>
        public string FaturaKodu { get; set; }
    }

    public class IrsaliyeL : BaseEntity
    {
        public IrsaliyeTuru IrsaliyeTuru { get; set; }
        public DateTime IrsaliyeTarihi { get; set; }
        public string CariAdi { get; set; }
        public long SubeId { get; set; }
        public string SubeAdi { get; set; }
        public string TeslimAdresi { get; set; }
        public string Aciklama { get; set; }
    }

    [NotMapped]
    public class IrsaliyeKalemleriL : IrsaliyeKalemleri, IBaseHareketEntity
    {
        public string StokAdi { get; set; }
        public string StokKodu { get; set; }
        public string BirimAdi { get; set; }
        public bool Insert { get; set; }
        public bool Update { get; set; }
        public bool Delete { get; set; }
    }
}