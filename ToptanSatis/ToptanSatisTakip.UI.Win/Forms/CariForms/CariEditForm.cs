// =============================================================================
// DOSYA   : CariEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / CariForms
// AMAÇ    : Cari (müşteri/tedarikçi) kartı ekleme ve düzenleme formu.
//           VKN sorgulama butonu ile mükellef bilgisi otomatik doldurulabilir
//           (servis entegrasyonu yapıldığında — şu an stub).
// KONTROLLER (Designer.cs'de tanımlı):
//   myDataLayoutControl1 — DataLayoutControl
//   txtKod               — MyKodTextEdit
//   txtCariAdi           — MyTextEdit           (ZorunluAlan: "Cari Adı")
//   cmbCariTuru          — MyComboBoxEdit       (CariTuru enum, ZorunluAlan)
//   txtTcKimlikNo        — MyTcKimlikNoTextEdit
//   txtVergiNo           — MyTextEdit
//   btnVergiNoSorgula    — SimpleButton         → IVergiNoSorgulamaServisi.Sorgula()
//   txtVergiDairesi      — MyTextEdit
//   txtTelefon1..4       — MyTelefonNoTextEdit
//   txtFax               — MyTelefonNoTextEdit
//   txtEmail             — EmailTextEdit
//   txtWeb               — MyTextEdit
//   txtAdres             — MyMemoEdit
//   txtIl                — MyButtonEdit          → IlListForm
//   txtIlce              — MyButtonEdit          → IlceListForm (il seçili olmalı)
//   txtKrediLimiti       — MyParaEdit
//   txtIbanNo            — MyIbanTextEdit
//   txtPlasiyer          — MyButtonEdit          → PlasiyerListForm
//   txtBolge             — MyButtonEdit          → BolgeListForm
//   txtOzelKod1          — MyButtonEdit          → OzelKodListForm
//   txtOzelKod2          — MyButtonEdit          → OzelKodListForm
//   txtAciklama          — MyMemoEdit
//   tglDurum             — MyToggleSwitch
// VKN SORGULAMA:
//   btnVergiNoSorgula tıklanınca IVergiNoSorgulamaServisi.Sorgula(txtVergiNo.Text)
//   çağrılır. Basarili=true ise Unvan → txtCariAdi, VergiDairesi → txtVergiDairesi,
//   Adres → txtAdres otomatik doldurulur.
//   ŞU AN: VergiNoSorgulamaServisiStub kullanılır — bilgilendirme mesajı gösterir.
//   GİB entegratör anlaşması yapılınca gerçek servis buraya inject edilir.
// NESNE   : NesneyiKontrollereBagla'da (CariS) cast — tüm JOIN adları gelir.
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Bll.Interfaces;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Forms.BolgeForms;
using ToptanSatisTakip.UI.Win.Forms.IlForms;
using ToptanSatisTakip.UI.Win.Forms.IlceForms;
using ToptanSatisTakip.UI.Win.Forms.OzelKodForms;
using ToptanSatisTakip.UI.Win.Forms.PlasiyerForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;
using ToptanSatisTakip.UI.Win.UserControls.Controls;

namespace ToptanSatisTakip.UI.Win.Forms.CariForms
{
    /// <summary>
    /// Cari kartı düzenleme formu.
    /// CariTuru ComboBox (Müşteri/Tedarikçi/Müşteri ve Tedarikçi) ile seçilir.
    /// İl/İlçe seçimi Sube kartındaki desenle aynıdır.
    /// VKN sorgulama butonu IVergiNoSorgulamaServisi üzerinden çalışır (stub).
    /// </summary>
    public partial class CariEditForm : BaseEditForm
    {
        /// <summary>
        /// VKN sorgulama servisi — şu an stub implementasyon.
        /// GİB entegratör anlaşması yapılınca gerçek servis atanır;
        /// form kodunda başka değişiklik gerekmez.
        /// </summary>
        private readonly IVergiNoSorgulamaServisi _vergiNoServisi
            = new VergiNoSorgulamaServisiStub();

