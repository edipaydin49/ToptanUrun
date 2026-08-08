// =============================================================================
// DOSYA   : BelgeEkleriForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / BaseForms
// AMAÇ    : Bir belgeye (Fatura, İrsaliye, Makbuz vb.) dosya/fotoğraf eki
//           yükleme, açma ve silme ekranı. Dosyalar diskte
//           [Uygulama Klasörü]\Ekler\ altında Guid tabanlı adlarla saklanır
//           (çakışma olmaz), orijinal dosya adı DosyaAdi alanında tutulur —
//           FileFunctions.cs'teki Sablon Dosyalari/Temp klasör deseniyle
//           aynı yaklaşım. KaynakTuru+KaynakId, hangi belgeye ait olduğunu
//           belirler (MuhasebeFisi.KaynakBelgeId ile aynı polimorfik desen).
// =============================================================================

using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.GeneralForms;

namespace ToptanSatisTakip.UI.Win.Forms.BaseForms
{
    public partial class BelgeEkleriForm : XtraForm
    {
        private static readonly string EklerKlasoru = Application.StartupPath + @"\Ekler";

        private readonly KartTuru _kaynakTuru;
        private readonly long _kaynakId;

        public BelgeEkleriForm(KartTuru kaynakTuru, long kaynakId, string baslikBilgisi)
        {
            InitializeComponent();
            Text = "Belge Ekleri — " + baslikBilgisi;

            _kaynakTuru = kaynakTuru;
            _kaynakId = kaynakId;

            btnEkle.Click += (s, e) => Ekle();
            btnAc.Click += (s, e) => Ac();
            btnSil.Click += (s, e) => Sil();
            btnKapat.Click += (s, e) => Close();

            Yenile();
        }

        private void Yenile()
        {
            grid.DataSource = new BelgeEkiBll().Listele(_kaynakTuru, _kaynakId).ToList();
        }

        private void Ekle()
        {
            using (var dlg = new OpenFileDialog { Title = "Eklenecek Dosyayı Seçin" })
            {
                if (dlg.ShowDialog() != DialogResult.OK) return;

                if (!Directory.Exists(EklerKlasoru))
                    Directory.CreateDirectory(EklerKlasoru);

                var diskAdi = Guid.NewGuid() + Path.GetExtension(dlg.FileName);
                var hedefYol = Path.Combine(EklerKlasoru, diskAdi);

                try
                {
                    File.Copy(dlg.FileName, hedefYol);
                }
                catch (Exception ex)
                {
                    Messages.HataMesaji(ex.Message);
                    return;
                }

                var entity = new BelgeEki
                {
                    KaynakTuru = _kaynakTuru,
                    KaynakId = _kaynakId,
                    DosyaAdi = Path.GetFileName(dlg.FileName),
                    DosyaYolu = diskAdi,
                    YuklemeTarihi = DateTime.Now,
                    KullaniciId = AnaForm.KullaniciId
                };

                if (!new BelgeEkiBll().InsertSingle(entity))
                {
                    File.Delete(hedefYol);
                    return;
                }

                Yenile();
            }
        }

        private void Ac()
        {
            var secili = tablo.GetRow<BelgeEkiL>();
            if (secili == null) return;

            var tamYol = Path.Combine(EklerKlasoru, secili.DosyaYolu);
            if (!File.Exists(tamYol))
            {
                Messages.UyariMesaji("Dosya bulunamadı — diskte silinmiş olabilir.");
                return;
            }

            Process.Start(tamYol);
        }

        private void Sil()
        {
            var secili = tablo.GetRow<BelgeEkiL>();
            if (secili == null) return;

            if (Messages.SilMesaj("belge eki") != DialogResult.Yes) return;

            var entity = new BelgeEki { Id = (int)secili.Id };
            if (!new BelgeEkiBll().Delete(new System.Collections.Generic.List<BaseHareketEntity> { entity }))
                return;

            var tamYol = Path.Combine(EklerKlasoru, secili.DosyaYolu);
            if (File.Exists(tamYol))
            {
                try { File.Delete(tamYol); }
                catch { /* dosya kilitliyse DB kaydı yine de silinmiş olur */ }
            }

            Yenile();
        }
    }
}
