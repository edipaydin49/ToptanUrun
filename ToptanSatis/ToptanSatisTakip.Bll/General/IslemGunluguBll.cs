// =============================================================================
// DOSYA   : IslemGunluguBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : İşlem denetim izi (audit log) sorgulama. Kayıtlar BaseBll.
//           BaseInsert/BaseUpdate/BaseDelete tarafından otomatik yazılır
//           (bkz. BaseBll.IslemGunluguKaydet) — bu sınıf sadece görüntüleme
//           içindir, elle kayıt eklenmez.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using ToptanSatisTakip.Bll.Base;
using ToptanSatisTakip.Data.Contexts;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;

namespace ToptanSatisTakip.Bll.General
{
    public class IslemGunluguBll : BaseHareketBll<IslemGunlugu, ToptanSatisContext>
    {
        public IEnumerable<IslemGunluguL> Listele(Expression<Func<IslemGunlugu, bool>> filter)
        {
            return List(filter, x => new IslemGunluguL
            {
                Id = x.Id,
                Tablo = x.Tablo,
                KayitId = x.KayitId,
                IslemTuru = x.IslemTuru,
                Alan = x.Alan,
                EskiDeger = x.EskiDeger,
                YeniDeger = x.YeniDeger,
                Tarih = x.Tarih,
                KullaniciAdi = x.Kullanici.Adi + " " + x.Kullanici.Soyadi
            })
            .OrderByDescending(x => x.Tarih)
            .ToList();
        }
    }
}
