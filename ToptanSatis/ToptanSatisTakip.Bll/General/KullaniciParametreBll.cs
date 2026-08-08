// =============================================================================
// DOSYA   : KullaniciParametreBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Kullanıcı parametre kartı iş mantığı.
//           Her kullanıcıya özel ayarları yönetir.
//           Varsayılan kasa, banka hesabı, arayüz renkleri, arka plan resmi gibi.
//           Kullanıcı ilk girişte parametre kaydı otomatik oluşturulur.
// BAĞIMLI : Kullanici, BankaHesap, Kasa entity'lerine bağlıdır.
// =============================================================================

using System;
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
    /// Kullanıcı parametre kartı iş mantığı sınıfı.
    /// Her kullanıcının sadece bir parametre kaydı olabilir.
    /// </summary>
    public class KullaniciParametreBll : BaseGenelBll<KullaniciParametre>, IBaseGenelBll
    {
        public KullaniciParametreBll() : base(KartTuru.KullaniciParametre) { }
        public KullaniciParametreBll(Control ctrl) : base(ctrl, KartTuru.KullaniciParametre) { }

        /// <summary>
        /// Kullanıcı parametre kaydını düzenleme formuna uygun KullaniciParametreS ile döndürür.
        /// Varsayılan banka hesabı ve kasa adları join ile doldurulur.
        /// </summary>
        public override BaseEntity Single(Expression<Func<KullaniciParametre, bool>> filter)
        {
            return BaseSingle(filter, x => new KullaniciParametreS
            {
                Id = x.Id,
                Kod = x.Kod,
                KullaniciId = x.KullaniciId,
                DefaultBankaHesapId = x.DefaultBankaHesapId,
                // Varsayılan banka hesabı adı — null olabilir
                DefaultBankaHesapAdi = x.DefaultBankaHesap != null
                    ? x.DefaultBankaHesap.HesapAdi : null,
                DefaultKasaHesapId = x.DefaultKasaHesapId,
                // Varsayılan kasa adı — null olabilir
                DefaultKasaHesapAdi = x.DefaultKasaHesap != null
                    ? x.DefaultKasaHesap.KasaAdi : null,
                RaporlariOnayAlmadanKapat = x.RaporlariOnayAlmadanKapat,
                // DevExpress grid başlık renkleri (ARGB int değeri)
                TableViewCaptionForeColor = x.TableViewCaptionForeColor,
                TableColumnHeaderForeColor = x.TableColumnHeaderForeColor,
                TableBandPanelForeColor = x.TableBandPanelForeColor,
                // Arka plan resmi byte array olarak tutulur
                ArkaPlanResim = x.ArkaPlanResim
            });
        }
    }
}