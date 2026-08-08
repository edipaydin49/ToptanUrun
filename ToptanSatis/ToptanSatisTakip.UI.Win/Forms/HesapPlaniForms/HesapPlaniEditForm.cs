// =============================================================================
// DOSYA   : HesapPlaniEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / HesapPlaniForms
// AMAÇ    : Hesap planı kartı ekleme ve düzenleme formu.
//           UstHesap → kendi listesinden (HesapPlaniListForm) seçilir.
// KONTROLLER (Designer.cs'de tanımlı):
//   myDataLayoutControl1 — DataLayoutControl
//   txtKod               — MyKodTextEdit
//   txtHesapAdi          — MyTextEdit     (ZorunluAlan: "Hesap Adı")
//   cmbHesapTipi         — MyComboBoxEdit ("B - Borç" / "A - Alacak")
//                          DB'de StringLength(1) — "B" veya "A" kaydedilir
//   txtUstHesap          — MyButtonEdit   → HesapPlaniListForm (isteğe bağlı)
//                          Gösterim: "100 - Kasa" (Kod + Ad)
//   txtAciklama          — MyMemoEdit
//   tglDurum             — MyToggleSwitch
// KURAL   : HesapTipi DB'de 1 karakter — "B" (Borç) veya "A" (Alacak).
//           ComboBox gösterimi: "B - Borç" / "A - Alacak".
//           Kaydederken: cmbHesapTipi.EditValue.Substring(0,1) → "B" veya "A".
//           txtUstHesap EditValue: $"{UstHesapKodu} - {UstHesapAdi}" formatında.
// NESNE   : NesneyiKontrollereBagla'da (HesapPlaniS) cast — UstHesapAdi,
//           UstHesapKodu JOIN ile HesapPlaniBll.Single()'dan gelir.
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;
using ToptanSatisTakip.UI.Win.UserControls.Controls;

namespace ToptanSatisTakip.UI.Win.Forms.HesapPlaniForms
{
    /// <summary>
    /// Hesap planı kartı düzenleme formu.
    /// HesapTipi DB'de StringLength(1) → "B" (Borç) veya "A" (Alacak).
    /// cmbHesapTipi'nde "B - Borç" / "A - Alacak" gösterilir.
    /// Üst Hesap txtUstHesap'ta "Kod - Ad" formatında görünür.
    /// </summary>
    public partial class HesapPlaniEditForm : BaseEditForm
    {
        public HesapPlaniEditForm()
        {
            InitializeComponent();
            bll = new HesapPlaniBll(this);
            kartTuru = KartTuru.HesapPlani;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Hesap Planı Kartı";

            // HesapTipi: DB'de tek karakter "B" veya "A"
            // ComboBox'ta okunabilir formatta gösterilir
            cmbHesapTipi.Properties.Items.Clear();
            cmbHesapTipi.Properties.Items.Add("B - Borç");
            cmbHesapTipi.Properties.Items.Add("A - Alacak");

            EventsLoad();
        }

        /// <summary>
        /// Formu Insert veya Update moduna göre doldurur.
        /// HesapTipi varsayılanı "B - Borç".
        /// </summary>
        protected internal override void Yukle()
        {
            while (true)
            {
                if (BaseIslemTuru == IslemTuru.EntityInsert)
                {
                    oldEntity = new HesapPlani();
                    id = BaseIslemTuru.IdOlustur((HesapPlani)oldEntity);
                    txtKod.Text = ((HesapPlaniBll)bll).YeniKodVer();
                    tglDurum.IsOn = true;
                    txtHesapAdi.Text = string.Empty;
                    cmbHesapTipi.EditValue = "B - Borç";
                    txtAciklama.Text = string.Empty;
                    txtUstHesap.Id = null;
                    txtUstHesap.EditValue = null;
                }
                else
                {
                    oldEntity = ((HesapPlaniBll)bll)
                        .Single(FilterFunctions.Filter<HesapPlani>(id));
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    NesneyiKontrollereBagla();
                }
                break;
            }
        }

        /// <summary>
        /// Update modunda kayıt verilerini kontrollere bağlar.
        /// HesapPlaniS cast — UstHesapAdi ve UstHesapKodu JOIN ile gelir.
        /// txtUstHesap: "Kod - HesapAdi" formatında gösterilir.
        /// </summary>
        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;

            // Single() → HesapPlaniS döndürür
            var e = oldEntity as HesapPlaniS;
            if (e == null) return;

            txtKod.Text = e.Kod;
            txtHesapAdi.Text = e.HesapAdi;
            txtAciklama.Text = e.Aciklama;
            tglDurum.IsOn = e.Durum;

            // "B" → "B - Borç", "A" → "A - Alacak"
            cmbHesapTipi.EditValue = e.HesapTipi == "B" ? "B - Borç"
                                   : e.HesapTipi == "A" ? "A - Alacak"
                                   : "B - Borç";

            // Üst hesap: "Kod - HesapAdi" formatında göster
            txtUstHesap.Id = e.UstHesapId;
            txtUstHesap.EditValue = e.UstHesapId.HasValue
                ? $"{e.UstHesapKodu} - {e.UstHesapAdi}" // "100 - Kasa"
                : null;
        }

        /// <summary>
        /// Kontrol değerlerinden yeni HesapPlani entity'si oluşturur.
        /// HesapTipi: "B - Borç"[0] → "B", "A - Alacak"[0] → "A".
        /// </summary>
        protected override void GuncelNesneOlustur()
        {
            // "B - Borç" → "B", "A - Alacak" → "A"
            var tip = cmbHesapTipi.EditValue?.ToString();
            var hesapTipi = (tip != null && tip.Length > 0) ? tip.Substring(0, 1) : "B";

            currentEntity = new HesapPlani
            {
                Id = id,
                Kod = txtKod.Text,
                HesapAdi = txtHesapAdi.Text,
                HesapTipi = hesapTipi,   // DB StringLength(1) — "B" veya "A"
                Aciklama = txtAciklama.Text,
                UstHesapId = txtUstHesap.Id,
                Durum = tglDurum.IsOn
            };
            ButonEnabledDurumu();
        }

        /// <summary>
        /// txtUstHesap → HesapPlaniListForm dialog açılır.
        /// Seçilen HesapPlaniL DTO'dan Id ve "Kod - HesapAdi" formatında gösterim.
        /// </summary>
        protected override void SecimYap(object sender)
        {
            if (!(sender is MyButtonEdit btn)) return;

            if (btn == txtUstHesap)
            {
                var entity = ShowListForms<HesapPlaniListForm>
                    .ShowDialogListForm(KartTuru.HesapPlani, txtUstHesap.Id);
                if (entity == null) return;

                var hp = entity as HesapPlaniL;
                if (hp == null) return;

                txtUstHesap.Id = hp.Id;
                // "100 - Kasa" formatında göster
                txtUstHesap.EditValue = $"{hp.Kod} - {hp.HesapAdi}";
                GuncelNesneOlustur(); // Kaydet butonunu aktifleştir
            }
        }

        /// <summary>Yeni hesap planı ekler. Aynı Kod ile başka kayıt olamaz.</summary>
        protected override bool EntityInsert()
            => ((HesapPlaniBll)bll).Insert(currentEntity, x => x.Kod == currentEntity.Kod);

        /// <summary>Hesap planını günceller. Aynı Kod, farklı Id'li başka kayıt olamaz.</summary>
        protected override bool EntityUpdate()
            => ((HesapPlaniBll)bll).Update(oldEntity, currentEntity,
                x => x.Kod == currentEntity.Kod && x.Id != currentEntity.Id);
    }
}