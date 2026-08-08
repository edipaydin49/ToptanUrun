// =============================================================================
// DOSYA   : OzelKodDTO.cs
// KATMAN  : ToptanSatisTakip.Model / DTO
// AMAÇ    : OzelKod entity'si için Liste (OzelKodL) DTO sınıfı.
//           OzelKodL → OzelKodListForm grid kolonlarına bağlanır.
//                      KodTuru ve KartTuru enum alanları grid'de görünür.
// KURAL   : OzelKod : BaseEntity'den türer — Durum alanı YOKTUR.
//           Bu yüzden aktif/pasif filtreleme YAPILMAZ; tüm kayıtlar listelenir.
//           SecimYap içinde: ((OzelKodL)entity).OzelKodAdi cast kullanılır.
// =============================================================================

using System.ComponentModel.DataAnnotations.Schema;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.DTO
{
    /// <summary>
    /// OzelKodEditForm düzenleme formu DTO'su.
    /// OzelKod entity'sinden miras alır. [NotMapped] ile EF migration'dan
    /// hariç tutulur — OzelKodBll.Single() bu tipe projeksiyon yapar
    /// (doğrudan mapped OzelKod entity'sine projeksiyon EF6'da
    /// NotSupportedException fırlatıyordu, bkz. IlS/BolgeS/BankaS ile aynı desen).
    /// </summary>
    [NotMapped]
    public class OzelKodS : OzelKod { }

    /// <summary>
    /// OzelKodListForm grid görünümü için liste DTO'su.
    /// KodTuru: Özel Kod-1 / Özel Kod-2 ... gibi enum değeri.
    /// KartTuru: Hangi kart türüne ait olduğu (Banka, Plasiyer vb.).
    /// Her iki alan da grid kolonunda Description string olarak gösterilir.
    /// </summary>
    public class OzelKodL : BaseEntity
    {
        /// <summary>Özel kod adı — MyButtonEdit.EditValue ve grid kolonunda görünür.</summary>
        public string OzelKodAdi { get; set; }

        /// <summary>
        /// Özel kodun türü (Özel Kod-1, Özel Kod-2 ...).
        /// Grid kolonunda enum Description gösterilmeli (ToName() ile formatlanır).
        /// </summary>
        public OzelKodTuru KodTuru { get; set; }

        /// <summary>
        /// Bu özel kodun ait olduğu kart türü (Banka, Plasiyer, UrunGrubu vb.).
        /// Grid kolonunda enum Description gösterilmeli.
        /// </summary>
        public KartTuru KartTuru { get; set; }

        /// <summary>Açıklama — grid kolonunda gösterilebilir.</summary>
        public string Aciklama { get; set; }
    }
}