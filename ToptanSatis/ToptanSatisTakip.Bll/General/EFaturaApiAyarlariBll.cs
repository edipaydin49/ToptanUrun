// =============================================================================
// DOSYA   : EFaturaApiAyarlariBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : e-Fatura entegratör API bağlantı ayarları iş mantığı.
//           Basit kart — varsayılan Single/List yeterlidir (MailParametreBll
//           ile aynı desen). AyarlarGecerliMi() ve BaglantiTestiYap() ile
//           EFaturaBelgesiBll'nin hangi gönderim servisini kullanacağına
//           karar vermesini sağlar.
//
// ÖNEMLİ (dürüstlük notu): BaglantiTestiYap() SADECE girilen API adresine
// erişilebildiğini ve kimlik bilgilerinin sunucu tarafından reddedilmediğini
// (HTTP durum kodu üzerinden) doğrular. Her e-Fatura entegratör firmasının
// (Foriba, Uyumsoft, Logo, Nesbilgi vb.) kendine özgü istek/yanıt formatı
// (çoğunlukla UBL-TR XML tabanlı) olduğundan, bu genel test GERÇEK bir
// e-Fatura gönderiminin başarılı olacağını garanti etmez — sadece "adres
// doğru yazılmış ve sunucuya ulaşılabiliyor" seviyesinde bir kontroldür.
// =============================================================================

using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Windows.Forms;
using ToptanSatisTakip.Bll.Base;
using ToptanSatisTakip.Bll.Interfaces;
using ToptanSatisTakip.Model.Entities;

namespace ToptanSatisTakip.Bll.General
{
    public class BaglantiTestSonucu
    {
        public bool Basarili { get; set; }
        public string Mesaj { get; set; }
    }

    public class EFaturaApiAyarlariBll : BaseGenelBll<EFaturaApiAyarlari>, IBaseGenelBll, IBaseCommonBll
    {
        public EFaturaApiAyarlariBll() { }
        public EFaturaApiAyarlariBll(Control ctrl) : base(ctrl) { }

        /// <summary>
        /// Ayarlar dolu ve en son bağlantı testi başarılı ise true döner —
        /// SatisFaturaListForm bu değere göre "e-Belge Gönder" butonunu
        /// aktif/pasif eder.
        /// </summary>
        public bool AyarlarGecerliMi()
        {
            var ayar = (EFaturaApiAyarlari)Single(null);
            return ayar != null
                && ayar.Dogrulandi
                && !string.IsNullOrWhiteSpace(ayar.ApiUrl)
                && !string.IsNullOrWhiteSpace(ayar.KullaniciAdi)
                && !string.IsNullOrWhiteSpace(ayar.Sifre)
                && !string.IsNullOrWhiteSpace(ayar.Vkn);
        }

        /// <summary>
        /// Girilen API adresine gerçek bir HTTP isteği göndererek erişilebilirlik
        /// ve kimlik doğrulama testi yapar. Yukarıdaki dosya başı notuna bakınız.
        /// </summary>
        public static BaglantiTestSonucu BaglantiTestiYap(string apiUrl, string kullaniciAdi, string sifre)
        {
            if (string.IsNullOrWhiteSpace(apiUrl))
                return new BaglantiTestSonucu { Basarili = false, Mesaj = "API Adresi (URL) boş olamaz." };

            if (!Uri.TryCreate(apiUrl, UriKind.Absolute, out var uri))
                return new BaglantiTestSonucu { Basarili = false, Mesaj = "API Adresi geçerli bir URL değil." };

            try
            {
                using (var http = new HttpClient { Timeout = TimeSpan.FromSeconds(10) })
                {
                    if (!string.IsNullOrWhiteSpace(kullaniciAdi))
                    {
                        var auth = Convert.ToBase64String(Encoding.UTF8.GetBytes(kullaniciAdi + ":" + sifre));
                        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", auth);
                    }

                    var response = http.GetAsync(uri).GetAwaiter().GetResult();
                    var kod = (int)response.StatusCode;

                    // 5xx: sunucu tarafında hata — adres muhtemelen doğru ama
                    // servis şu an sorunlu. 4xx (401/403 dahil): sunucuya
                    // ulaşıldı, kimlik bilgisi/istek reddedildi.
                    if (kod >= 500)
                        return new BaglantiTestSonucu { Basarili = false, Mesaj = "Sunucu hata döndürdü (HTTP " + kod + ")." };

                    if (kod == 401 || kod == 403)
                        return new BaglantiTestSonucu { Basarili = false, Mesaj = "Kimlik doğrulama reddedildi (HTTP " + kod + "). Kullanıcı adı/şifre kontrol ediniz." };

                    if (kod == 404)
                        return new BaglantiTestSonucu { Basarili = false, Mesaj = "Adrese ulaşıldı ancak kaynak bulunamadı (HTTP 404). URL'yi kontrol ediniz." };

                    return new BaglantiTestSonucu
                    {
                        Basarili = true,
                        Mesaj = "Bağlantı kuruldu (HTTP " + kod + "). Not: Bu test yalnızca adrese " +
                                "erişilebildiğini doğrular; gerçek e-Fatura gönderim formatının " +
                                "entegratörünüzle birebir uyumlu olduğu anlamına gelmez."
                    };
                }
            }
            catch (Exception ex)
            {
                return new BaglantiTestSonucu { Basarili = false, Mesaj = "Bağlantı kurulamadı: " + ex.Message };
            }
        }
    }
}
