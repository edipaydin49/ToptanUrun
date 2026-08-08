// =============================================================================
// DOSYA   : BankaHesapEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / BankaHesapForms
// AMAÇ    : Banka hesabı kartı ekleme ve düzenleme formu.
// KONTROLLER (Designer.cs'de tanımlı):
//   myDataLayoutControl1   — DataLayoutControl
//   txtKod                 — MyKodTextEdit
//   txtHesapAdi            — MyTextEdit         (ZorunluAlan: "Hesap Adı")
//   txtBanka               — MyButtonEdit        → BankaListForm (ZorunluAlan)
//   txtBankaSube           — MyButtonEdit        → BankaSubeListForm (ZorunluAlan)
//   txtSube                — MyButtonEdit        → SubeListForm (ZorunluAlan)
//   cmbHesapTuru           — MyComboBoxEdit      (BankaHesapTuru enum)
//   dtHesapAcilisTarihi    — MyDateEdit
//   txtHesapNo             — MyTextEdit
//   txtIbanNo              — MyIbanTextEdit
//   txtBlokeGunSayisi      — MySpinEdit
//   txtOzelKod1            — MyButtonEdit        → OzelKodListForm
//   txtOzelKod2            — MyButtonEdit        → OzelKodListForm
//   txtAciklama            — MyMemoEdit
//   tglDurum               — MyToggleSwitch
// KURAL   : txtBanka seçilince txtBankaSube sıfırlanır.
//           NesneyiKontrollereBagla'da (BankaHesapS) cast yapılır.
// =============================================================================

using System;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BankaForms;
using ToptanSatisTakip.UI.Win.Forms.BankaSubeForms;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Forms.OzelKodForms;
using ToptanSatisTakip.UI.Win.Forms.SubeForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;
using ToptanSatisTakip.UI.Win.UserControls.Controls;

namespace ToptanSatisTakip.UI.Win.Forms.BankaHesapForms
{
    /// <summary>
    /// Banka hesabı kartı düzenleme formu.
    /// Banka, Banka Şubesi ve Şube zorunlu alanlardır.
    /// Banka değişince Banka Şubesi sıfırlanır.
    /// NesneyiKontrollereBagla'da BankaHesapS cast edilir.
    /// </summary>
    public partial class BankaHesapEditForm : BaseEditForm
    {
        public BankaHesapEditForm()
        {
            InitializeComponent();
            bll = new BankaHesapBll(this);
            kartTuru = KartTuru.BankaHesap;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Banka Hesabı Kartı";

            /// BankaHesapTuru enum → ComboBox
            cmbHesapTuru.Properties.Items.Clear();
            foreach (var item in EnumFunctions.GetEnumList<BankaHesapTuru>())
                cmbHesapTuru.Properties.Items.Add(item.Value);

            EventsLoad();
        }

        protected internal override void Yukle()
        {
            while (true)
            {
                if (BaseIslemTuru == IslemTuru.EntityInsert)
                {
                    oldEntity = new BankaHesap();
                    id = BaseIslemTuru.IdOlustur((BankaHesap)oldEntity);
                    txtKod.Text = ((BankaHesapBll)bll).YeniKodVer();
                    tglDurum.IsOn = true;
                    txtHesapAdi.Text = string.Empty;
                    cmbHesapTuru.EditValue = BankaHesapTuru.VadesizMevduatHesabi.ToName();
                    dtHesapAcilisTarihi.DateTime = DateTime.Now.Date;
                    txtHesapNo.Text = string.Empty;
                    txtIbanNo.Text = string.Empty;
                    txtBlokeGunSayisi.Value = 0;
                    txtAciklama.Text = string.Empty;
                    txtBanka.Id = null; txtBanka.EditValue = null;
                    txtBankaSube.Id = null; txtBankaSube.EditValue = null;
                    txtSube.Id = null; txtSube.EditValue = null;
                    txtOzelKod1.Id = null; txtOzelKod1.EditValue = null;
                    txtOzelKod2.Id = null; txtOzelKod2.EditValue = null;
                }
                else
                {
                    oldEntity = ((BankaHesapBll)bll)
                        .Single(FilterFunctions.Filter<BankaHesap>(id));
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    NesneyiKontrollereBagla();
                }
                break;
            }
        }

        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;
            // Single() → BankaHesapS döndürür (BankaAdi, BankaSubeAdi, SubeAdi JOIN ile)
            var e = oldEntity as BankaHesapS;
            if (e == null) return;

