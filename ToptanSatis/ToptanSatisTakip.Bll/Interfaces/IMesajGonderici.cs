// =============================================================================
// DOSYA   : IMesajGonderici.cs
// KATMAN  : ToptanSatisTakip.Bll / Interfaces
// AMAÇ    : WhatsApp/SMS ödeme hatırlatma gönderim entegrasyonu arayüzü.
// DURUM   : STUB — bir SMS/WhatsApp API sağlayıcısı (Twilio, Netgsm, İleti
//           Merkezi vb.) ile anlaşma yapılana kadar her gönderim
//           Basarili=false döner (bkz. IEFaturaEntegrasyonServisi'ndeki AYNI
//           desen). Sağlayıcı entegre edildiğinde bu arayüzü implemente eden
//           gerçek bir sınıf (ör. HTTP istemcili) enjekte edilir — çağıran
//           kod (OdemeBilgileriListForm) DEĞİŞMEZ.
// =============================================================================

namespace ToptanSatisTakip.Bll.Interfaces
{
    /// <summary>Mesaj gönderim sonucunu taşıyan basit sonuç sınıfı.</summary>
    public class MesajGonderimSonucu
    {
        /// <summary>Gönderim başarılı mı? False ise Mesaj alanında hata nedeni bulunur.</summary>
        public bool Basarili { get; set; }

        /// <summary>Hata/bilgi mesajı — "Servis tanımlı değil" gibi.</summary>
        public string Mesaj { get; set; }
    }

    /// <summary>
    /// WhatsApp/SMS gönderim servisi arayüzü.
    /// Şu an tek implementasyon: MesajGondericiStub (her zaman Basarili=false).
    /// </summary>
    public interface IMesajGonderici
    {
        /// <summary>Belirtilen telefon numarasına metin mesajı gönderir.</summary>
        MesajGonderimSonucu Gonder(string telefonNo, string mesaj);
    }

    /// <summary>
    /// Varsayılan stub implementasyon. Gerçek bir SMS/WhatsApp API sağlayıcısı
    /// entegre edilene kadar kullanılır. Kullanıcı bu arada "Panoya Kopyala"
    /// ile mesajı elle gönderebilir.
    /// </summary>
    public class MesajGondericiStub : IMesajGonderici
    {
        public MesajGonderimSonucu Gonder(string telefonNo, string mesaj)
        {
            return new MesajGonderimSonucu
            {
                Basarili = false,
                Mesaj = "WhatsApp/SMS gönderim servisi henüz tanımlı değil.\n" +
                        "Bir API sağlayıcısı (Twilio, Netgsm, İleti Merkezi vb.) entegre edildiğinde " +
                        "bu özellik aktifleştirilecektir. Şimdilik mesajı panoya kopyalayıp elle gönderebilirsiniz."
            };
        }
    }
}
