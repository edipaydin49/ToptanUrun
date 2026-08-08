using DevExpress.XtraEditors;
using System.Windows.Forms;

namespace ToptanSatisTakip.Common.Message
{
    public class Messages
    {
        // ── Temel Mesaj Tipleri ──────────────────────────────────────────────────

        public static void HataMesaji(string hataMesaji)
        {
            XtraMessageBox.Show(hataMesaji, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void UyariMesaji(string uyariMesaji)
        {
            XtraMessageBox.Show(uyariMesaji, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void BilgiMesaji(string bilgiMesaji)
        {
            XtraMessageBox.Show(bilgiMesaji, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ── Onay Diyalogları ────────────────────────────────────────────────────

        public static DialogResult EvetSeciliEvetHayir(string mesaj, string baslik)
        {
            return XtraMessageBox.Show(mesaj, baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
        }

        public static DialogResult HayirSeciliEvetHayir(string mesaj, string baslik)
        {
            return XtraMessageBox.Show(mesaj, baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        }

        public static DialogResult EvetSeciliEvetHayirIptal(string mesaj, string baslik)
        {
            return XtraMessageBox.Show(mesaj, baslik, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
        }

        // ── Genel CRUD Mesajları ─────────────────────────────────────────────────

        public static DialogResult SilMesaj(string kartAdi)
        {
            return HayirSeciliEvetHayir(
                string.Format("Seçtiğiniz {0} silinecektir. Onaylıyor musunuz?", kartAdi),
                "Silme Onayı");
        }

        public static DialogResult KayitMesaj()
        {
            return EvetSeciliEvetHayir("Yapılan değişiklikler kaydedilsin mi?", "Kayıt Onayı");
        }

        public static DialogResult KapanisMesaj()
        {
            return EvetSeciliEvetHayirIptal("Yapılan değişiklikler kaydedilsin mi?", "Çıkış Onayı");
        }

        public static DialogResult IptalMesaj(string kartAdi)
        {
            return HayirSeciliEvetHayir(
                string.Format("Seçtiğiniz {0} iptal edilecektir. Onaylıyor musunuz?", kartAdi),
                "İptal Onayı");
        }

        public static DialogResult IptalGeriAlMesaj(string kartAdi)
        {
            return HayirSeciliEvetHayir(
                string.Format("Seçtiğiniz {0} için uygulanan iptal işlemi geri alınacaktır. Onaylıyor musunuz?", kartAdi),
                "İptal Geri Al Onayı");
        }

        // ── Uyarı Mesajları ──────────────────────────────────────────────────────

        public static void KartSecmemeUyariMesaji()
        {
            UyariMesaji("Lütfen bir kayıt seçiniz.");
        }

        public static void MukerrerKayitHataMesaji(string alanAdi)
        {
            HataMesaji(string.Format("Girmiş olduğunuz '{0}' daha önce kullanılmıştır.", alanAdi));
        }

        public static void HataliVeriMesaji(string alanAdi)
        {
            HataMesaji(string.Format("'{0}' alanına geçerli bir değer giriniz.", alanAdi));
        }

        public static void SecimHataMesaji(string alanAdi)
        {
            HataMesaji(string.Format("'{0}' seçimi yapmalısınız.", alanAdi));
        }

        public static void KartBulunamadiMesaji(string kartTuru)
        {
            UyariMesaji(string.Format("İşlem yapılabilecek {0} bulunamadı.", kartTuru));
        }

        public static void TabloEksikBilgiMesaji(string tabloAdi)
        {
            UyariMesaji(string.Format("'{0}' tablosunda eksik bilgi girişi var. Lütfen kontrol ediniz.", tabloAdi));
        }
        public static DialogResult TabloExportMesaji(string dosyaFormati)
        {
            return EvetSeciliEvetHayir($"İlgili Tablo, {dosyaFormati} Formati Olarak Dışarı Aktarılacaktır.Onaylıyor Musunuz?", "Aktarım Onay");
        }

        public static void IptalHareketSilinemezMesaji()
        {
            HataMesaji("İptal edilen hareketler silinemez.");
        }

        // ── Dışa Aktarım ────────────────────────────────────────────────────────

        public static DialogResult TabloExportMesaj(string dosyaFormati)
        {
            return EvetSeciliEvetHayir(
                string.Format("İlgili tablo {0} formatında dışa aktarılacaktır. Onaylıyor musunuz?", dosyaFormati),
                "Dışa Aktarım Onayı");
        }

        // ── Rapor ────────────────────────────────────────────────────────────────

        public static DialogResult RaporuTasarimaGonderMesaj()
        {
            return HayirSeciliEvetHayir("Rapor tasarım görünümünde açılacaktır. Onaylıyor musunuz?", "Onay");
        }

        public static DialogResult RaporKapatMesaj()
        {
            return HayirSeciliEvetHayir("Rapor kapatılacaktır. Onaylıyor musunuz?", "Onay");
        }

        // ── Kullanıcı / Sistem ───────────────────────────────────────────────────

        public static DialogResult EmailGonderimOnayi()
        {
            return HayirSeciliEvetHayir(
                "Kullanıcı şifresi sıfırlanarak bilgileri içeren yeni bir e-posta gönderilecektir. Onaylıyor musunuz?",
                "E-posta Gönderim Onayı");
        }

        // ── Toptan Satış'a Özgü Mesajlar ─────────────────────────────────────────

        public static void StokYetersizMesaji(string stokAdi)
        {
            UyariMesaji(string.Format("'{0}' için yeterli stok bulunmamaktadır.", stokAdi));
        }

        public static void FiyatListesiSecilmediMesaji()
        {
            UyariMesaji("Lütfen bir fiyat listesi seçiniz.");
        }

        public static void KrediLimitiAsildiMesaji(string cariAdi)
        {
            UyariMesaji(string.Format("'{0}' carisinin kredi limiti aşılmaktadır. Lütfen kontrol ediniz.", cariAdi));
        }

        /// <summary>
        /// Kâr marjı erken uyarısı — satış fiyatı Stok.AlisFiyati'nin (güncel
        /// maliyet) altına girildiğinde kaydetmeden önce sorulur. Varsayılan
        /// buton "Hayır" (HayirSeciliEvetHayir) — yanlışlıkla zararına satışı
        /// önlemek amaçlı bir uyarı olduğundan varsayılan seçim güvenli tarafta.
        /// </summary>
        public static DialogResult KarMarjiAltindaSatisMesaj(string detay)
        {
            return HayirSeciliEvetHayir(
                string.Format(
                    "Aşağıdaki kalem(ler) maliyetin altında satılıyor:\n\n{0}\n\nYine de kaydetmek istiyor musunuz?",
                    detay),
                "Kâr Marjı Uyarısı");
        }

        public static DialogResult SiparisOnayMesaj(string siparisNo)
        {
            return EvetSeciliEvetHayir(
                string.Format("{0} numaralı sipariş onaylanacaktır. Onaylıyor musunuz?", siparisNo),
                "Sipariş Onayı");
        }

        public static DialogResult FaturaIptalMesaj(string faturaNo)
        {
            return HayirSeciliEvetHayir(
                string.Format("{0} numaralı fatura iptal edilecektir. Bu işlem geri alınamaz. Onaylıyor musunuz?", faturaNo),
                "Fatura İptal Onayı");
        }

        public static void IrsaliyeFaturalandiMesaji(string irsaliyeNo)
        {
            UyariMesaji(string.Format("{0} numaralı irsaliye zaten faturalanmıştır.", irsaliyeNo));
        }

        public static void OdemeBelgesiSilinemezMesaji(bool dahaSonraIslemGormus)
        {
            UyariMesaji(dahaSonraIslemGormus
                ? "Ödeme belgesinin daha sonra işlem görmüş hareketleri bulunmaktadır. Belge silinemez."
                : "Ödeme belgesinin işlem görmüş hareketleri bulunmaktadır. Belge silinemez.");
        }

        public static DialogResult DepoTransferOnayMesaj(string kaynakDepo, string hedefDepo)
        {
            return EvetSeciliEvetHayir(
                string.Format("Stok '{0}' deposundan '{1}' deposuna transfer edilecektir. Onaylıyor musunuz?", kaynakDepo, hedefDepo),
                "Transfer Onayı");
        }

        public static void TedarikciSecilmediMesaji()
        {
            UyariMesaji("Lütfen bir tedarikçi seçiniz.");
        }

        public static void MusteriSecilmediMesaji()
        {
            UyariMesaji("Lütfen bir müşteri seçiniz.");
        }
    }
}
