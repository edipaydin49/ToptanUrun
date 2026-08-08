using System;
using System.Windows.Forms;
using ToptanSatisTakip.Data.Contexts;

namespace ToptanSatisTakip.UI.Yonetim
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                using (var ctx = new ToptanSatisContext())
                    ctx.Database.Initialize(force: false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Veritabanı bağlantısı kurulamadı:\n\n" + ex.Message,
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
