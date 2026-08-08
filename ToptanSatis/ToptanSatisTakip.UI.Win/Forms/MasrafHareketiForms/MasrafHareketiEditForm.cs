// =============================================================================
// DOSYA   : MasrafHareketiEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / MasrafHareketiForms
// AMAÇ    : Masraf Merkezi harcama girişi formu — MakbuzEditForm ile aynı
//           desen. Hesap Türü (Kasa/Banka) seçimine göre txtHesap butonu
//           dinamik olarak KasaListForm veya BankaHesapListForm açar.
//
//           Masraf Türü "Maaş" seçilince txtPlasiyer alanı zorunlu hale
//           gelir (hangi personelin maaş gideri olduğunu işaretler); diğer
//           türlerde alan salt-okunur ve boş kalır.
//
//           Kaydedilince MasrafHareketiBll.Insert(harcama, kullaniciId)
//           otomatik muhasebe fişi VE ilgili Kasa/Banka Hareketleri
//           defterine bir çıkış satırı oluşturur. Kaydedilen harcama
//           DEĞİŞTİRİLEMEZ (MakbuzEditForm ile aynı gerekçe).
// =============================================================================

using System;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BankaHesapForms;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Forms.KasaForms;
using ToptanSatisTakip.UI.Win.Forms.MasrafMerkeziForms;
using ToptanSatisTakip.UI.Win.Forms.PlasiyerForms;
using ToptanSatisTakip.UI.Win.Forms.SubeForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.GeneralForms;
using ToptanSatisTakip.UI.Win.Show;
using ToptanSatisTakip.UI.Win.UserControls.Controls;

namespace ToptanSatisTakip.UI.Win.Forms.MasrafHareketiForms
{
    public partial class MasrafHareketiEditForm : BaseEditForm
    {
        // Hesap Türü yalnızca Kasa/Banka — Makbuz'daki ManuelHesapTurleri ile aynı desen
        private static readonly MakbuzHesapTuru[] ManuelHesapTurleri =
        {
            MakbuzHesapTuru.Kasa,
            MakbuzHesapTuru.Banka
        };

        public MasrafHareketiEditForm()
        {
            InitializeComponent();
            bll = new MasrafHareketiBll(this);
            kartTuru = KartTuru.MasrafHareketi;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Masraf Girişi";
            txtSube.Properties.ReadOnly = AnaForm.KullaniciSubeId.HasValue;

            cmbMasrafTuru.Properties.Items.Clear();
            foreach (var item in EnumFunctions.GetEnumList<MasrafTuru>())
                cmbMasrafTuru.Properties.Items.Add(item.Value);

            cmbHesapTuru.Properties.Items.Clear();
            foreach (var tur in ManuelHesapTurleri)
                cmbHesapTuru.Properties.Items.Add(tur.ToName());

            // Hesap türü değişince, artık geçersiz olan eski hesap seçimi temizlenir
            cmbHesapTuru.EditValueChanged += (s, e) =>
            {
                txtHesap.Id = null;
                txtHesap.EditValue = null;
            };

            // Masraf türü Maaş'tan başka bir şeye değişince, artık geçersiz
            // olan eski Plasiyer seçimi temizlenir ve alan kilitlenir.
            cmbMasrafTuru.EditValueChanged += (s, e) => PlasiyerAlaniniGuncelle();

            EventsLoad();
        }

        /// <summary>
        /// Plasiyer alanının kilidini/geçerliliğini Masraf Türü'ne göre günceller.
        /// Yalnızca Maaş seçiliyken düzenlenebilir; diğer türlerde salt-okunur
        /// ve boştur (bkz. GecerliMi — Maaş'ta Plasiyer seçimi zorunlu kılınır).
        /// </summary>
        private void PlasiyerAlaniniGuncelle()
        {
            var maasSecili = MasrafTuruSecili() == MasrafTuru.Maas;
            txtPlasiyer.Properties.ReadOnly = !maasSecili;
            if (!maasSecili)
            {
                txtPlasiyer.Id = null;
                txtPlasiyer.EditValue = null;
            }
        }

        private MasrafTuru MasrafTuruSecili()
            => (cmbMasrafTuru.EditValue?.ToString() ?? string.Empty).GetEnum<MasrafTuru>();

        protected internal override void Yukle()
        {
            while (true)
            {
                if (BaseIslemTuru == IslemTuru.EntityInsert)
                {
                    oldEntity = new MasrafHareketi();
                    id = BaseIslemTuru.IdOlustur((MasrafHareketi)oldEntity);
                    txtMasrafNo.Text = ((MasrafHareketiBll)bll).YeniKodVer();
                    cmbMasrafTuru.EditValue = MasrafTuru.Diger.ToName();
                    txtMasrafMerkezi.Id = null; txtMasrafMerkezi.EditValue = null;
                    txtPlasiyer.Id = null; txtPlasiyer.EditValue = null;
                    txtPlasiyer.Properties.ReadOnly = true;
                    cmbHesapTuru.EditValue = MakbuzHesapTuru.Kasa.ToName();
                    txtHesap.Id = null; txtHesap.EditValue = null;
                    txtSube.Id = AnaForm.KullaniciSubeId;
                    txtSube.EditValue = AnaForm.KullaniciSubeId.HasValue ? AnaForm.KullaniciSubeAdi : null;
                    txtTarih.DateTime = DateTime.Now;
                    txtTutar.Value = 0;
                    txtAciklama.Text = string.Empty;
                    dataLayoutControl.Enabled = true;
                }
                else
                {
                    oldEntity = ((MasrafHareketiBll)bll).Single(FilterFunctions.Filter<MasrafHareketi>(id));
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    NesneyiKontrollereBagla();
                }
                break;
            }
        }

        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;
            var e = (MasrafHareketiS)oldEntity;
            txtMasrafNo.Text = e.Kod;
            cmbMasrafTuru.EditValue = e.MasrafTuru.ToName();
            txtMasrafMerkezi.Id = e.MasrafMerkeziId;
            txtMasrafMerkezi.EditValue = e.MasrafMerkeziAdi;
            txtPlasiyer.Id = e.PlasiyerId;
            txtPlasiyer.EditValue = e.PlasiyerAdi;
            txtPlasiyer.Properties.ReadOnly = e.MasrafTuru != MasrafTuru.Maas;
            cmbHesapTuru.EditValue = e.HesapTuru.ToName();
            txtHesap.Id = e.HesapTuru == MakbuzHesapTuru.Kasa ? e.KasaId : e.BankaHesapId;
            txtHesap.EditValue = e.HesapAdi;
            txtSube.Id = e.SubeId;
            txtSube.EditValue = e.SubeAdi;
            txtTarih.DateTime = e.Tarih;
            txtTutar.Value = e.Tutar;
            txtAciklama.Text = e.Aciklama;

