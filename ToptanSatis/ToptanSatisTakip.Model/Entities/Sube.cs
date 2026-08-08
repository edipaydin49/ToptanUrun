// =============================================================================
// DOSYA   : Sube.cs
// KATMAN  : ToptanSatisTakip.Model / Entities
// AMAÇ    : Şirket şube kartı.
//           Her şube bir ile (IlId) ve ilçeye (IlceId) bağlanabilir.
//           Logo byte[] olarak DB'de image tipinde saklanır.
//           Kasa, depo, sipariş, fatura gibi işlemler şubeye bağlıdır.
// BAĞIMLI : Il (FK: IlId), Ilce (FK: IlceId)
// DB      : Migration çalışınca Sube tablosuna IlId ve IlceId kolonları eklenir.
//           Sehir kolonu DB'de kalır (AutomaticMigrations onu silmez) ama
//           entity'den ve formdan kaldırıldı — artık kullanılmıyor.
// =============================================================================

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Model.Attributes;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    /// <summary>
    /// Şirket şube kartı.
    /// Adres bilgisi: Adres (metin) + IlId (FK) + IlceId (FK) şeklinde tutulur.
    /// Logo byte[] — MyPictureEdit.EditValue üzerinden okunur/yazılır.
    /// </summary>
    public class Sube : BaseEntityDurum
    {
        /// <summary>Şube kodu — benzersiz index.</summary>
        [Index("IX_Kod", IsUnique = true)]
        public override string Kod { get; set; }

        /// <summary>Şube adı — zorunlu, max 50 karakter.</summary>
        [Required, StringLength(50), ZorunluAlan("Şube Adı", "txtSubeAdi")]
        public string SubeAdi { get; set; }



        /// <summary>
        /// Bağlı ilin Id'si — nullable.
        /// SubeEditForm'da txtIl (MyButtonEdit) → IlListForm ile seçilir.
        /// Seçilmemişse null olarak kaydedilir.
        /// </summary>
        public long? IlId { get; set; }

        /// <summary>
        /// Bağlı ilçenin Id'si — nullable.
        /// SubeEditForm'da txtIlce (MyButtonEdit) → IlceListForm ile seçilir.
        /// İl seçilmeden ilçe seçilemez.
        /// Seçilmemişse null olarak kaydedilir.
        /// </summary>
        public long? IlceId { get; set; }
        /// <summary>
        /// Açık adres bilgisi — cadde, sokak, kapı no gibi detaylı adres.
        /// İl ve İlçe ayrıca FK ile tutulur.
        /// </summary>
        [StringLength(255)]
        public string Adres { get; set; }

        /// <summary>Telefon numarası — format: (___) ___ __ __</summary>
        [StringLength(17)]
        public string Telefon { get; set; }

        /// <summary>Faks numarası.</summary>
        [StringLength(17)]
        public string Fax { get; set; }

        /// <summary>IBAN numarası — max 32 karakter.</summary>
        [StringLength(32)]
        public string IbanNo { get; set; }

        /// <summary>Şube logosu — byte[] olarak saklanır, DB'de image sütun tipi.</summary>
        [Column(TypeName = "image")]
        public byte[] Logo { get; set; }

        /// <summary>Birden fazla şubeyi gruplamak için kullanılan etiket.</summary>
        [StringLength(30)]
        public string GrupAdi { get; set; }

        /// <summary>SubeListForm'da gösterim sırası — küçük değer üstte görünür.</summary>
        public int? SiraNo { get; set; }

        // ── Coğrafi Adres FK'ları ─────────────────────────────────────────────
        // Migration çalışınca Sube tablosuna bu iki kolon eklenir:
        //   ALTER TABLE Sube ADD IlId bigint NULL
        //   ALTER TABLE Sube ADD IlceId bigint NULL

   

        // ── Navigation Properties ─────────────────────────────────────────────

        /// <summary>İl nesnesi — IlId FK üzerinden navigate eder. LazyLoading kapalı.</summary>
        [ForeignKey("IlId")]
        public Il Il { get; set; }

        /// <summary>İlçe nesnesi — IlceId FK üzerinden navigate eder. LazyLoading kapalı.</summary>
        [ForeignKey("IlceId")]
        public Ilce Ilce { get; set; }
    }
}