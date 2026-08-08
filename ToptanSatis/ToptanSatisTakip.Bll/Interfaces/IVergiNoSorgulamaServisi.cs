// =============================================================================
// DOSYA   : IVergiNoSorgulamaServisi.cs
// KATMAN  : ToptanSatisTakip.Bll / Interfaces
// AMAÇ    : Vergi numarasından mükellef bilgisi sorgulama arayüzü.
//           CariEditForm'daki "Sorgula" butonu bu arayüzü kullanır.
// DURUM   : STUB — Türkiye'de VKN'den ünvan getiren resmi ücretsiz API yoktur.
//           GİB e-Fatura mükellef sorgulama servisi (SOAP) yalnızca e-fatura
//           entegratör anlaşması olan firmalara açıktır.
//           Entegratör anlaşması yapıldığında GibVergiNoSorgulamaServisi sınıfı
//           bu arayüzü implemente eder — CariEditForm kodu DEĞİŞMEZ.
// TASARIM : PDF şartnamesi 10. bölüm "IEFaturaServisi arayüzü baştan tanımlanmalı"
//           önerisiyle aynı mantık: entegrasyon noktası baştan soyutlanır.
// =============================================================================

namespace ToptanSatisTakip.Bll.Interfaces
{
    /// <summary>
    /// VKN sorgulama sonucunu taşıyan basit sonuç sınıfı.
    /// Basarili = false ise Mesaj alanında hata nedeni bulunur.
    /// </summary>
    public class VergiNoSorguSonucu
    {
        /// <summary>Sorgu başarılı mı? False ise Mesaj'a bakılır.</summary>
        public bool Basarili { get; set; }

        /// <summary>Hata/bilgi mesajı — "Servis tanımlı değil" gibi.</summary>
        public string Mesaj { get; set; }

        /// <summary>Mükellefin ticari ünvanı — CariAdi alanına yazılır.</summary>
        public string Unvan { get; set; }

        /// <summary>Bağlı olduğu vergi dairesi — VergiDairesi alanına yazılır.</summary>
        public string VergiDairesi { get; set; }

        /// <summary>Mükellef adresi (servis sağlıyorsa) — Adres alanına yazılır.</summary>
        public string Adres { get; set; }
    }

    /// <summary>
    /// Vergi numarası sorgulama servisi arayüzü.
    /// Şu an tek implementasyon: VergiNoSorgulamaServisiStub (her zaman Basarili=false).
    /// GİB entegratör anlaşması sonrası gerçek implementasyon eklenir.
    /// </summary>
    public interface IVergiNoSorgulamaServisi
    {
        /// <summary>
        /// Verilen VKN/TCKN için mükellef bilgilerini sorgular.
        /// </summary>
        /// <param name="vergiNo">10 haneli VKN veya 11 haneli TCKN.</param>
        /// <returns>Sorgu sonucu — Basarili=false ise Mesaj doludur.</returns>
        VergiNoSorguSonucu Sorgula(string vergiNo);
    }

    /// <summary>
    /// Varsayılan stub implementasyon.
    /// Gerçek servis entegre edilene kadar CariEditForm bu sınıfı kullanır.
    /// Her çağrıda kullanıcıya bilgilendirici mesaj döndürür.
    /// </summary>
    public class VergiNoSorgulamaServisiStub : IVergiNoSorgulamaServisi
    {
        /// <summary>
        /// Stub sorgu — her zaman Basarili=false ve açıklayıcı mesaj döndürür.
        /// </summary>
        public VergiNoSorguSonucu Sorgula(string vergiNo)
        {
            return new VergiNoSorguSonucu
            {
                Basarili = false,
                Mesaj = "VKN sorgulama servisi henüz tanımlı değil.\n" +
                           "GİB e-Fatura entegratör anlaşması yapıldığında " +
                           "bu özellik aktifleştirilecektir.\n" +
                           "Bilgileri manuel girebilirsiniz."
            };
        }
    }
}