        /// <summary>
        /// Constructor — BLL, KartTuru atanır; CariTuru ComboBox doldurulur.
        /// btnVergiNoSorgula.Click event'i burada bağlanır.
        /// </summary>
        public CariEditForm()
        {
            InitializeComponent();
            bll = new CariBll(this);
            kartTuru = KartTuru.Cari;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Cari Kartı";

            // CariTuru enum → ComboBox (Müşteri / Tedarikçi / Müşteri ve Tedarikçi)
            cmbCariTuru.Properties.Items.Clear();
            foreach (var item in EnumFunctions.GetEnumList<CariTuru>())
                cmbCariTuru.Properties.Items.Add(item.Value);

            // VKN sorgulama butonu — BaseEditForm event altyapısının dışında
            btnVergiNoSorgula.Click += BtnVergiNoSorgula_Click;

            EventsLoad();
        }

        /// <summary>
        /// VKN sorgulama butonu tıklama olayı.
        /// txtVergiNo boşsa uyarı verir; doluysa servisi çağırır.
        /// Basarili=true → Unvan, VergiDairesi, Adres alanları otomatik doldurulur.
        /// Basarili=false → servis mesajı kullanıcıya gösterilir (stub mesajı).
        /// </summary>
        private void BtnVergiNoSorgula_Click(object sender, System.EventArgs e)
        {
            var vergiNo = txtVergiNo.Text?.Trim();

            if (string.IsNullOrEmpty(vergiNo))
            {
                System.Windows.Forms.MessageBox.Show(
                    "Sorgulama için önce Vergi No giriniz.",
                    "Uyarı",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Warning);
                return;
            }

            // Servis çağrısı — stub ise bilgilendirme mesajı döner
            var sonuc = _vergiNoServisi.Sorgula(vergiNo);

            if (!sonuc.Basarili)
            {
                System.Windows.Forms.MessageBox.Show(
                    sonuc.Mesaj,
                    "VKN Sorgulama",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Information);
                return;
            }

            // Başarılı sorgu — alanları otomatik doldur (boş olanları ezmez)
            if (!string.IsNullOrEmpty(sonuc.Unvan))
                txtCariAdi.Text = sonuc.Unvan;
            if (!string.IsNullOrEmpty(sonuc.VergiDairesi))
                txtVergiDairesi.Text = sonuc.VergiDairesi;
            if (!string.IsNullOrEmpty(sonuc.Adres))
                txtAdres.Text = sonuc.Adres;

            GuncelNesneOlustur(); // kaydet butonunu aktifleştir
        }

        /// <summary>
        /// Formu Insert veya Update moduna göre doldurur.
        /// </summary>
        protected internal override void Yukle()
        {
            while (true)
            {
                if (BaseIslemTuru == IslemTuru.EntityInsert)
                {
                    oldEntity = new Cari();
                    id = BaseIslemTuru.IdOlustur((Cari)oldEntity);
                    txtKod.Text = ((CariBll)bll).YeniKodVer();
                    tglDurum.IsOn = true;
                    txtCariAdi.Text = string.Empty;
                    cmbCariTuru.EditValue = CariTuru.Musteri.ToName();
                    txtTcKimlikNo.Text = string.Empty;
                    txtVergiNo.Text = string.Empty;
                    txtVergiDairesi.Text = string.Empty;
                    txtTelefon1.Text = string.Empty;
                    txtTelefon2.Text = string.Empty;
                    txtTelefon3.Text = string.Empty;
                    txtTelefon4.Text = string.Empty;
                    txtFax.Text = string.Empty;
                    txtEmail.Text = string.Empty;
                    txtWeb.Text = string.Empty;
                    txtAdres.Text = string.Empty;
                    txtKrediLimiti.Value = 0;
                    txtIbanNo.Text = string.Empty;
                    txtAciklama.Text = string.Empty;
                    txtIl.Id = null; txtIl.EditValue = null;
                    txtIlce.Id = null; txtIlce.EditValue = null;
                    txtPlasiyer.Id = null; txtPlasiyer.EditValue = null;
                    txtBolge.Id = null; txtBolge.EditValue = null;
                    txtOzelKod1.Id = null; txtOzelKod1.EditValue = null;
                    txtOzelKod2.Id = null; txtOzelKod2.EditValue = null;
                }
                else
                {
                    oldEntity = ((CariBll)bll).Single(FilterFunctions.Filter<Cari>(id));
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    NesneyiKontrollereBagla();
                }
                break;
            }
        }

