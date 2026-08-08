// =============================================================================
// DOSYA   : SubeBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Şube kartı iş mantığı.
//           Firmanın satış/depo şubelerini yönetir.
//           Fatura, sipariş, kasa ve banka hesapları şubeye bağlıdır.
// BAĞIMLI : Sube entity (IlId, IlceId FK → Il ve Ilce tablolarına bağlı),
//           SubeS DTO (IlAdi + IlceAdi JOIN ile),
//           SubeL DTO (grid için IlAdi + IlceAdi + SiraNo)
// DEĞİŞİKLİK: Single() ve List() metodlarına IlAdi, IlceAdi JOIN eklendi.
//             Sehir kaldırıldı — Il ve Ilce FK seçimi ile değiştirildi.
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
    /// Şube kartı iş mantığı sınıfı.
    /// Single() → SubeS döndürür (IlAdi + IlceAdi JOIN ile gelir).
    /// List()   → SubeL döndürür (grid için IlAdi + IlceAdi + SiraNo dahil).
    /// Logo byte[] List() metoduna dahil edilmez (performans).
    /// </summary>
    public class SubeBll : BaseGenelBll<Sube>, IBaseGenelBll, IBaseCommonBll
    {
        /// <summary>Liste formu için parametresiz constructor.</summary>
        public SubeBll() : base(KartTuru.Sube) { }

        /// <summary>Edit formu için — BLL doğrulama mesajlarını forma iletir.</summary>
        /// <param name="ctrl">Mesajların gösterileceği form kontrolü (her zaman "this").</param>
        public SubeBll(Control ctrl) : base(ctrl, KartTuru.Sube) { }

        /// <summary>
        /// Tek şube kaydını SubeS DTO ile döndürür.
        /// IlAdi  → Il.IlAdi   navigation ile JOIN yapılır.
        /// IlceAdi → Ilce.IlceAdi navigation ile JOIN yapılır.
        /// SubeEditForm.NesneyiKontrollereBagla'da (SubeS) cast ile kullanılır.
        /// </summary>
        /// <param name="filter">FilterFunctions.Filter(id) ile Id bazlı filtre.</param>
        /// <returns>SubeS DTO — tüm alanlar + IlAdi + IlceAdi JOIN ile.</returns>
        public override BaseEntity Single(Expression<Func<Sube, bool>> filter)
        {
            return BaseSingle(filter, x => new SubeS
            {
                Id = x.Id,
                Kod = x.Kod,
                SubeAdi = x.SubeAdi,
                Adres = x.Adres,
                Telefon = x.Telefon,
                Fax = x.Fax,
                IbanNo = x.IbanNo,
                GrupAdi = x.GrupAdi,
                SiraNo = x.SiraNo,
                Logo = x.Logo,
                IlId = x.IlId,
                IlceId = x.IlceId,
                // JOIN ile il ve ilçe adlarını getir (navigation property üzerinden)
                IlAdi = x.Il != null ? x.Il.IlAdi : null,
                IlceAdi = x.Ilce != null ? x.Ilce.IlceAdi : null,
                Durum = x.Durum
            });
        }

        /// <summary>
        /// Şube listesini SubeL DTO ile döndürür.
        /// IlAdi ve IlceAdi JOIN ile getirilir — grid kolonu olarak gösterilir.
        /// Logo performans nedeniyle dahil edilmez.
        /// SiraNo'ya göre, sonra koda göre sıralanır.
        /// </summary>
        /// <param name="filter">FilterFunctions.Filter ile aktif/pasif filtresi.</param>
        /// <returns>SubeL DTO listesi — SiraNo sıralamalı.</returns>
        public override IEnumerable<BaseEntity> List(Expression<Func<Sube, bool>> filter)
        {
            return BaseList(filter, x => new SubeL
            {
                Id = x.Id,
                Kod = x.Kod,
                SubeAdi = x.SubeAdi,
                // JOIN ile il ve ilçe adları
                IlAdi = x.Il != null ? x.Il.IlAdi : null,
                IlceAdi = x.Ilce != null ? x.Ilce.IlceAdi : null,
                Telefon = x.Telefon,
                Adres = x.Adres,
                IbanNo = x.IbanNo,
                GrupAdi = x.GrupAdi,
                SiraNo = x.SiraNo, // OrderBy için gerekli
                Durum = x.Durum
            }).OrderBy(x => x.SiraNo).ThenBy(x => x.Kod).ToList();
        }
    }
}