            txtKod.Text = e.Kod;
            txtHesapAdi.Text = e.HesapAdi;
            cmbHesapTuru.EditValue = e.HesapTuru.ToName();
            dtHesapAcilisTarihi.DateTime = e.HesapAcilisTarihi;
            txtHesapNo.Text = e.HesapNo;
            txtIbanNo.Text = e.IbanNo;
            txtBlokeGunSayisi.Value = e.BlokeGunSayisi; // byte → decimal (SpinEdit.Value decimal)
            txtAciklama.Text = e.Aciklama;
            tglDurum.IsOn = e.Durum;
            txtBanka.Id = e.BankaId;
            txtBanka.EditValue = e.BankaAdi;
            txtBankaSube.Id = e.BankaSubeId;
            txtBankaSube.EditValue = e.BankaSubeAdi;
            txtSube.Id = e.SubeId;
            txtSube.EditValue = e.SubeAdi;
            txtOzelKod1.Id = e.OzelKod1Id;
            txtOzelKod1.EditValue = e.OzelKod1Adi;
            txtOzelKod2.Id = e.OzelKod2Id;
            txtOzelKod2.EditValue = e.OzelKod2Adi;
        }

        protected override void GuncelNesneOlustur()
        {
            currentEntity = new BankaHesap
            {
                Id = id,
                Kod = txtKod.Text,
                HesapAdi = txtHesapAdi.Text,
                HesapTuru = (cmbHesapTuru.EditValue?.ToString() ?? "").GetEnum<BankaHesapTuru>(),
                HesapAcilisTarihi = dtHesapAcilisTarihi.DateTime.Date,
                HesapNo = txtHesapNo.Text,
                IbanNo = txtIbanNo.Text,
                BlokeGunSayisi = Convert.ToByte(txtBlokeGunSayisi.Value), // decimal → byte
                Aciklama = txtAciklama.Text,
                BankaId = txtBanka.Id ?? 0,
                BankaSubeId = txtBankaSube.Id ?? 0,
                SubeId = txtSube.Id ?? 0,
                OzelKod1Id = txtOzelKod1.Id,
                OzelKod2Id = txtOzelKod2.Id,
                Durum = tglDurum.IsOn
            };
            ButonEnabledDurumu();
        }

        protected override void SecimYap(object sender)
        {
            if (!(sender is MyButtonEdit btn)) return;

            if (btn == txtBanka)
            {
                var entity = ShowListForms<BankaListForm>
                    .ShowDialogListForm(KartTuru.Banka, txtBanka.Id);
                if (entity == null) return;
                var banka = entity as BankaL;
                if (banka == null) return;
                txtBanka.Id = banka.Id;
                txtBanka.EditValue = banka.BankaAdi;
                // Banka değişince şube sıfırla
                txtBankaSube.Id = null;
                txtBankaSube.EditValue = null;
            }
            else if (btn == txtBankaSube)
            {
                var entity = ShowListForms<BankaSubeListForm>
                    .ShowDialogListForm(KartTuru.BankaSube, txtBankaSube.Id);
                if (entity == null) return;
                var sub = entity as BankaSubeL;
                if (sub == null) return;
                txtBankaSube.Id = sub.Id;
                txtBankaSube.EditValue = sub.SubeAdi;
            }
            else if (btn == txtSube)
            {
                var entity = ShowListForms<SubeListForm>
                    .ShowDialogListForm(KartTuru.Sube, txtSube.Id);
                if (entity == null) return;
                var sube = entity as SubeL;
                if (sube == null) return;
                txtSube.Id = sube.Id;
                txtSube.EditValue = sube.SubeAdi;
            }
            else if (btn == txtOzelKod1 || btn == txtOzelKod2)
            {
                var entity = ShowListForms<OzelKodListForm>
                    .ShowDialogListForm(KartTuru.OzelKod, btn.Id, KartTuru.BankaHesap);
                if (entity == null) return;
                var ok = entity as OzelKodL;
                if (ok == null) return;
                btn.Id = ok.Id;
                btn.EditValue = ok.OzelKodAdi;
            }
        }

        protected override bool EntityInsert()
            => ((BankaHesapBll)bll).Insert(currentEntity, x => x.Kod == currentEntity.Kod);

        protected override bool EntityUpdate()
            => ((BankaHesapBll)bll).Update(oldEntity, currentEntity,
                x => x.Kod == currentEntity.Kod && x.Id != currentEntity.Id);
    }
}