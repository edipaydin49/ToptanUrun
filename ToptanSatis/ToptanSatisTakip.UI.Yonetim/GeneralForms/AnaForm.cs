// =============================================================================
// DOSYA   : AnaForm.cs
// KATMAN  : ToptanSatisTakip.UI.Yonetim / GeneralForms
// AMAÇ    : Yönetim konsolunun ana kabuğu (shell). GirisForm'da kimliği
//           doğrulanan kullanıcı burada karşılanır; ribbon butonları,
//           ToptanSatisTakip.UI.Win'de ZATEN VAR OLAN sistem-yönetimi
//           formlarını (Kurum Bilgileri, Şube/Kullanıcı/Rol kartları,
//           Kullanıcı Birim Yetkileri, Mail/Kullanıcı/e-Fatura API/Mesaj-SMS
//           Parametreleri, Rapor Tasarımları, Hesap Planı, Muhasebe Fişleri,
//           İşlem Denetim İzi) proje referansı üzerinden doğrudan açar — bu
//           formların Yönetim tarafında bir kopyası YOKTUR, satış/operasyon
//           formlarının aksine sistem yönetimi UI.Win ile ortak kullanılır.
//
//           KullaniciId/KullaniciRolId/KullaniciParametreleri/SubeAdi static
//           alanları, Yönetim'e taşınan GeneralFunctions.cs/BaseListForm.cs
//           içindeki AnaForm.X referanslarının karşılığıdır (UI.Win'deki
//           AnaForm'un aynı statik sözleşmesi burada tekrarlanır).
// =============================================================================

using System.Collections.Generic;
using System.Windows.Forms;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.DashboardForms;
using ToptanSatisTakip.UI.Win.Forms.HesapPlaniForms;
using ToptanSatisTakip.UI.Win.Forms.KullaniciBirimYetkileriForms;
using ToptanSatisTakip.UI.Win.Forms.KullaniciForms;
using ToptanSatisTakip.UI.Win.Forms.MuhasebeFisiForms;
using ToptanSatisTakip.UI.Win.Forms.RaporForms;
using ToptanSatisTakip.UI.Win.Forms.RolForms;
using ToptanSatisTakip.UI.Win.Forms.SubeForms;
using ToptanSatisTakip.UI.Win.GeneralForms;
using ToptanSatisTakip.UI.Win.Show;
using ToptanSatisTakip.UI.Yonetim.Forms.SistemDurumuForms;

namespace ToptanSatisTakip.UI.Yonetim.GeneralForms
{
    public partial class AnaForm : RibbonForm
    {
        #region Static Değişkenler — UI.Win.GeneralForms.AnaForm ile aynı sözleşme

        public static long KullaniciId;
        public static string KullaniciAdi;
        public static long KullaniciRolId;
        public static string KullaniciRolAdi;
        public static string SubeAdi = "Merkez Şube";
        public static string KurumAdi;

        public static KullaniciParametreS KullaniciParametreleri = new KullaniciParametreS();
        public static IEnumerable<RolYetkileri> RolYetkileri;

        #endregion

        public AnaForm()
        {
            InitializeComponent();
            EventsLoad();
        }

        private void EventsLoad()
        {
            foreach (BarItem item in ribbonControl.Items)
                item.ItemClick += Button_ItemClick;

            Load += AnaForm_Load;
            FormClosing += AnaForm_FormClosing;
        }

        private void AnaForm_Load(object sender, System.EventArgs e)
        {
            Text = $"ToptanSatiş — Yönetim   ({KullaniciAdi} — {KullaniciRolAdi})";
            KullaniciParametreleriYukle();

            // Girişten hemen sonra genel bakış (KPI özeti) otomatik açılır —
            // Yönetim Paneli'ne giren admin, hiçbir şeye tıklamadan sistemin
            // güncel durumunu (aylık satış, kritik stok, vadesi geçen alacak,
            // bekleyen sipariş) görür.
            new DashboardForm().Show(this);
        }

        /// <summary>
        /// KullaniciParametreleri'ni (grid renkleri vb.) KullaniciId'ye ait
        /// kayıttan yükler — UI.Win.GeneralForms.AnaForm.KullaniciParametreleriYukle()
        /// ile birebir aynı mantık.
        /// </summary>
        private static void KullaniciParametreleriYukle()
        {
            using (var bll = new KullaniciParametreBll())
            {
                KullaniciParametreleri = (KullaniciParametreS)bll.Single(x => x.KullaniciId == KullaniciId)
                    ?? new KullaniciParametreS();
            }
        }

        private void AnaForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (Messages.HayirSeciliEvetHayir(
                    "Yönetim konsolundan çıkmak istiyor musunuz?", "Çıkış Onayı") == DialogResult.Yes)
                Application.ExitThread();
            else
                e.Cancel = true;
        }

        private void Button_ItemClick(object sender, ItemClickEventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;

            if (e.Item == btnGenelBakis)
                new DashboardForm().ShowDialog();
            else if (e.Item == btnSistemDurumu)
                new SistemDurumuForm().ShowDialog();
            else if (e.Item == btnKurumBilgileri)
                ShowEditForms<KurumBilgileriEditForm>.ShowDialogEditForms();
            else if (e.Item == btnSubeKartlari)
                ShowListForms<SubeListForm>.ShowDialogListForm();
            else if (e.Item == btnKullaniciKartlari)
                ShowListForms<KullaniciListForm>.ShowDialogListForm();
            else if (e.Item == btnRolKartlari)
                ShowListForms<RolListForm>.ShowDialogListForm();
            else if (e.Item == btnKullaniciBirimYetkileri)
                ShowListForms<KullaniciBirimYetkileriListForm>.ShowDialogListForm();
            else if (e.Item == btnMailParametreleri)
                ShowEditForms<MailParametreEditForm>.ShowDialogEditForms();
            else if (e.Item == btnKullaniciParametreleri)
                ShowEditForms<KullaniciParametreEditForm>.ShowDialogEditForms();
            else if (e.Item == btnRaporTasarimlari)
                ShowListForms<RaporListForm>.ShowDialogListForm();
            else if (e.Item == btnIslemDenetimIzi)
                ShowListForms<IslemGunluguListForm>.ShowDialogListForm();
            else if (e.Item == btnHesapPlani)
                ShowListForms<HesapPlaniListForm>.ShowDialogListForm();
            else if (e.Item == btnMuhasebeFisleri)
                ShowListForms<MuhasebeFisiListForm>.ShowDialogListForm();
            else if (e.Item == btnEFaturaApiAyarlari)
                ShowEditForms<EFaturaApiAyarlariEditForm>.ShowDialogEditForms();
            else if (e.Item == btnMesajAyarlari)
                ShowEditForms<MesajAyarlariEditForm>.ShowDialogEditForms();
            else if (e.Item == btnCikis)
                Close();

            Cursor.Current = Cursors.Default;
        }
    }
}
