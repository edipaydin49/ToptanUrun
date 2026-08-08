using System;
using System.Windows.Forms;
using ToptanSatisTakip.Data.Contexts;

namespace ToptanSatisTakip.UI.Win
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            // Daha önce hiçbir global hata yakalayıcı yoktu — GirisForm'dan
            // sonra AnaForm oluşturulurken (veya herhangi bir ribbon olayında)
            // fırlayan bir exception, kullanıcıya HİÇBİR mesaj göstermeden
            // uygulamayı sessizce kapatıyordu (Application.Run(...) try/catch
            // içinde değildi, ThreadException/UnhandledException handler'ı da
            // yoktu). UI thread'deki hatalar için ThreadException, diğer
            // thread'lerdeki hatalar için AppDomain.UnhandledException.
            Application.ThreadException += (s, e) =>
                MessageBox.Show(
                    "Beklenmeyen bir hata oluştu:\n\n" + e.Exception,
                    "Uygulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);

            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
                MessageBox.Show(
                    "Beklenmeyen bir hata oluştu (uygulama kapanacak):\n\n" + e.ExceptionObject,
                    "Kritik Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                // BaseDbContext static constructor SetInitializer'ı zaten çağırıyor
                // force: true ile migration'ı zorla uygula
                using (var ctx = new ToptanSatisContext())
                    ctx.Database.Initialize(force: true);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Veritabanı bağlantısı kurulamadı:\n\n" + ex.Message +
                    "\n\nSunucu: DESKTOP-054R0R7\nDatabase: ToptanSatisDb",
                    "Bağlantı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            using (var giris = new GeneralForms.GirisForm())
            {
                if (giris.ShowDialog() != DialogResult.OK) return;
            }

            Application.Run(new GeneralForms.AnaForm());
        }
    }
}






//using System;
//using System.Windows.Forms;
//using ToptanSatisTakip.Data.Contexts;

//namespace ToptanSatisTakip.UI.Win
//{
//    static class Program
//    {
//        [STAThread]
//        static void Main()
//        {
//            Application.EnableVisualStyles();
//            Application.SetCompatibleTextRenderingDefault(false);

//            try
//            {
//                // BaseDbContext static constructor SetInitializer'ı zaten çağırıyor
//                // force: true ile migration'ı zorla uygula
//                using (var ctx = new ToptanSatisContext())
//                    ctx.Database.Initialize(force: true);
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show(
//                    "Veritabanı bağlantısı kurulamadı:\n\n" + ex.Message +
//                    "\n\nSunucu: DESKTOP-054R0R7\nDatabase: ToptanSatisDb",
//                    "Bağlantı Hatası",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Error);
//                return;
//            }

//            Application.Run(new GeneralForms.GirisForm());
//        }
//    }
//}

