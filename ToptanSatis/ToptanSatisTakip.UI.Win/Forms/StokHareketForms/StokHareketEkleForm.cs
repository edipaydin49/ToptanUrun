// =============================================================================
// DOSYA   : StokHareketEkleForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / StokHareketForms
// AMAÇ    : Manuel stok hareketi (giriş/çıkış/transfer/sayım/fire) girişi
//           için bağımsız dialog.
//
//           StokHareketleri : BaseHareketEntity (int Id) olduğundan
//           BaseEditForm'dan türeyemez — BaseEditForm.oldEntity/currentEntity
//           alanları BaseEntity (long Id) tipindedir, BaseIslemTuru.IdOlustur
//           de BaseEntity ister. Bu yüzden bu form düz bir XtraForm'dur ve
//           kayıt akışı StokHareketleriBll.InsertSingle() ile TEK satır
//           eklemekten ibarettir (Update/Delete yok — bkz. StokHareketleriListForm
//           başlığındaki "muhasebe defteri" gerekçesi).
//
//           Hareket Türü'ne sadece MANUEL 7 tür (ManuelGiris/ManuelCikis/
//           SayimFazlasi/SayimEksigi/FireZayi/DepoTransferGirisi/
//           DepoTransferCikisi) eklenir. SatinAlmaGirisi/SatisCikisi/
//           IadeGirisiMusteri/IadeCikisiTedarikci ileride Satın Alma/Satış
//           Fatura-İrsaliye kayıt akışından OTOMATİK oluşturulacak, bu formdan
//           elle girilmez.
//
//           Yön (giriş +/çıkış -) kullanıcıya sorulmaz — Hareket Türü seçimine
//           göre otomatik belirlenir; kullanıcı Miktar alanına daima pozitif
//           (mutlak) değer girer.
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

namespace ToptanSatisTakip.UI.Win.Forms.StokHareketForms
{
    public partial class StokHareketEkleForm : XtraForm
    {
        // Miktar'ın işaretini belirleyen "+" (giriş) türleri — kalanı "-" (çıkış).
        private static readonly StokHareketTuru[] GirisTurleri =
        {
            StokHareketTuru.ManuelGiris,
            StokHareketTuru.SayimFazlasi,
            StokHareketTuru.DepoTransferGirisi
        };

        // Bu formda seçilebilecek 7 manuel hareket türü (12 türün geri kalanı
        // Fatura/İrsaliye akışından otomatik oluşacak — bkz. dosya başlığı).
        private static readonly StokHareketTuru[] ManuelTurler =
        {
            StokHareketTuru.ManuelGiris,
            StokHareketTuru.ManuelCikis,
            StokHareketTuru.SayimFazlasi,
            StokHareketTuru.SayimEksigi,
            StokHareketTuru.FireZayi,
            StokHareketTuru.DepoTransferGirisi,
            StokHareketTuru.DepoTransferCikisi
        };

        private long? _birimId;

        public StokHareketEkleForm()
        {
            InitializeComponent();
            Text = "Yeni Stok Hareketi";

            cmbHareketTuru.Properties.Items.Clear();
            foreach (var tur in ManuelTurler)
                cmbHareketTuru.Properties.Items.Add(tur.ToName());
            cmbHareketTuru.EditValue = StokHareketTuru.ManuelGiris.ToName();

            txtHareketTarihi.DateTime = DateTime.Now;
            txtStok.Id = null; txtStok.EditValue = null;
            txtSube.Id = null; txtSube.EditValue = null;
            txtDepo.Id = null; txtDepo.EditValue = null;
            txtBirim.Text = string.Empty;
            txtMevcutStok.Text = string.Empty;
            txtMiktar.Value = 0;
            txtBirimMaliyet.Value = 0;
            txtAciklama.Text = string.Empty;

            txtStok.ButtonClick += (s, e) => StokSec();
            txtStok.DoubleClick += (s, e) => StokSec();
            txtSube.ButtonClick += (s, e) => SubeSec();
            txtSube.DoubleClick += (s, e) => SubeSec();
            txtDepo.ButtonClick += (s, e) => DepoSec();
            txtDepo.DoubleClick += (s, e) => DepoSec();

            txtStok.IdChanged += (s, e) => MevcutMiktariGuncelle();
            txtSube.IdChanged += (s, e) => MevcutMiktariGuncelle();

            btnKaydet.Click += (s, e) => Kaydet();
            btnIptal.Click += (s, e) => Close();
        }

        /// <summary>
        /// StokListForm'dan seçim yapar. StokL grid DTO'sunda BirimId yok
        /// (sadece BirimAdi metni) — hareket kaydı için gereken BirimId ve
        /// varsayılan Birim Maliyet (AlisFiyati) StokBll.Single() ile tam
        /// StokS kaydından ayrıca çekilir.
        /// </summary>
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

        private void DepoSec()
        {
            var entity = ShowListForms<DepoListForm>.ShowDialogListForm(KartTuru.Depo, txtDepo.Id);
            if (entity == null) return;
            txtDepo.Id = entity.Id;
            txtDepo.EditValue = ((DepoL)entity).DepoAdi;
        }

        /// <summary>
        /// Seçili stok/şube için mevcut stok miktarını gösterir —
        /// StokHareketleriBll.MevcutMiktarHesapla() ile aynı ekrandan
        /// anlık kontrol imkanı sağlar (yetersiz stok ile çıkış girilmesini
        /// önlemez, sadece bilgilendirir — gerçek stok kontrolü kapsam dışı).
        /// </summary>
        private void MevcutMiktariGuncelle()
        {
            if (txtStok.Id == null)
            {
                txtMevcutStok.Text = string.Empty;
                return;
            }

            var miktar = new StokHareketleriBll().MevcutMiktarHesapla(txtStok.Id.Value, txtSube.Id);
            txtMevcutStok.Text = miktar.ToString("n2");
        }

        private bool GecerliMi()
        {
            if (txtStok.Id == null) { Messages.SecimHataMesaji("Stok"); return false; }
            if (txtSube.Id == null) { Messages.SecimHataMesaji("Şube"); return false; }
            if (txtMiktar.Value <= 0) { Messages.HataliVeriMesaji("Miktar"); return false; }
            return true;
        }

        private void Kaydet()
        {
            if (!GecerliMi()) return;

            var tur = (cmbHareketTuru.EditValue?.ToString() ?? string.Empty).GetEnum<StokHareketTuru>();
            var isaret = Array.IndexOf(GirisTurleri, tur) >= 0 ? 1 : -1;

            var entity = new StokHareketleri
            {
                StokId = txtStok.Id.Value,
                SubeId = txtSube.Id.Value,
                DepoId = txtDepo.Id,
                HareketTuru = tur,
                HareketTarihi = txtHareketTarihi.DateTime,
                Miktar = isaret * txtMiktar.Value,
                BirimId = _birimId ?? 0,
                BirimMaliyet = txtBirimMaliyet.Value,
                Aciklama = txtAciklama.Text,
                KullaniciId = AnaForm.KullaniciId
            };

            if (!new StokHareketleriBll().InsertSingle(entity)) return;

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
