// =============================================================================
// DOSYA   : YaziyaCevir.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Functions
// AMAÇ    : Sayısal değerleri Türkçe yazıya dönüştürür.
//           Fatura, makbuz ve senet gibi belgelerde tutarın yazıyla
//           gösterilmesi yasal zorunluluktur.
//
//           Metodlar:
//             YaziIleTutar(decimal)  → "BinBeşYüz TL, EliKi Kr"
//             YaziIleVade(DateTime)  → "On Sekiz Haziran İkiBinYirmiAltı"
//
// KULLANIM: OdemeBilgileri ve MakbuzHareketleri formlarında
//           TutarYazi ve VadeYazi alanlarını doldurmak için.
// =============================================================================

using System;

namespace ToptanSatisTakip.UI.Win.Functions
{
    /// <summary>
    /// Türkçe para ve tarih yazı dönüşüm sınıfı.
    /// Fatura, makbuz ve senet belgelerinde yazıyla tutar için kullanılır.
    /// </summary>
    public static class YaziyaCevir
    {
        #region Sabit Tablolar

        /// <summary>0-9 arası Türkçe birler basamağı.</summary>
        private static readonly string[] Birler =
        {
            "", "Bir", "İki", "Üç", "Dört", "Beş", "Altı", "Yedi", "Sekiz", "Dokuz"
        };

        /// <summary>10-90 arası Türkçe onlar basamağı.</summary>
        private static readonly string[] Onlar =
        {
            "", "On", "Yirmi", "Otuz", "Kırk", "Elli", "Altmış", "Yetmiş", "Seksen", "Doksan"
        };

        /// <summary>Bin, Milyon, Milyar, Trilyon basamak isimleri.</summary>
        private static readonly string[] Binler =
        {
            "", "Bin", "Milyon", "Milyar", "Trilyon"
        };

        #endregion

        /// <summary>
        /// 0-999 arası sayıyı Türkçe yazıya çevirir.
        /// Dahili yardımcı metot — YaziIle() tarafından çağrılır.
        /// Örn: 153 → "YüzEliÜç"
        /// </summary>
        private static string Binlik(int value)
        {
            // Yüzler basamağı: 200 ve üzeri için sayı başına gelir (ÜçYüz), 100 için sadece Yüz
            var yuzler = value >= 100
                ? (value >= 200 ? Birler[value / 100] : "") + "Yüz"
                : "";

            // Onlar basamağı
            var onlar = value % 100 >= 10
                ? Onlar[value % 100 / 10]
                : "";

            // Birler basamağı
            var birler = Birler[value % 10];

            return yuzler + onlar + birler;
        }

        /// <summary>
        /// Verilen long değeri Türkçe yazıya çevirir.
        /// Milyara kadar destekler (toptan satış için yeterli).
        /// Bin rakamı için özel kural: "BirBin" yerine sadece "Bin" yazılır.
        /// </summary>
        private static string YaziIle(long value)
        {
            if (value == 0) return "Sıfır";

            var yazi = "";
            var subStr = value.ToString();
            var length = subStr.Length;

            // Kaç basamak grubu (3'lü) var?
            var basamak = (int)Math.Ceiling((decimal)length / 3);
            var maxBasamak = length % 3 > 0 ? length % 3 : 3;

            for (var i = basamak - 1; i >= 0; i--)
            {
                if (i != basamak - 1)
                {
                    // Orta ve son gruplar — 3 karakter al
                    var d = int.Parse(subStr.Substring((basamak - i - 2) * 3 + maxBasamak, 3));
                    yazi += Binlik(d) + (d > 0 ? Binler[i] : "");
                }
                else
                {
                    // İlk grup — maxBasamak karakter al
                    var degerStr = subStr.Substring(0, maxBasamak);
                    var degerInt = int.Parse(degerStr);

                    // BirBin yerine sadece Bin (Türkçe kural)
                    yazi += (i != 1 || degerInt != 1 ? Binlik(degerInt) : "") + Binler[i];
                }
            }

            return yazi;
        }

        /// <summary>
        /// Decimal tutarı Türkçe lira ve kuruş yazısına çevirir.
        /// Fatura ve makbuz belgelerinin TutarYazi alanında kullanılır.
        /// Örn: 1500.50m → "BinBeşYüz TL, Elli Kr"
        /// </summary>
        /// <param name="value">Yazıya çevrilecek decimal tutar</param>
        public static string YaziIleTutar(this decimal value)
        {
            // Kuruş kısmını ayır (ondalık)
            var kurus = value - Math.Floor(value);

            return YaziIle((long)Math.Floor(value)) + " TL, "
                 + YaziIle((long)Math.Floor(kurus * 100)) + " Kr";
        }

        /// <summary>
        /// DateTime tarihini Türkçe yazıya çevirir.
        /// Çek ve senet belgelerinin VadeYazi alanında kullanılır.
        /// Örn: 18.06.2026 → "On Sekiz Haziran İkiBinYirmiAltı"
        /// </summary>
        /// <param name="tarih">Yazıya çevrilecek tarih</param>
        public static string YaziIleVade(this DateTime tarih)
        {
            var gunYaziIle = YaziIle(tarih.Day);

            // Ay adını Türkçe kültürle al
            var ayYaziIle = tarih.ToString("MMMM",
                System.Globalization.CultureInfo.GetCultureInfo("tr-TR"));

            var yilYaziIle = YaziIle(tarih.Year);

            return $"{gunYaziIle} {ayYaziIle} {yilYaziIle}";
        }
    }
}