        /// <summary>
        /// Update modunda kayıt verilerini kontrollere bağlar.
        /// (CariS) cast — PlasiyerAdi, BolgeAdi, IlAdi, IlceAdi,
        /// OzelKod adları JOIN ile CariBll.Single()'dan gelir.
        /// </summary>
        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;

            var e = oldEntity as CariS;
            if (e == null) return;

            txtKod.Text = e.Kod;
            txtCariAdi.Text = e.CariAdi;
            cmbCariTuru.EditValue = e.CariTuru.ToName();
            txtTcKimlikNo.Text = e.TcKimlikNo;
            txtVergiNo.Text = e.VergiNo;
            txtVergiDairesi.Text = e.VergiDairesi;
            txtTelefon1.Text = e.Telefon1;
            txtTelefon2.Text = e.Telefon2;
            txtTelefon3.Text = e.Telefon3;
            txtTelefon4.Text = e.Telefon4;
            txtFax.Text = e.Fax;
            txtEmail.Text = e.Email;
            txtWeb.Text = e.Web;
            txtAdres.Text = e.Adres;
            txtKrediLimiti.Value = e.KrediLimiti;
            txtIbanNo.Text = e.IbanNo;
            txtAciklama.Text = e.Aciklama;
            tglDurum.IsOn = e.Durum;

            // İl / İlçe — JOIN alanları
            txtIl.Id = e.IlId;
            txtIl.EditValue = e.IlAdi;
            txtIlce.Id = e.IlceId;
            txtIlce.EditValue = e.IlceAdi;

            // Plasiyer / Bölge / Özel kodlar — JOIN alanları
            txtPlasiyer.Id = e.PlasiyerId;
            txtPlasiyer.EditValue = e.PlasiyerAdi;
            txtBolge.Id = e.BolgeId;
            txtBolge.EditValue = e.BolgeAdi;
            txtOzelKod1.Id = e.OzelKod1Id;
            txtOzelKod1.EditValue = e.OzelKod1Adi;
            txtOzelKod2.Id = e.OzelKod2Id;
            txtOzelKod2.EditValue = e.OzelKod2Adi;
        }

        /// <summary>
        /// Kontrol değerlerinden yeni Cari entity'si oluşturur.
        /// </summary>
        protected override void GuncelNesneOlustur()
        {
            currentEntity = new Cari
            {
                Id = id,
                Kod = txtKod.Text,
                CariAdi = txtCariAdi.Text,
                CariTuru = (cmbCariTuru.EditValue?.ToString() ?? "").GetEnum<CariTuru>(),
                TcKimlikNo = txtTcKimlikNo.Text,
                VergiNo = txtVergiNo.Text,
                VergiDairesi = txtVergiDairesi.Text,
                Telefon1 = txtTelefon1.Text,
                Telefon2 = txtTelefon2.Text,
                Telefon3 = txtTelefon3.Text,
                Telefon4 = txtTelefon4.Text,
                Fax = txtFax.Text,
                Email = txtEmail.Text,
                Web = txtWeb.Text,
                Adres = txtAdres.Text,
                KrediLimiti = txtKrediLimiti.Value,
                IbanNo = txtIbanNo.Text,
                IlId = txtIl.Id,       // nullable
                IlceId = txtIlce.Id,     // nullable
                PlasiyerId = txtPlasiyer.Id, // nullable
                BolgeId = txtBolge.Id,    // nullable
                OzelKod1Id = txtOzelKod1.Id,
                OzelKod2Id = txtOzelKod2.Id,
                Aciklama = txtAciklama.Text,
                Durum = tglDurum.IsOn
            };
            ButonEnabledDurumu();
        }

