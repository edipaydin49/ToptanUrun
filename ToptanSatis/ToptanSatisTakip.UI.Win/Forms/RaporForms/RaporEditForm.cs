// =============================================================================
// DOSYA   : RaporEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / RaporForms
// AMAÇ    : Kullanıcı tanımlı rapor tasarımı kartı. "Rapor Tasarla" butonu
//           DevExpress'in yerleşik uçkullanıcı rapor tasarımcısını
//           (ReportDesignTool) açar; tasarlanan XtraReport düzeni XML olarak
//           Rapor.Dosya (byte[]) alanına serileştirilip kaydedilir.
// =============================================================================

using System;
using System.IO;
using System.Reflection;
using DevExpress.XtraEditors;
using DevExpress.XtraReports.UI;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;

namespace ToptanSatisTakip.UI.Win.Forms.RaporForms
{
    public partial class RaporEditForm : BaseEditForm
    {
        /// <summary>
        /// Kaydedilecek rapor düzeni — "Rapor Tasarla" ile güncellenir,
        /// GuncelNesneOlustur() içinde entity.Dosya alanına yazılır.
        /// </summary>
        private byte[] _dosya;

        public RaporEditForm()
        {
            InitializeComponent();
            bll = new RaporBll(this);
            kartTuru = KartTuru.RaporTasarim;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Rapor Tasarımı";

            cmbRaporTuru.Properties.Items.Clear();
            foreach (var item in EnumFunctions.GetEnumList<KartTuru>())
                cmbRaporTuru.Properties.Items.Add(item.Value);

            cmbRaporBolumTuru.Properties.Items.Clear();
            foreach (var item in EnumFunctions.GetEnumList<RaporBolumTuru>())
                cmbRaporBolumTuru.Properties.Items.Add(item.Value);

            btnTasarla.Click += (s, e) => RaporTasarla();

            EventsLoad();
        }

        protected internal override void Yukle()
        {
            while (true)
            {
                if (BaseIslemTuru == IslemTuru.EntityInsert)
                {
                    oldEntity = new Rapor();
                    id = BaseIslemTuru.IdOlustur((Rapor)oldEntity);
                    txtKod.Text = ((RaporBll)bll).YeniKodVer();
                    tglDurum.IsOn = true;
                    txtRaporAdi.Text = string.Empty;
                    cmbRaporTuru.EditValue = KartTuru.KullaniciTanimliRapor.ToName();
                    cmbRaporBolumTuru.EditValue = RaporBolumTuru.GenelRaporlar.ToName();
                    txtAciklama.Text = string.Empty;
                    _dosya = BosRaporDosyasi();
                }
                else
                {
                    oldEntity = ((RaporBll)bll).Single(FilterFunctions.Filter<Rapor>(id));
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    NesneyiKontrollereBagla();
                }
                break;
            }
        }

        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;
            var e = (Rapor)oldEntity;
            txtKod.Text = e.Kod;
            txtRaporAdi.Text = e.RaporAdi;
            cmbRaporTuru.EditValue = e.RaporTuru.ToName();
            cmbRaporBolumTuru.EditValue = e.RaporBolumTuru.ToName();
            txtAciklama.Text = e.Aciklama;
            tglDurum.IsOn = e.Durum;
            _dosya = e.Dosya;
        }

        protected override void GuncelNesneOlustur()
        {
            var raporTuruStr = cmbRaporTuru.EditValue?.ToString() ?? string.Empty;
            var raporBolumTuruStr = cmbRaporBolumTuru.EditValue?.ToString() ?? string.Empty;

            currentEntity = new Rapor
            {
                Id = id,
                Kod = txtKod.Text,
                RaporAdi = txtRaporAdi.Text,
                RaporTuru = raporTuruStr.GetEnum<KartTuru>(),
                RaporBolumTuru = raporBolumTuruStr.GetEnum<RaporBolumTuru>(),
                Aciklama = txtAciklama.Text,
                Dosya = _dosya ?? BosRaporDosyasi(),
                Durum = tglDurum.IsOn
            };
            ButonEnabledDurumu();
        }

