using System;
using System.ComponentModel.DataAnnotations;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    /// <summary>
    /// Bir belgeye (Fatura, İrsaliye, Makbuz vb.) eklenen dosya/fotoğraf kaydı.
    /// Dosyanın kendisi diskte (Application.StartupPath\Ekler) DosyaYolu adıyla
    /// (Guid tabanlı, çakışmasız) saklanır — bu tablo sadece meta veriyi tutar.
    /// KaynakTuru + KaynakId, hangi belgeye ait olduğunu belirler (polimorfik
    /// ilişki — MuhasebeFisi.KaynakBelgeId ile aynı desen).
    /// </summary>
    public class BelgeEki : BaseHareketEntity
    {
        public KartTuru KaynakTuru { get; set; }
        public long KaynakId { get; set; }

        [StringLength(255)]
        public string DosyaAdi { get; set; }

        [StringLength(255)]
        public string DosyaYolu { get; set; }

        public DateTime YuklemeTarihi { get; set; }
        public long KullaniciId { get; set; }

        // Navigation
        public Kullanici Kullanici { get; set; }
    }
}
