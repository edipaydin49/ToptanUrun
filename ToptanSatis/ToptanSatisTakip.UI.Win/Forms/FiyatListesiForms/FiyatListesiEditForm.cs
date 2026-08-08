// =============================================================================
// DOSYA   : FiyatListesiEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / FiyatListesiForms
// AMAÇ    : Fiyat listesi kartı düzenleme formu. Başlık alanlarının altında
//           serbestçe satır eklenip silinebilen bir kalem alt tablosu
//           (fiyatListesiKalemleriTable, BaseTablo türevi) barındırır
//           (Stok/Asgari Miktar/Birim Fiyat — aynı stok için birden çok
//           satır girilerek kademeli fiyatlandırma kurulur).
//
//           Kayıt akışı Sipariş/Rol ile aynı desende: TEK "Kaydet" butonuyla
//           hem başlık hem kalemler birlikte kaydedilir
//           (EntityInsert/EntityUpdate → fiyatListesiKalemleriTable.Kaydet()).
// =============================================================================

using System;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Forms.CariForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;
using ToptanSatisTakip.UI.Win.UserControls.Controls;

namespace ToptanSatisTakip.UI.Win.Forms.FiyatListesiForms
{
    public partial class FiyatListesiEditForm : BaseEditForm
    {
        public FiyatListesiEditForm()
        {
            InitializeComponent();
            bll = new FiyatListesiBll(this);
            kartTuru = KartTuru.FiyatListesi;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Fiyat Listesi Kartı";

            EventsLoad();
        }

        protected internal override void Yukle()
        {
            while (true)
            {
                if (BaseIslemTuru == IslemTuru.EntityInsert)
                {
                    oldEntity = new FiyatListesi();
                    id = BaseIslemTuru.IdOlustur((FiyatListesi)oldEntity);
                    txtKod.Text = ((FiyatListesiBll)bll).YeniKodVer();
                    txtAd.Text = string.Empty;
                    txtCari.Id = null; txtCari.EditValue = null;
                    txtBaslangicTarihi.DateTime = DateTime.Now;
                    txtBitisTarihi.EditValue = null;
                    txtAciklama.Text = string.Empty;
                    tglDurum.IsOn = true;
                }
                else
                {
                    oldEntity = ((FiyatListesiBll)bll).Single(FilterFunctions.Filter<FiyatListesi>(id));
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    NesneyiKontrollereBagla();
                }
                break;
            }

            TabloYukle();
        }

        protected override void TabloYukle()
        {
            fiyatListesiKalemleriTable.OwnerForm = this;
            fiyatListesiKalemleriTable.Yukle();
        }

        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;
            var e = (FiyatListesiS)oldEntity;
            txtKod.Text = e.Kod;
            txtAd.Text = e.Ad;
            txtCari.Id = e.CariId;
            txtCari.EditValue = e.CariAdi;
            txtBaslangicTarihi.DateTime = e.BaslangicTarihi;
            txtBitisTarihi.EditValue = e.BitisTarihi;
            txtAciklama.Text = e.Aciklama;
            tglDurum.IsOn = e.Durum;
        }

        protected override void GuncelNesneOlustur()
        {
            currentEntity = new FiyatListesi
            {
                Id = id,
                Kod = txtKod.Text,
                Ad = txtAd.Text,
                CariId = txtCari.Id,
                BaslangicTarihi = txtBaslangicTarihi.DateTime,
                BitisTarihi = txtBitisTarihi.EditValue as DateTime?,
                Aciklama = txtAciklama.Text,
                Durum = tglDurum.IsOn
            };
            ButonEnabledDurumu();
        }

        /// <summary>
        /// txtCari → CariListForm dialog açılır. Boş bırakılırsa liste
        /// "genel" (tüm carilere açık) olarak kaydedilir.
        /// </summary>
        protected override void SecimYap(object sender)
        {
            if (!(sender is MyButtonEdit btn)) return;
            if (btn != txtCari) return;

            var entity = ShowListForms<CariListForm>.ShowDialogListForm(KartTuru.Cari, txtCari.Id);
            if (entity == null) return;

            txtCari.Id = entity.Id;
            txtCari.EditValue = ((CariL)entity).CariAdi;
        }

        // ── Kayıt ────────────────────────────────────────────────────────────

        protected override bool EntityInsert()
            => ((FiyatListesiBll)bll).Insert(currentEntity, x => x.Kod == currentEntity.Kod)
               && fiyatListesiKalemleriTable.Kaydet();

        protected override bool EntityUpdate()
            => ((FiyatListesiBll)bll).Update(oldEntity, currentEntity,
                    x => x.Kod == currentEntity.Kod && x.Id != currentEntity.Id)
               && fiyatListesiKalemleriTable.Kaydet();

        protected internal override void ButonEnabledDurumu()
        {
            if (!isLoaded) return;

            GeneralFunctions.ButtonEnabledDurumu(
                btnYeni, btnKaydet, btnGeriAl, btnSil, oldEntity, currentEntity, fiyatListesiKalemleriTable.TableValueChanged);
        }
    }
}
