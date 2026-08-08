// =============================================================================
// DOSYA   : IEFaturaEntegrasyonServisi.cs
// KATMAN  : ToptanSatisTakip.Bll / Interfaces
// AMAÇ    : e-Fatura/e-Arşiv/e-İrsaliye gönderim entegrasyonu arayüzü.
//           EFaturaBelgesiBll.Gonder() bu arayüzü kullanır.
// DURUM   : STUB — GİB e-Fatura entegratör anlaşması yapılana kadar her
//           gönderim Basarili=false döner (bkz. IVergiNoSorgulamaServisi'ndeki
//           aynı desen). Entegratör anlaşması yapıldığında (ör. bir SOAP/REST
//           istemcisi ile) bu arayüzü implemente eden gerçek bir sınıf
//           EFaturaBelgesiBll'e enjekte edilir — çağıran kod DEĞİŞMEZ.
// =============================================================================

using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;

namespace ToptanSatisTakip.Bll.Interfaces
{
    /// <summary>
    /// e-Belge gönderim/sorgu sonucunu taşıyan basit sonuç sınıfı.
    /// Basarili = false ise Mesaj alanında hata nedeni bulunur.
    /// </summary>
    public class EFaturaSonucu
    {
        /// <summary>İşlem başarılı mı? False ise Mesaj'a bakılır.</summary>
        public bool Basarili { get; set; }

        /// <summary>Hata/bilgi mesajı — "Servis tanımlı değil" gibi.</summary>
        public string Mesaj { get; set; }

        /// <summary>GİB tarafından atanan UUID (başarılıysa dolu gelir).</summary>
        public string Uuid { get; set; }

        /// <summary>Entegratör referans numarası (başarılıysa dolu gelir).</summary>
        public string EttnNo { get; set; }
    }

    /// <summary>
    /// e-Fatura/e-Arşiv/e-İrsaliye entegrasyon servisi arayüzü.
    /// Şu an tek implementasyon: EFaturaEntegrasyonServisiStub (her zaman Basarili=false).
    /// GİB entegratör anlaşması sonrası gerçek implementasyon eklenir.
    /// </summary>
    public interface IEFaturaEntegrasyonServisi
    {
        /// <summary>Faturayı belirtilen e-belge türünde GİB'e/entegratöre gönderir.</summary>
        EFaturaSonucu Gonder(SatisFatura fatura, EFaturaBelgeTuru belgeTuru);

        /// <summary>Daha önce gönderilmiş bir belgenin güncel durumunu sorgular.</summary>
        EFaturaSonucu DurumSorgula(string uuid);
    }

    /// <summary>
    /// Varsayılan stub implementasyon.
    /// Gerçek servis entegre edilene kadar EFaturaBelgesiBll bu sınıfı kullanır.
    /// Her çağrıda kullanıcıya bilgilendirici mesaj döndürür.
    /// </summary>
    public class EFaturaEntegrasyonServisiStub : IEFaturaEntegrasyonServisi
    {
        public EFaturaSonucu Gonder(SatisFatura fatura, EFaturaBelgeTuru belgeTuru)
        {
            return new EFaturaSonucu
            {
                Basarili = false,
                Mesaj = "e-Fatura/e-Arşiv/e-İrsaliye entegrasyon servisi henüz tanımlı değil.\n" +
                           "GİB e-Fatura entegratör anlaşması yapıldığında " +
                           "bu özellik aktifleştirilecektir."
            };
        }

        public EFaturaSonucu DurumSorgula(string uuid)
        {
            return new EFaturaSonucu
            {
                Basarili = false,
                Mesaj = "e-Fatura durum sorgulama servisi henüz tanımlı değil."
            };
        }
    }
}
