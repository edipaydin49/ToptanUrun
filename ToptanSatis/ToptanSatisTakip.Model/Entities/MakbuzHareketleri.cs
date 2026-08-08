using System;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    /// <summary>
    /// Ödeme belgesi üzerinde yapılan işlem adımları.
    /// EskiSube/YeniSube: belgenin hangi şubeden hangi şubeye gittiğini takip eder.
    /// </summary>
    public class MakbuzHareketleri : BaseHareketEntity
    {
        public long MakbuzId { get; set; }
        public int OdemeBilgileriId { get; set; }

        [Column(TypeName = "money")]
        public decimal IslemOncesiTutar { get; set; }

        [Column(TypeName = "money")]
        public decimal IslemTutari { get; set; }

        public BelgeDurumu BelgeDurumu { get; set; }
        public long KullaniciId { get; set; }

        /// <summary>İşlem öncesi belgenin bulunduğu şube</summary>
        public long EskiSubeId { get; set; }

        /// <summary>İşlem sonrası belgenin gittiği şube (ciro/transfer durumunda)</summary>
        public long? YeniSubeId { get; set; }

        // Navigation
        public Makbuz Makbuz { get; set; }
        public OdemeBilgileri OdemeBilgileri { get; set; }
        public Kullanici Kullanici { get; set; }
        public Sube EskiSube { get; set; }
        public Sube YeniSube { get; set; }
    }
}