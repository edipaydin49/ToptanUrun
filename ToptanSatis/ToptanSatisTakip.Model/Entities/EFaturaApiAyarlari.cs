using System;
using System.ComponentModel.DataAnnotations;
using ToptanSatisTakip.Model.Attributes;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    /// <summary>
    /// e-Fatura entegratör API bağlantı ayarları. Sistemde tek kayıt bulunur
    /// (MailParametre/KurumBilgileri ile aynı singleton desen — bkz. o
    /// sınıfların dosya başı yorumu). EFaturaBelgesiBll bu ayarları okuyup
    /// Dogrulandi=true ise gerçek gönderim servisini, aksi halde stub'ı
    /// kullanır.
    /// </summary>
    public class EFaturaApiAyarlari : BaseEntity
    {
        [Required, StringLength(255), ZorunluAlan("API Adresi (URL)", "txtApiUrl")]
        public string ApiUrl { get; set; }

        [Required, StringLength(50), ZorunluAlan("Kullanıcı Adı", "txtKullaniciAdi")]
        public string KullaniciAdi { get; set; }

        /// <summary>Crypto.Encrypt ile şifreli saklanır (bkz. MailParametre.Sifre ile aynı yöntem).</summary>
        [Required, StringLength(500), ZorunluAlan("Şifre / API Anahtarı", "txtSifre")]
        public string Sifre { get; set; }

        [Required, StringLength(20), ZorunluAlan("Vergi Kimlik No", "txtVkn")]
        public string Vkn { get; set; }

        [StringLength(100)]
        public string EntegratorAdi { get; set; }

        /// <summary>"Bağlantıyı Test Et" ile en son yapılan testin sonucu.</summary>
        public bool Dogrulandi { get; set; }

        public DateTime? SonDogrulamaTarihi { get; set; }

        [StringLength(500)]
        public string SonDogrulamaMesaji { get; set; }
    }
}
