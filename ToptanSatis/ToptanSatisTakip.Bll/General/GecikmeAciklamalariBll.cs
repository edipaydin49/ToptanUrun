// =============================================================================
// DOSYA   : GecikmeAciklamalariBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Gecikme açıklaması iş mantığı.
//           Vadesi geçen ödeme belgelerine eklenen görüşme notlarını yönetir.
//           Müşteriyle yapılan tahsilat görüşmeleri, ödeme vaadi gibi bilgiler tutulur.
// BAĞIMLI : OdemeBilgileri, Kullanici entity'lerine bağlıdır.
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
    /// Gecikme açıklaması iş mantığı sınıfı.
    /// Kullanıcı adı ve tarihsaat join ile doldurulur.
    /// </summary>
    public class GecikmeAciklamalariBll : BaseGenelBll<GecikmeAciklamalari>, IBaseCommonBll
    {
        public GecikmeAciklamalariBll() : base(KartTuru.Aciklama) { }
        public GecikmeAciklamalariBll(Control ctrl) : base(ctrl, KartTuru.Aciklama) { }

        /// <summary>
        /// Tek gecikme açıklaması kaydını düzenleme formuna uygun DTO ile döndürür.
        /// </summary>
        public override BaseEntity Single(Expression<Func<GecikmeAciklamalari, bool>> filter)
        {
            return BaseSingle(filter, x => new GecikmeAciklamalariS
            {
                Id = x.Id,
                Kod = x.Kod,
                OdemeBilgileriId = x.OdemeBilgileriId,
                KullaniciId = x.KullaniciId,
                KullaniciAdi = x.Kullanici.Adi + " " + x.Kullanici.Soyadi,
                TarihSaat = x.TarihSaat,
                Aciklama = x.Aciklama
            });
        }

        /// <summary>
        /// Belirli bir ödeme belgesine ait gecikme açıklamalarını listeler.
        /// Tarihe göre azalan sırada gelir (en yeni önce).
        /// </summary>
        public override IEnumerable<BaseEntity> List(Expression<Func<GecikmeAciklamalari, bool>> filter)
        {
            return BaseList(filter, x => new GecikmeAciklamalariL
            {
                Id = x.Id,
                Kod = x.Kod,
                OdemeBilgileriId = x.OdemeBilgileriId,
                TarihSaat = x.TarihSaat,
                Aciklama = x.Aciklama,
                KullaniciAdi = x.Kullanici.Adi + " " + x.Kullanici.Soyadi,
                // Cari adı, fatura üzerinden çekilir
                CariAdi = x.OdemeBilgileri.Fatura.Cari.CariAdi,
                FaturaNo = x.OdemeBilgileri.Fatura.Kod,
                Vade = x.OdemeBilgileri.Vade,
                // Bekleyen tutar = ödeme belgesi tutarı
                BekleyenTutar = x.OdemeBilgileri.Tutar
            }).OrderByDescending(x => x.TarihSaat).ToList();
        }
    }
}