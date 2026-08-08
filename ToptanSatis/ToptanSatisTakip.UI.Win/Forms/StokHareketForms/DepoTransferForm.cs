// =============================================================================
// DOSYA   : DepoTransferForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / StokHareketForms
// AMAÇ    : Depodan depoya atomik stok transferi için bağımsız dialog.
//           StokHareketEkleForm'daki DepoTransferGirisi/DepoTransferCikisi
//           türleri eskiden iki bağımsız manuel kayıt gerektiriyordu (miktar
//           eşleşmesi garanti değildi). Bu form tek işlemde: kaynak depoda
//           yeterli stok var mı kontrol eder, sonra kaynak depodan çıkış +
//           hedef depoya giriş hareketini birlikte oluşturur
//           (bkz. StokHareketleriBll.DepoTransferi).
// =============================================================================

using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.DepoForms;
using ToptanSatisTakip.UI.Win.Forms.StokForms;
using ToptanSatisTakip.UI.Win.Forms.SubeForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.GeneralForms;
using ToptanSatisTakip.UI.Win.Show;
using ToptanSatisTakip.UI.Win.UserControls.Controls;

namespace ToptanSatisTakip.UI.Win.Forms.StokHareketForms
{
    public partial class DepoTransferForm : XtraForm
    {
        private long? _birimId;

        public DepoTransferForm()
        {
            InitializeComponent();
            Text = "Depo Transferi";

            txtTarih.DateTime = DateTime.Now;
            txtStok.Id = null; txtStok.EditValue = null;
            txtSube.Id = null; txtSube.EditValue = null;
            txtKaynakDepo.Id = null; txtKaynakDepo.EditValue = null;
            txtHedefDepo.Id = null; txtHedefDepo.EditValue = null;
            txtBirim.Text = string.Empty;
            txtKaynakMevcut.Text = string.Empty;
            txtMiktar.Value = 0;
            txtBirimMaliyet.Value = 0;
            txtAciklama.Text = string.Empty;

            txtStok.ButtonClick += (s, e) => StokSec();
            txtStok.DoubleClick += (s, e) => StokSec();
            txtSube.ButtonClick += (s, e) => SubeSec();
            txtSube.DoubleClick += (s, e) => SubeSec();
            txtKaynakDepo.ButtonClick += (s, e) => DepoSec(txtKaynakDepo);
            txtKaynakDepo.DoubleClick += (s, e) => DepoSec(txtKaynakDepo);
            txtHedefDepo.ButtonClick += (s, e) => DepoSec(txtHedefDepo);
            txtHedefDepo.DoubleClick += (s, e) => DepoSec(txtHedefDepo);

            txtStok.IdChanged += (s, e) => KaynakMevcutGuncelle();
            txtKaynakDepo.IdChanged += (s, e) => KaynakMevcutGuncelle();

            btnKaydet.Click += (s, e) => Kaydet();
            btnIptal.Click += (s, e) => Close();
        }

        private void StokSec()
        {
            var entity = ShowListForms<StokListForm>.ShowDialogListForm(KartTuru.Stok, txtStok.Id);
            if (entity == null) return;

            var stok = (StokL)entity;
            txtStok.Id = stok.Id;
            txtStok.EditValue = stok.StokAdi;

            var detay = (StokS)new StokBll().Single(FilterFunctions.Filter<Stok>(stok.Id));
            _birimId = detay?.BirimId;
            txtBirim.Text = detay?.BirimAdi;
            txtBirimMaliyet.Value = detay?.AlisFiyati ?? 0;
        }

        private void SubeSec()
        {
            var entity = ShowListForms<SubeListForm>.ShowDialogListForm(KartTuru.Sube, txtSube.Id);
            if (entity == null) return;
            txtSube.Id = entity.Id;
            txtSube.EditValue = ((SubeL)entity).SubeAdi;
        }

        /// <summary>
        /// Kaynak/hedef depo seçimi ortak akışı. Seçilen depo, halihazırda
        /// seçili olan Şube'ye ait değilse reddedilir — bir hareket kaydı
        /// tek bir SubeId taşıdığından transfer aynı şube içindeki iki depo
        /// arasında yapılabilir (şubeler arası transfer bu ekranın kapsamı
        /// dışında).
        /// </summary>
        private void DepoSec(MyButtonEdit hedefAlan)
        {
            var entity = ShowListForms<DepoListForm>.ShowDialogListForm(KartTuru.Depo, hedefAlan.Id);
            if (entity == null) return;

            var depo = (DepoS)new DepoBll().Single(FilterFunctions.Filter<Depo>(entity.Id));
            if (txtSube.Id != null && depo?.SubeId != txtSube.Id)
            {
                Messages.UyariMesaji("Seçilen depo, seçili Şube'ye ait değil.");
                return;
            }

            hedefAlan.Id = entity.Id;
            hedefAlan.EditValue = ((DepoL)entity).DepoAdi;

            KaynakMevcutGuncelle();
        }

        /// <summary>Kaynak depoda seçili stoktan ne kadar mevcut olduğunu gösterir.</summary>
        private void KaynakMevcutGuncelle()
        {
            if (txtStok.Id == null || txtKaynakDepo.Id == null)
            {
                txtKaynakMevcut.Text = string.Empty;
                return;
            }

            var miktar = new StokHareketleriBll().MevcutMiktarDepoBazli(txtStok.Id.Value, txtKaynakDepo.Id.Value);
            txtKaynakMevcut.Text = miktar.ToString("n2");
        }

        private bool GecerliMi()
        {
            if (txtStok.Id == null) { Messages.SecimHataMesaji("Stok"); return false; }
            if (txtSube.Id == null) { Messages.SecimHataMesaji("Şube"); return false; }
            if (txtKaynakDepo.Id == null) { Messages.SecimHataMesaji("Kaynak Depo"); return false; }
            if (txtHedefDepo.Id == null) { Messages.SecimHataMesaji("Hedef Depo"); return false; }
            if (txtKaynakDepo.Id == txtHedefDepo.Id)
            {
                Messages.UyariMesaji("Kaynak ve hedef depo aynı olamaz.");
                return false;
            }
            if (txtMiktar.Value <= 0) { Messages.HataliVeriMesaji("Miktar"); return false; }
            return true;
        }

        private void Kaydet()
        {
            if (!GecerliMi()) return;

            var basarili = new StokHareketleriBll().DepoTransferi(
                txtStok.Id.Value, txtSube.Id.Value,
                txtKaynakDepo.Id.Value, txtHedefDepo.Id.Value,
                _birimId ?? 0, txtMiktar.Value, txtBirimMaliyet.Value,
                txtTarih.DateTime, txtAciklama.Text, AnaForm.KullaniciId);

            if (!basarili) return;

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
