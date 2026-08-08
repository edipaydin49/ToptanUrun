// =============================================================================
// DOSYA   : KullaniciBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Kullanıcı kartı iş mantığı.
//           Sisteme giriş yapan kullanıcıları yönetir.
//           Giriş doğrulaması (login), şifre sıfırlama bu sınıf üzerinden yapılır.
//           Şifre MD5/SHA ile şifrelenerek saklanır.
// BAĞIMLI : Rol entity'sine bağlıdır.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Windows.Forms;
using ToptanSatisTakip.Bll.Base;
using ToptanSatisTakip.Bll.Functions;
using ToptanSatisTakip.Bll.Interfaces;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Bll.General
{
    /// <summary>
    /// Kullanıcı kartı iş mantığı sınıfı.
    /// Kullanıcı adı (Kod alanı) benzersiz olmalıdır.
    /// </summary>
    public class KullaniciBll : BaseGenelBll<Kullanici>, IBaseGenelBll, IBaseCommonBll
    {
        public KullaniciBll() : base(KartTuru.Kullanici) { }
        public KullaniciBll(Control ctrl) : base(ctrl, KartTuru.Kullanici) { }

        /// <summary>
        /// Tek kullanıcı kaydını düzenleme formuna uygun KullaniciS DTO ile döndürür.
        /// Rol adı join ile doldurulur. Şifre alanı DTO'ya aktarılmaz (güvenlik).
        /// </summary>
        public override BaseEntity Single(Expression<Func<Kullanici, bool>> filter)
        {
            return BaseSingle(filter, x => new KullaniciS
            {
                Id = x.Id,
                Kod = x.Kod,
                Adi = x.Adi,
                Soyadi = x.Soyadi,
                Email = x.Email,
                RolId = x.RolId,
                RolAdi = x.Rol.RolAdi,
                SubeId = x.SubeId,
                SubeAdi = x.Sube != null ? x.Sube.SubeAdi : null,
                Aciklama = x.Aciklama,
                Durum = x.Durum
                // Şifre kasıtlı olarak DTO'ya aktarılmaz
            });
        }

        /// <summary>
        /// Kullanıcı listesini grid görünümüne uygun KullaniciL DTO ile döndürür.
        /// </summary>
        public override IEnumerable<BaseEntity> List(Expression<Func<Kullanici, bool>> filter)
        {
            var list = BaseList(filter, x => new KullaniciL
            {
                Id = x.Id,
                Kod = x.Kod,
                Adi = x.Adi,
                Soyadi = x.Soyadi,
                Email = x.Email,
                RolAdi = x.Rol.RolAdi,
                SubeId = x.SubeId,
                SubeAdi = x.Sube != null ? x.Sube.SubeAdi : null,
                Aciklama = x.Aciklama
            }).OrderBy(x => x.Soyadi).ThenBy(x => x.Adi).ToList();

            // Yönetici değilse (OturumBilgisi.SubeId dolu) sadece kendi şubesine
            // atanmış kullanıcıları görür/yönetir — diğer şubelerin kullanıcıları
            // ve yöneticiler (SubeId=null) listede görünmez.
            return OturumBilgisi.SubeId.HasValue
                ? list.Where(x => x.SubeId == OturumBilgisi.SubeId.Value).ToList()
                : list;
        }

        /// <summary>
        /// Mevcut kaydın şifrelenmiş şifresini döndürür.
        /// EditForm'da şifre alanı boş bırakılırsa mevcut şifreyi korumak için kullanılır.
        /// Şifre kasıtlı olarak DTO'lara aktarılmadığından bu ayrı metod gerekir.
        /// </summary>
        public string MevcutSifreGetir(long id)
        {
            return BaseSingle<string>(x => x.Id == id, x => x.Sifre);
        }

        /// <summary>
        /// Kullanıcı adı ve şifre ile giriş doğrulaması yapar.
        /// Şifre Crypto.Encrypt ile karşılaştırılır.
        /// </summary>
        /// <param name="kullaniciAdi">Kullanıcı adı (Kod alanı)</param>
        /// <param name="sifre">Ham şifre (henüz şifrelenmemiş)</param>
        /// <returns>Giriş başarılıysa KullaniciS, değilse null döner</returns>
        public KullaniciS GirisDogrula(string kullaniciAdi, string sifre)
        {
            // Şifreyi şifrele ve veritabanıyla karşılaştır
            var sifreliSifre = sifre.Encrypt(kullaniciAdi);

            return BaseSingle(
                x => x.Kod == kullaniciAdi
                  && x.Sifre == sifreliSifre
                  && x.Durum,
                x => new KullaniciS
                {
                    Id = x.Id,
                    Kod = x.Kod,
                    Adi = x.Adi,
                    Soyadi = x.Soyadi,
                    Email = x.Email,
                    RolId = x.RolId,
                    RolAdi = x.Rol.RolAdi,
                    SubeId = x.SubeId,
                    // Şubeye kilitli kullanıcının şube adı — GirisForm bunu
                    // AnaForm.KullaniciSubeAdi'ye atayabilsin diye buradan
                    // doldurulur (bkz. GirisForm.Giris()).
                    SubeAdi = x.Sube != null ? x.Sube.SubeAdi : null,
                    Durum = x.Durum
                });
        }
    }
}