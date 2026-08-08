// =============================================================================
// DOSYA   : DokumParametleri.cs
// KATMAN  : ToptanSatisTakip.Model / Entities
// AMAÇ    : Tablo yazdırma parametrelerini tutan geçici entity.
//           TabloDokumParametreleri formundan kullanıcı seçimlerini taşır.
//           Veritabanına kaydedilmez — sadece TablePrintingFunctions'a iletilir.
// =============================================================================

using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities.Base.Interfaces;

namespace ToptanSatisTakip.Model.Entities
{
    /// <summary>
    /// Tablo yazdırma seçeneklerini tutan geçici parametre sınıfı.
    /// TabloDokumParametreleri formu kapanınca bu nesne dolu döner.
    /// </summary>
    public class DokumParametleri : IBaseEntity
    {
        /// <summary>Raporun başlık metni — sayfanın üst kısmında gösterilir.</summary>
        public string RaporBaslik { get; set; }

        /// <summary>Başlık satırı eklensin mi?</summary>
        public EvetHayir BaslikEkle { get; set; }

        /// <summary>Raporu kağıda sığdırma yöntemi.</summary>
        public RaporuKagidaSigdirmaTuru RaporuKagidaSigdir { get; set; }

        /// <summary>Yazdırma yönü: Dikey, Yatay veya Otomatik.</summary>
        public YazdirmaYonu YazdirmaYonu { get; set; }

        /// <summary>Yatay çizgiler gösterilsin mi?</summary>
        public EvetHayir YatayCizgileriGoster { get; set; }

        /// <summary>Dikey çizgiler gösterilsin mi?</summary>
        public EvetHayir DikeyCizgileriGoster { get; set; }

        /// <summary>Sütun başlıkları gösterilsin mi?</summary>
        public EvetHayir SutunBasliklariniGoster { get; set; }

        /// <summary>Yazdırılacak yazıcının adı.</summary>
        public string YaziciAdi { get; set; }

        /// <summary>Kaç kopya yazdırılacak?</summary>
        public int YazdirilacakAdet { get; set; }

        /// <summary>Önizleme mi yoksa direkt yazdır mı?</summary>
        public DokumSekli DokumSekli { get; set; }
    }
}