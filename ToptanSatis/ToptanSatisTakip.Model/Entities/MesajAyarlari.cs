using System.ComponentModel.DataAnnotations;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    /// <summary>
    /// WhatsApp/SMS ödeme hatırlatma ayarları. Sistemde tek kayıt bulunur
    /// (EFaturaApiAyarlari/MailParametre/KurumBilgileri ile aynı singleton
    /// desen). Gerçek bir SMS/WhatsApp API sağlayıcısı (Twilio, Netgsm vb.)
    /// entegre edilene kadar Bll.Interfaces.IMesajGonderici sadece bir stub
    /// döndürür — bu ekran ve MesajGondericiStub, ileride gerçek bir
    /// implementasyon takılacak şekilde tasarlanmıştır (bkz. IMesajGonderici
    /// dosya başı yorumu, e-Fatura entegrasyonundaki AYNI desen).
    /// </summary>
    public class MesajAyarlari : BaseEntity
    {
        /// <summary>Bilgi amaçlı — örn. "Twilio", "Netgsm", "İleti Merkezi".</summary>
        [StringLength(50)]
        public string Saglayici { get; set; }

        /// <summary>Crypto.Encrypt ile şifreli saklanır (bkz. MailParametre.Sifre ile aynı yöntem).</summary>
        [StringLength(500)]
        public string ApiAnahtari { get; set; }

        [StringLength(20)]
        public string GonderenNumara { get; set; }

        /// <summary>false ise "Gönder" butonu pasif kalır — sadece önizleme/kopyalama yapılabilir.</summary>
        public bool Aktif { get; set; }

        /// <summary>
        /// {CariAdi}/{FaturaNo}/{Tutar}/{Vade} placeholder'larını içerebilir —
        /// bkz. MesajAyarlariBll.MesajOlustur(). Boşsa VarsayilanSablon kullanılır.
        /// </summary>
        [StringLength(1000)]
        public string SablonMetni { get; set; }
    }
}
