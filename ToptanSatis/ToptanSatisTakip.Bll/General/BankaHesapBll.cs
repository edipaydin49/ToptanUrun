// =============================================================================
// DOSYA   : BankaHesapBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Banka hesabı kartı iş mantığı.
//           Şirkete ait banka hesaplarını yönetir.
//           Makbuz ve ödeme işlemlerinde hesap seçimi için kullanılır.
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
    /// Banka hesabı kartı iş mantığı sınıfı.
    /// Banka, şube ve şirket şubesiyle ilişkilidir.
    /// Makbuz formunda tahsilat/ödeme hesabı olarak seçilir.
    /// </summary>
    public class BankaHesapBll : BaseGenelBll<BankaHesap>, IBaseCommonBll
    {
        public BankaHesapBll() : base(KartTuru.BankaHesap) { }
        public BankaHesapBll(Control ctrl) : base(ctrl, KartTuru.BankaHesap) { }

        /// <summary>
        /// Tek hesap kaydını düzenleme formuna uygun BankaHesapS DTO ile döndürür.
        /// Banka, şube, firma şubesi ve özel kod adları join ile doldurulur.
        /// </summary>
        public override BaseEntity Single(Expression<Func<BankaHesap, bool>> filter)
        {
            return BaseSingle(filter, x => new BankaHesapS
            {
                Id = x.Id,
                Kod = x.Kod,
                HesapAdi = x.HesapAdi,
                HesapTuru = x.HesapTuru,
                BankaId = x.BankaId,
                BankaAdi = x.Banka.BankaAdi,
                BankaSubeId = x.BankaSubeId,
                BankaSubeAdi = x.BankaSube.SubeAdi,
                SubeId = x.SubeId,
                SubeAdi = x.Sube.SubeAdi,
                HesapAcilisTarihi = x.HesapAcilisTarihi,
                BlokeGunSayisi = x.BlokeGunSayisi,
                HesapNo = x.HesapNo,
                IbanNo = x.IbanNo,
                OzelKod1Id = x.OzelKod1Id,
                OzelKod1Adi = x.OzelKod1 != null ? x.OzelKod1.OzelKodAdi : null,
                OzelKod2Id = x.OzelKod2Id,
                OzelKod2Adi = x.OzelKod2 != null ? x.OzelKod2.OzelKodAdi : null,
                Aciklama = x.Aciklama,
                Durum = x.Durum
            });
        }

        /// <summary>
        /// Hesap listesini grid görünümüne uygun BankaHesapL DTO ile döndürür.
        /// Banka adına göre sıralıdır.
        /// </summary>
        public override IEnumerable<BaseEntity> List(Expression<Func<BankaHesap, bool>> filter)
        {
            return BaseList(filter, x => new BankaHesapL
            {
                Id = x.Id,
                Kod = x.Kod,
                HesapAdi = x.HesapAdi,
                BankaAdi = x.Banka.BankaAdi,
                BankaSubeAdi = x.BankaSube.SubeAdi,
                SubeAdi = x.Sube.SubeAdi,
                HesapTuru = x.HesapTuru,
                HesapAcilisTarihi = x.HesapAcilisTarihi,
                HesapNo = x.HesapNo,
                IbanNo = x.IbanNo,
                OzelKod1Adi = x.OzelKod1 != null ? x.OzelKod1.OzelKodAdi : null,
                OzelKod2Adi = x.OzelKod2 != null ? x.OzelKod2.OzelKodAdi : null,
                Aciklama = x.Aciklama
            }).OrderBy(x => x.BankaAdi).ThenBy(x => x.Kod).ToList();
        }
    }
}