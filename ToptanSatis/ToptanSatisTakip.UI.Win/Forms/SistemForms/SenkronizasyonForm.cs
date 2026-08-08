// =============================================================================
// DOSYA   : SenkronizasyonForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / SistemForms
// AMAÇ    : (a) Bulut (merkezi) veritabanı bağlantı bilgilerini kullanıcının
//           kendisinin girip kaydetmesi, (b) yerel veritabanında biriken
//           senkronize edilmemiş kayıtları MANUEL "Buluta Aktar" butonuyla
//           buluta göndermesi için tek ekran.
//
//           Bağlantı bilgisi boş bırakılırsa (varsayılan durum) sistem
//           tamamen local çalışmaya devam eder — bkz. SenkronizasyonBll.
//           Otomatik arka plan senkronu YOKTUR, sadece bu ekrandaki
//           "Buluta Aktar" butonu ile tetiklenir.
// =============================================================================

using System;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using ToptanSatisTakip.Bll.Functions;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.Common.Message;
using WinGeneralFunctions = ToptanSatisTakip.UI.Win.Functions.GeneralFunctions;

namespace ToptanSatisTakip.UI.Win.Forms.SistemForms
{
    public partial class SenkronizasyonForm : XtraForm
    {
        public SenkronizasyonForm()
        {
            InitializeComponent();
            Text = "Bulut Senkronizasyonu";

            cmbYetkilendirme.Properties.Items.Clear();
            cmbYetkilendirme.Properties.Items.Add(YetkilendirmeTuru.SqlServer.ToName());
            cmbYetkilendirme.Properties.Items.Add(YetkilendirmeTuru.Windows.ToName());

            MevcutAyarlariYukle();

            btnBaglantiTest.Click += (s, e) => BaglantiTest();
            btnKaydet.Click += (s, e) => Kaydet();
            btnBulutaAktar.Click += (s, e) => BulutaAktar();
            btnKapat.Click += (s, e) => Close();
        }

        /// <summary>
        /// app.config'te kayıtlı bulut bağlantı dizesini okuyup alanları
        /// doldurur. Şifre GÜVENLİK gereği asla geri gösterilmez — kullanıcı
        /// değiştirmek isterse yeniden girer.
        /// </summary>
        private void MevcutAyarlariYukle()
        {
            var mevcut = WinGeneralFunctions.GetBulutConnectionString();

            if (string.IsNullOrWhiteSpace(mevcut))
            {
                cmbYetkilendirme.EditValue = YetkilendirmeTuru.SqlServer.ToName();
                return;
            }

            try
            {
                var builder = new SqlConnectionStringBuilder(mevcut);
                txtSunucu.Text = builder.DataSource;
                txtVeritabani.Text = builder.InitialCatalog;
                txtKullaniciAdi.Text = builder.UserID;
                cmbYetkilendirme.EditValue = builder.IntegratedSecurity
                    ? YetkilendirmeTuru.Windows.ToName()
                    : YetkilendirmeTuru.SqlServer.ToName();
            }
            catch
            {
                cmbYetkilendirme.EditValue = YetkilendirmeTuru.SqlServer.ToName();
            }
        }

        private YetkilendirmeTuru SecilenYetkilendirme()
            => (cmbYetkilendirme.EditValue?.ToString() ?? string.Empty).GetEnum<YetkilendirmeTuru>();

        private void BaglantiTest()
        {
            if (string.IsNullOrWhiteSpace(txtSunucu.Text))
            {
                Messages.HataliVeriMesaji("Sunucu Adresi");
                return;
            }

            var basarili = WinGeneralFunctions.BulutBaglantiKontrolu(
                txtSunucu.Text.Trim(),
                txtKullaniciAdi.Text.ConvertToSecureString(),
                txtSifre.Text.ConvertToSecureString(),
                SecilenYetkilendirme(),
                genelMesajVer: false);

            if (basarili)
                Messages.BilgiMesaji("Bulut sunucusuna bağlantı başarılı.");
        }

        private void Kaydet()
        {
            if (string.IsNullOrWhiteSpace(txtSunucu.Text))
            {
                Messages.HataliVeriMesaji("Sunucu Adresi");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtVeritabani.Text))
            {
                Messages.HataliVeriMesaji("Veritabanı Adı");
                return;
            }

            WinGeneralFunctions.CreateBulutConnectionString(
                txtVeritabani.Text.Trim(),
                txtSunucu.Text.Trim(),
                txtKullaniciAdi.Text.ConvertToSecureString(),
                txtSifre.Text.ConvertToSecureString(),
                SecilenYetkilendirme());

            Messages.BilgiMesaji("Bulut bağlantı ayarları kaydedildi.");
        }

        private void BulutaAktar()
        {
            var bulutConnectionString = WinGeneralFunctions.GetBulutConnectionString();

            if (string.IsNullOrWhiteSpace(bulutConnectionString))
            {
                Messages.UyariMesaji("Önce bulut bağlantı ayarlarını girip \"Kaydet\" ile kaydediniz.");
                return;
            }

            if (Messages.EvetSeciliEvetHayir(
                "Yerel veritabanındaki henüz senkronize edilmemiş tüm kayıtlar buluta aktarılacak. Devam edilsin mi?",
                "Buluta Aktar") != System.Windows.Forms.DialogResult.Yes)
                return;

            memoSonuc.Text = string.Empty;
            Cursor.Current = Cursors.WaitCursor;
            btnBulutaAktar.Enabled = false;

            try
            {
                var sonuclar = SenkronizasyonBll.VeriAktar(
                    WinGeneralFunctions.GetConnectionString(),
                    bulutConnectionString);

                if (sonuclar.Count == 0)
                {
                    memoSonuc.Text = "Aktarılacak yeni kayıt bulunmuyor — her şey zaten senkronize.";
                }
                else
                {
                    var toplamBasarili = sonuclar.Sum(x => x.Basarili);
                    var toplamHatali = sonuclar.Sum(x => x.Hatali);

                    memoSonuc.Text = $"Toplam: {toplamBasarili} kayıt aktarıldı, {toplamHatali} kayıt hatalı." +
                        Environment.NewLine + Environment.NewLine +
                        string.Join(Environment.NewLine, sonuclar.Select(x =>
                            x.Hatali > 0
                                ? $"{x.TabloAdi}: {x.Basarili} başarılı, {x.Hatali} HATALI"
                                : $"{x.TabloAdi}: {x.Basarili} başarılı"));
                }
            }
            catch (Exception ex)
            {
                memoSonuc.Text = "Aktarım sırasında beklenmeyen bir hata oluştu:" + Environment.NewLine + ex.Message;
            }
            finally
            {
                Cursor.Current = Cursors.Default;
                btnBulutaAktar.Enabled = true;
            }
        }
    }
}
