// =============================================================================
// DOSYA   : SistemDurumuForm.cs
// KATMAN  : ToptanSatisTakip.UI.Yonetim / Forms / SistemDurumuForms
// AMAÇ    : Yönetim Paneli'ne özel, kodda başka hiçbir yerde karşılığı
//           olmayan yeni bir tanı (diagnostic) ekranı. Veritabanı bağlantı
//           durumunu CANLI test eder, veritabanı boyutunu ve temel kayıt
//           sayılarını (Şube/Kullanıcı/Cari/Stok/bugünkü işlem) gösterir.
//           Salt okunur — "Yenile" butonuyla değerler yeniden hesaplanır.
// NEDEN RAW SQL: Veritabanı boyutu ve canlı bağlantı testi EF/LINQ ile
//           doğal olarak ifade edilemeyen bilgiler (sys.database_files
//           sistem kataloğu) — bu iki metrik için, kod tabanında ilk kez,
//           doğrudan System.Data.SqlClient kullanılır. Diğer tüm sayılar
//           (Şube/Kullanıcı/Cari/Stok/İşlem) mevcut Bll sınıfları üzerinden,
//           kod tabanının geri kalanıyla tutarlı biçimde LINQ ile alınır.
// =============================================================================

using System;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using ToptanSatisTakip.Bll.Functions;
using ToptanSatisTakip.Bll.General;

namespace ToptanSatisTakip.UI.Yonetim.Forms.SistemDurumuForms
{
    public partial class SistemDurumuForm : XtraForm
    {
        public SistemDurumuForm()
        {
            InitializeComponent();
            Text = "Sistem Durumu";

            btnYenile.Click += (s, e) => Yenile();
            Load += (s, e) => Yenile();
        }

        private void Yenile()
        {
            Cursor.Current = Cursors.WaitCursor;
            try
            {
                lblSubeSayisiDeger.Text = new SubeBll().List(x => true).Count().ToString();
                lblKullaniciSayisiDeger.Text = new KullaniciBll().List(x => x.Durum).Count().ToString();
                lblCariSayisiDeger.Text = new CariBll().List(x => true).Count().ToString();
                lblStokSayisiDeger.Text = new StokBll().List(x => true).Count().ToString();

                var bugun = DateTime.Today;
                lblBugunkuIslemDeger.Text = new IslemGunluguBll()
                    .Listele(x => x.Tarih >= bugun)
                    .Count()
                    .ToString();

                VeritabaniTanisiYap();
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        /// <summary>
        /// Bağlantıyı canlı açar, sistem kataloğundan veritabanı boyutunu
        /// okur ve sunucu/veritabanı adını (şifre hariç) gösterir. Bağlantı
        /// başarısız olursa hata mesajı kırmızı olarak gösterilir — form
        /// çökmez, diğer alanlar boş kalır.
        /// </summary>
        private void VeritabaniTanisiYap()
        {
            var baglantiDizesi = GeneralFunctions.GetConnectionString();

            string sunucuAdi = "—", veritabaniAdi = "—";
            try
            {
                var builder = new SqlConnectionStringBuilder(baglantiDizesi);
                sunucuAdi = builder.DataSource;
                veritabaniAdi = builder.InitialCatalog;
            }
            catch
            {
                // Bağlantı dizesi ayrıştırılamazsa sunucu/veritabanı adı "—" kalır.
            }
            lblSunucuBilgisi.Text = string.Format("Sunucu / Veritabanı: {0} / {1}", sunucuAdi, veritabaniAdi);

            var surum = Assembly.GetExecutingAssembly().GetName().Version;
            lblSurumBilgisi.Text = "Uygulama Sürümü: " + surum;

            try
            {
                using (var baglanti = new SqlConnection(baglantiDizesi))
                {
                    baglanti.Open();

                    using (var komut = new SqlCommand(
                        "SELECT CAST(SUM(size) * 8.0 / 1024 AS DECIMAL(10,2)) FROM sys.database_files WHERE type = 0",
                        baglanti))
                    {
                        var sonuc = komut.ExecuteScalar();
                        var boyutMb = sonuc == null || sonuc == DBNull.Value ? 0m : (decimal)sonuc;
                        lblDbBoyutuDeger.Text = boyutMb.ToString("N2") + " MB";
                    }
                }

                lblBaglantiDurumu.Text = "Veritabanı Bağlantısı: Bağlı";
                lblBaglantiDurumu.ForeColor = System.Drawing.Color.DarkGreen;
            }
            catch (Exception ex)
            {
                lblDbBoyutuDeger.Text = "—";
                lblBaglantiDurumu.Text = "Veritabanı Bağlantısı: HATA — " + ex.Message;
                lblBaglantiDurumu.ForeColor = System.Drawing.Color.Firebrick;
            }
        }
    }
}
