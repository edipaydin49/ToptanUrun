// =============================================================================
// DOSYA   : EFaturaEntegrasyonServisiHttp.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : EFaturaApiAyarlari'nda tanımlı adrese GENEL bir REST/JSON isteği
//           ile fatura göndermeyi dener.
//
// ÖNEMLİ (dürüstlük notu): Her e-Fatura entegratör firmasının (Foriba,
// Uyumsoft, Logo, Nesbilgi vb.) kendine özgü istek/yanıt formatı
// (çoğunlukla UBL-TR XML tabanlı) vardır. Bu sınıf GERÇEK bir entegratörün
// beklediği alan adları/format ile BİREBİR uyumlu OLMAYABİLİR — sadece
// EFaturaApiAyarlariBll.BaglantiTestiYap() ile doğrulanmış bir adrese
// genel bir JSON gönderisi yapar. Gerçek kullanım için entegratörünüzün
// API dokümanı paylaşıldığında Gonder()/DurumSorgula() o firmaya özel
// payload/parsing ile güncellenmelidir.
// =============================================================================

using System;
using System.Globalization;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using ToptanSatisTakip.Bll.Interfaces;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;

namespace ToptanSatisTakip.Bll.General
{
    public class EFaturaEntegrasyonServisiHttp : IEFaturaEntegrasyonServisi
    {
        private readonly EFaturaApiAyarlari _ayarlar;

        public EFaturaEntegrasyonServisiHttp(EFaturaApiAyarlari ayarlar)
        {
            _ayarlar = ayarlar;
        }

        public EFaturaSonucu Gonder(SatisFatura fatura, EFaturaBelgeTuru belgeTuru)
        {
            try
            {
                using (var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) })
                {
                    var auth = Convert.ToBase64String(
                        Encoding.UTF8.GetBytes(_ayarlar.KullaniciAdi + ":" + _ayarlar.Sifre));
                    http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", auth);

                    var json = "{"
                        + "\"vkn\":\"" + JsonKac(_ayarlar.Vkn) + "\","
                        + "\"faturaNo\":\"" + JsonKac(fatura.Kod) + "\","
                        + "\"faturaTarihi\":\"" + fatura.FaturaTarihi.ToString("yyyy-MM-dd") + "\","
                        + "\"genelToplam\":" + fatura.GenelToplam.ToString(CultureInfo.InvariantCulture) + ","
                        + "\"belgeTuru\":\"" + belgeTuru + "\""
                        + "}";

                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    var response = http.PostAsync(_ayarlar.ApiUrl, content).GetAwaiter().GetResult();
                    var govde = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();

                    if (!response.IsSuccessStatusCode)
                    {
                        return new EFaturaSonucu
                        {
                            Basarili = false,
                            Mesaj = "Entegratör API hata döndürdü (HTTP " + (int)response.StatusCode + "): "
                                    + (string.IsNullOrWhiteSpace(govde) ? response.ReasonPhrase : govde)
                        };
                    }

                    return new EFaturaSonucu
                    {
                        Basarili = true,
                        Mesaj = "Gönderim isteği kabul edildi (HTTP " + (int)response.StatusCode + "). " +
                                "Not: Yanıt entegratöre özel bir formatta olabileceğinden UUID/ETTN " +
                                "alanları otomatik ayrıştırılamadı. Ham yanıt: " + govde
                    };
                }
            }
            catch (Exception ex)
            {
                return new EFaturaSonucu { Basarili = false, Mesaj = "Gönderim sırasında hata oluştu: " + ex.Message };
            }
        }

        public EFaturaSonucu DurumSorgula(string uuid)
        {
            return new EFaturaSonucu
            {
                Basarili = false,
                Mesaj = "Durum sorgulama bu genel entegrasyonda henüz desteklenmiyor — " +
                        "entegratörünüzün sorgu uç noktası bilgisi paylaşıldığında eklenecektir."
            };
        }

        private static string JsonKac(string deger)
            => (deger ?? string.Empty).Replace("\\", "\\\\").Replace("\"", "\\\"");
    }
}