            // Kaydedilen harcama muhasebe fişi/kasa-banka hareketi oluşturduğu için değiştirilemez
            dataLayoutControl.Enabled = false;
        }

        protected override void GuncelNesneOlustur()
        {
            var hesapTuru = (cmbHesapTuru.EditValue?.ToString() ?? string.Empty).GetEnum<MakbuzHesapTuru>();

            currentEntity = new MasrafHareketi
            {
                Id = id,
                Kod = txtMasrafNo.Text,
                Tarih = txtTarih.DateTime,
                MasrafMerkeziId = txtMasrafMerkezi.Id ?? 0,
                MasrafTuru = MasrafTuruSecili(),
                PlasiyerId = MasrafTuruSecili() == MasrafTuru.Maas ? txtPlasiyer.Id : null,
                HesapTuru = hesapTuru,
                KasaId = hesapTuru == MakbuzHesapTuru.Kasa ? txtHesap.Id : null,
                BankaHesapId = hesapTuru == MakbuzHesapTuru.Banka ? txtHesap.Id : null,
                Tutar = txtTutar.Value,
                SubeId = txtSube.Id ?? 0,
                Aciklama = txtAciklama.Text
            };
            ButonEnabledDurumu();
        }

        protected override void SecimYap(object sender)
        {
            if (!(sender is MyButtonEdit btn)) return;

            if (btn == txtMasrafMerkezi)
            {
                var entity = ShowListForms<MasrafMerkeziListForm>.ShowDialogListForm(KartTuru.MasrafMerkezi, btn.Id);
                if (entity == null) return;
                btn.Id = entity.Id;
                btn.EditValue = ((MasrafMerkeziL)entity).MasrafMerkeziAdi;
            }
            else if (btn == txtPlasiyer)
            {
                if (txtPlasiyer.Properties.ReadOnly) return;
                var entity = ShowListForms<PlasiyerListForm>.ShowDialogListForm(KartTuru.Plasiyer, btn.Id);
                if (entity == null) return;
                btn.Id = entity.Id;
                var p = (PlasiyerL)entity;
                btn.EditValue = p.Adi + " " + p.Soyadi;
            }
            else if (btn == txtHesap)
            {
                var hesapTuru = (cmbHesapTuru.EditValue?.ToString() ?? string.Empty).GetEnum<MakbuzHesapTuru>();

                if (hesapTuru == MakbuzHesapTuru.Kasa)
                {
                    var entity = ShowListForms<KasaListForm>.ShowDialogListForm(KartTuru.Kasa, btn.Id);
                    if (entity == null) return;
                    btn.Id = entity.Id;
                    btn.EditValue = ((KasaL)entity).KasaAdi;
                }
                else
                {
                    var entity = ShowListForms<BankaHesapListForm>.ShowDialogListForm(KartTuru.BankaHesap, btn.Id);
                    if (entity == null) return;
                    btn.Id = entity.Id;
                    btn.EditValue = ((BankaHesapL)entity).HesapAdi;
                }
            }
            else if (btn == txtSube)
            {
                if (AnaForm.KullaniciSubeId.HasValue) return;
                var entity = ShowListForms<SubeListForm>.ShowDialogListForm(KartTuru.Sube, btn.Id);
                if (entity == null) return;
                btn.Id = entity.Id;
                btn.EditValue = ((SubeL)entity).SubeAdi;
            }
        }

        private bool GecerliMi()
        {
            if (txtMasrafMerkezi.Id == null) { Messages.SecimHataMesaji("Masraf Merkezi"); return false; }
            if (txtHesap.Id == null) { Messages.SecimHataMesaji("Hesap"); return false; }

            if (MasrafTuruSecili() == MasrafTuru.Maas && txtPlasiyer.Id == null)
            {
                Messages.SecimHataMesaji("Plasiyer");
                return false;
            }

            if (txtTutar.Value <= 0)
            {
                Messages.HataliVeriMesaji("Tutar");
                return false;
            }

            return true;
        }

        protected override bool EntityInsert()
        {
            if (!GecerliMi()) return false;
            return ((MasrafHareketiBll)bll).Insert((MasrafHareketi)currentEntity, AnaForm.KullaniciId);
        }

        protected override bool EntityUpdate()
        {
            Messages.UyariMesaji("Kaydedilen harcama değiştirilemez — muhasebe fişi zaten oluşturulmuştur.");
            return false;
        }
    }
}