        protected override bool EntityInsert()
            => ((RaporBll)bll).Insert(currentEntity, x => x.Kod == currentEntity.Kod);

        protected override bool EntityUpdate()
            => ((RaporBll)bll).Update(oldEntity, currentEntity,
                x => x.Kod == currentEntity.Kod && x.Id != currentEntity.Id);

        /// <summary>
        /// Mevcut rapor düzenini (varsa) DevExpress uçkullanıcı rapor
        /// tasarımcısında açar; kullanıcı düzeni kapattığında güncel
        /// XML çıktısı _dosya alanına yazılır (Kaydet ile kalıcı hale gelir).
        /// </summary>
        private void RaporTasarla()
        {
            var report = new XtraReport();

            if (_dosya != null && _dosya.Length > 0)
            {
                try
                {
                    using (var ms = new MemoryStream(_dosya))
                        report.LoadLayoutFromXml(ms);
                }
                catch (Exception ex)
                {
                    // Kayıtlı Dosya alanı bozuk/boş XML içeriyorsa (örn. eski/
                    // hatalı bir kayıt) tasarımcıyı boş bir rapor düzeniyle aç —
                    // kullanıcının çalışması burada çökmesin.
                    XtraMessageBox.Show(
                        "Kayıtlı rapor düzeni okunamadı, boş bir düzenle açılıyor.\n\nDetay: " + ex.Message,
                        "Rapor Tasarımcısı", System.Windows.Forms.MessageBoxButtons.OK,
                        System.Windows.Forms.MessageBoxIcon.Warning);
                    report = new XtraReport();
                }
            }

            if (!UcKullaniciRaporTasarimciAc(report)) return;

            using (var ms = new MemoryStream())
            {
                report.SaveLayoutToXml(ms);
                _dosya = ms.ToArray();
            }
        }

        /// <summary>
        /// DevExpress uçkullanıcı rapor tasarımcısını (ReportDesignTool) geç
        /// bağlama (reflection) ile açar. Bu tip, DevExpress WinForms
        /// Reporting kurulumunun ayrı/opsiyonel bir bileşeni olan
        /// "End-User Report Designer" ile gelir — bu bileşen kurulu değilse
        /// derleme değil, yalnızca bu buton tıklanınca hata verir; kullanıcı
        /// bilgilendirilir, diğer tüm rapor işlevleri (kayıt, yazdırma)
        /// bundan etkilenmez.
        /// </summary>
        private static bool UcKullaniciRaporTasarimciAc(XtraReport report)
        {
            try
            {
                var assembly = Assembly.Load("DevExpress.XtraReports.v22.2.Extensions");
                var toolType = assembly.GetType("DevExpress.XtraReports.UserDesigner.ReportDesignTool", throwOnError: true);
                using (var tool = (IDisposable)Activator.CreateInstance(toolType, report))
                {
                    var designMethod = toolType.GetMethod("Design", Type.EmptyTypes);
                    designMethod.Invoke(tool, null);
                }
                return true;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(
                    "Uçkullanıcı rapor tasarımcısı bu bilgisayarda kullanılamıyor. " +
                    "DevExpress kurulumunuzda \"Reporting - End-User Report Designer\" " +
                    "bileşeninin kurulu olduğundan emin olun.\n\nDetay: " + ex.Message,
                    "Rapor Tasarımcısı", System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Warning);
                return false;
            }
        }

        private static byte[] BosRaporDosyasi()
        {
            using (var ms = new MemoryStream())
            {
                new XtraReport().SaveLayoutToXml(ms);
                return ms.ToArray();
            }
        }

        // Designer kontrolleri: myDataLayoutControl1, txtKod, txtRaporAdi,
        // cmbRaporTuru, cmbRaporBolumTuru (MyComboBoxEdit), txtAciklama,
        // tglDurum, btnTasarla (MySimpleButton)
    }
}
