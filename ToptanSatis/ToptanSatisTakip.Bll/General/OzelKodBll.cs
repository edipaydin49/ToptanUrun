// =============================================================================
// DOSYA   : OzelKodBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Özel kod kartı iş mantığı.
//           UrunGrubu, Banka, Plasiyer gibi kartlara atanan
//           serbest tanımlı kodları yönetir.
//           OzelKodListForm grid'ini besler.
// BAĞIMLI : OzelKod entity (BaseEntity'den türer — Durum YOKTUR),
//           OzelKodL DTO
// KartTuru: KartTuru.OzelKod
// ÖNEMLİ  : OzelKod : BaseEntity → Durum alanı yoktur.
//           List() metodunda aktif/pasif filtresi YAPILMAZ — x => true kullanılır.
//           OzelKodListForm'da aktif/pasif butonu çalışmaz; tüm kayıtlar listelenir.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Windows.Forms;
using ToptanSatisTakip.Bll.Base;
using ToptanSatisTakip.Bll.Interfaces;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Bll.General
{
    /// <summary>
    /// Özel kod kartı iş mantığı sınıfı.
    /// KodTuru: Özel Kod-1 ... 5 arasında sınıflandırma.
    /// KartTuru: Bu kodun hangi kart türüne (Banka, Plasiyer, UrunGrubu vb.) ait olduğu.
    /// Her iki alan da OzelKodL DTO içinde taşınır ve grid kolonlarında gösterilir.
    /// </summary>
    public class OzelKodBll : BaseGenelBll<OzelKod>, IBaseGenelBll, IBaseCommonBll
    {
        /// <summary>Liste formu için parametresiz constructor.</summary>
        public OzelKodBll() : base(KartTuru.OzelKod) { }

        /// <summary>Edit formu için — BLL doğrulama mesajlarını forma iletir.</summary>
        /// <param name="ctrl">Mesajların gösterileceği form kontrolü (her zaman "this").</param>
        public OzelKodBll(Control ctrl) : base(ctrl, KartTuru.OzelKod) { }

        /// <summary>
        /// Tek özel kod kaydını düzenleme formuna uygun OzelKodS DTO ile döndürür.
        /// NesneyiKontrollereBagla'da (OzelKod) cast kullanılır — OzelKodS,
        /// OzelKod'dan türediği için bu cast sorunsuz çalışır.
        /// </summary>
        /// <param name="filter">Id veya Kod bazlı filtre ifadesi.</param>
        /// <returns>OzelKodS DTO — tüm alanları içerir.</returns>
        public override BaseEntity Single(Expression<Func<OzelKod, bool>> filter)
            => BaseSingle(filter, x => new OzelKodS
            {
                Id = x.Id,
                Kod = x.Kod,
                OzelKodAdi = x.OzelKodAdi,
                KodTuru = x.KodTuru,
                KartTuru = x.KartTuru,
                Aciklama = x.Aciklama
            });

        /// <summary>
        /// Özel kod listesini grid görünümüne uygun OzelKodL DTO ile döndürür.
        /// KodTuru ve KartTuru alanları DTO'da taşınır; grid'de Description string görünür.
        /// Koda göre alfabetik sıralıdır.
        /// </summary>
        /// <param name="filter">Genellikle x => true (Durum alanı yoktur).</param>
        /// <returns>OzelKodL DTO listesi — koda göre sıralı.</returns>
        public override IEnumerable<BaseEntity> List(Expression<Func<OzelKod, bool>> filter)
            => BaseList(filter, x => new OzelKodL
            {
                Id = x.Id,
                Kod = x.Kod,
                OzelKodAdi = x.OzelKodAdi,
                KodTuru = x.KodTuru,    // grid kolonunda "Özel Kod-1" gibi görünür
                KartTuru = x.KartTuru,   // grid kolonunda "Banka Kartı" gibi görünür
                Aciklama = x.Aciklama
            }).OrderBy(x => x.Kod).ToList();
    }
}