// =============================================================================
// DOSYA   : UrunGrubuBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Ürün grubu kartı iş mantığı.
//           Ana ürün gruplarını yönetir. Örnek: Tayt, Pijama
//           UrunKategorisi ve Stok kartları bu gruba bağlıdır.
//           Stok raporlarında grup bazlı filtreleme için kullanılır.
// BAĞIMLI : OzelKod entity'sine bağlıdır.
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
    /// Ürün grubu kartı iş mantığı sınıfı.
    /// Örn: "Tayt" grubu altında "Standart Beden Tayt", "İnce Tayt" kategorileri olabilir.
    /// </summary>
    public class UrunGrubuBll : BaseGenelBll<UrunGrubu>, IBaseGenelBll, IBaseCommonBll
    {
        public UrunGrubuBll() : base(KartTuru.UrunGrubu) { }
        public UrunGrubuBll(Control ctrl) : base(ctrl, KartTuru.UrunGrubu) { }

        /// <summary>
        /// Tek ürün grubu kaydını düzenleme formuna uygun UrunGrubuS DTO ile döndürür.
        /// Özel kod adları join ile doldurulur.
        /// </summary>
        public override BaseEntity Single(Expression<Func<UrunGrubu, bool>> filter)
        {
            return BaseSingle(filter, x => new UrunGrubuS
            {
                Id = x.Id,
                Kod = x.Kod,
                UrunGrubuAdi = x.UrunGrubuAdi,
                OzelKod1Id = x.OzelKod1Id,
                OzelKod1Adi = x.OzelKod1 != null ? x.OzelKod1.OzelKodAdi : null,
                OzelKod2Id = x.OzelKod2Id,
                OzelKod2Adi = x.OzelKod2 != null ? x.OzelKod2.OzelKodAdi : null,
                Aciklama = x.Aciklama,
                Durum = x.Durum
            });
        }

        /// <summary>
        /// Ürün grubu listesini grid görünümüne uygun UrunGrubuL DTO ile döndürür.
        /// Koda göre sıralıdır.
        /// </summary>
        public override IEnumerable<BaseEntity> List(Expression<Func<UrunGrubu, bool>> filter)
        {
            return BaseList(filter, x => new UrunGrubuL
            {
                Id = x.Id,
                Kod = x.Kod,
                UrunGrubuAdi = x.UrunGrubuAdi,
                OzelKod1Adi = x.OzelKod1 != null ? x.OzelKod1.OzelKodAdi : null,
                OzelKod2Adi = x.OzelKod2 != null ? x.OzelKod2.OzelKodAdi : null,
                Aciklama = x.Aciklama,
                Durum = x.Durum  // grid'de aktif/pasif durumu göstermek için
            }).OrderBy(x => x.Kod).ToList();
        }
    }
}