        /// <summary>
        /// MyButtonEdit seçim popup'ları:
        /// txtIl → IlListForm (seçilince ilçe sıfırlanır),
        /// txtIlce → il seçili değilse uyarı; seçiliyse il bazlı IlceListForm,
        /// txtPlasiyer → PlasiyerListForm, txtBolge → BolgeListForm,
        /// txtOzelKod1/2 → OzelKodListForm.
        /// </summary>
        protected override void SecimYap(object sender)
        {
            if (!(sender is MyButtonEdit btn)) return;

            if (btn == txtIl)
            {
                var entity = ShowListForms<IlListForm>
                    .ShowDialogListForm(KartTuru.Il, txtIl.Id);
                if (entity == null) return;
                var il = entity as IlL;
                if (il == null) return;
                txtIl.Id = il.Id;
                txtIl.EditValue = il.IlAdi;
                // İl değişince ilçe sıfırlanır
                txtIlce.Id = null;
                txtIlce.EditValue = null;
            }
            else if (btn == txtIlce)
            {
                if (txtIl.Id == null)
                {
                    System.Windows.Forms.MessageBox.Show(
                        "İlçe seçimi için önce İl seçiniz.", "Uyarı",
                        System.Windows.Forms.MessageBoxButtons.OK,
                        System.Windows.Forms.MessageBoxIcon.Warning);
                    return;
                }
                // Seçili ile ait ilçeler — IlceListForm(long ilId) constructor'ı
                var entity = ShowListForms<IlceListForm>
                    .ShowDialogListForm(KartTuru.Ilce, txtIlce.Id, txtIl.Id.Value);
                if (entity == null) return;
                var ilce = entity as IlceL;
                if (ilce == null) return;
                txtIlce.Id = ilce.Id;
                txtIlce.EditValue = ilce.IlceAdi;
            }
            else if (btn == txtPlasiyer)
            {
                var entity = ShowListForms<PlasiyerListForm>
                    .ShowDialogListForm(KartTuru.Plasiyer, txtPlasiyer.Id);
                if (entity == null) return;
                var p = entity as PlasiyerL;
                if (p == null) return;
                txtPlasiyer.Id = p.Id;
                // PlasiyerL'de Adi + Soyadi ayrı — birleştirilerek gösterilir
                txtPlasiyer.EditValue = $"{p.Adi} {p.Soyadi}";
            }
            else if (btn == txtBolge)
            {
                var entity = ShowListForms<BolgeListForm>
                    .ShowDialogListForm(KartTuru.Bolge, txtBolge.Id);
                if (entity == null) return;
                var b = entity as BolgeL;
                if (b == null) return;
                txtBolge.Id = b.Id;
                txtBolge.EditValue = b.BolgeAdi;
            }
            else if (btn == txtOzelKod1 || btn == txtOzelKod2)
            {
                var entity = ShowListForms<OzelKodListForm>
                    .ShowDialogListForm(KartTuru.OzelKod, btn.Id, KartTuru.Cari);
                if (entity == null) return;
                var ok = entity as OzelKodL;
                if (ok == null) return;
                btn.Id = ok.Id;
                btn.EditValue = ok.OzelKodAdi;
            }
        }

        /// <summary>Yeni cari ekler. Aynı Kod ile başka kayıt olamaz.</summary>
        protected override bool EntityInsert()
            => ((CariBll)bll).Insert(currentEntity, x => x.Kod == currentEntity.Kod);

        /// <summary>Cariyi günceller. Aynı Kod, farklı Id'li başka kayıt olamaz.</summary>
        protected override bool EntityUpdate()
            => ((CariBll)bll).Update(oldEntity, currentEntity,
                x => x.Kod == currentEntity.Kod && x.Id != currentEntity.Id);
    }
}