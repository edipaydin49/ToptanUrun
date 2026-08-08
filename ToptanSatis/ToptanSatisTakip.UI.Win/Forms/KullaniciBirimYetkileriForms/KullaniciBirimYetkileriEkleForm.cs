// =============================================================================
// DOSYA   : KullaniciBirimYetkileriEkleForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / KullaniciBirimYetkileriForms
// AMAÇ    : KullaniciBirimYetkileriListForm'daki "Yeni Ekle" butonundan açılan,
//           bir kullanıcıya belirli bir kart türü için belirli bir şube
//           erişim yetkisi tanımlayan dialog. BaseEditForm türevi DEĞİLDİR —
//           TarihAraligiSecForm/StokHareketEkleForm ile aynı bağımsız
//           XtraForm deseninde, düz Tamam/İptal akışıyla yazıldı.
// =============================================================================

using System;
using System.Linq;
using DevExpress.XtraEditors;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.KullaniciForms;
using ToptanSatisTakip.UI.Win.Forms.SubeForms;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.KullaniciBirimYetkileriForms
{
    public partial class KullaniciBirimYetkileriEkleForm : XtraForm
    {
        /// <summary>Tamam'a basılınca doldurulan sonuç nesnesi.</summary>
        public KullaniciBirimYetkileri Sonuc { get; private set; }

        public KullaniciBirimYetkileriEkleForm()
        {
            InitializeComponent();
            Text = "Şube Yetkisi Ekle";

            txtKullanici.Id = null;
            txtKullanici.EditValue = null;
            txtKullanici.ButtonClick += (s, e) => KullaniciSec();
            txtKullanici.DoubleClick += (s, e) => KullaniciSec();
            txtKullanici.KeyDown += (s, e) => { if (e.KeyCode == System.Windows.Forms.Keys.F4) KullaniciSec(); };

            cmbKartTuru.Properties.Items.Clear();
            foreach (KartTuru kartTuru in Enum.GetValues(typeof(KartTuru)).Cast<KartTuru>()
                         .OrderBy(x => x.ToName()))
                cmbKartTuru.Properties.Items.Add(kartTuru.ToName());
            cmbKartTuru.EditValue = cmbKartTuru.Properties.Items.Count > 0
                ? cmbKartTuru.Properties.Items[0] : null;

            txtSube.Id = null;
            txtSube.EditValue = null;
            txtSube.ButtonClick += (s, e) => SubeSec();
            txtSube.DoubleClick += (s, e) => SubeSec();
            txtSube.KeyDown += (s, e) => { if (e.KeyCode == System.Windows.Forms.Keys.F4) SubeSec(); };

            btnTamam.Click += (s, e) => Tamam();
            btnIptal.Click += (s, e) => Close();
        }

        private void KullaniciSec()
        {
            var entity = ShowListForms<KullaniciListForm>.ShowDialogListForm(KartTuru.Kullanici, txtKullanici.Id);
            if (entity == null) return;
            txtKullanici.Id = entity.Id;
            txtKullanici.EditValue = ((KullaniciL)entity).Adi + " " + ((KullaniciL)entity).Soyadi;
        }

        private void SubeSec()
        {
            var entity = ShowListForms<SubeListForm>.ShowDialogListForm(KartTuru.Sube, txtSube.Id);
            if (entity == null) return;
            txtSube.Id = entity.Id;
            txtSube.EditValue = ((SubeL)entity).SubeAdi;
        }

        private void Tamam()
        {
            if (txtKullanici.Id == null)
            {
                Messages.SecimHataMesaji("Kullanıcı");
                return;
            }
            if (txtSube.Id == null)
            {
                Messages.SecimHataMesaji("Şube");
                return;
            }

            var kartTuru = (cmbKartTuru.EditValue?.ToString() ?? string.Empty).GetEnum<KartTuru>();

            Sonuc = new KullaniciBirimYetkileri
            {
                KullaniciId = txtKullanici.Id.Value,
                KartTuru = kartTuru,
                SubeId = txtSube.Id
            };

            DialogResult = System.Windows.Forms.DialogResult.OK;
            Close();
        }
    }
}
