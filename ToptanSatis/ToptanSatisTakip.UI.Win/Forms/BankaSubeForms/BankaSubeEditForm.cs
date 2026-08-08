// =============================================================================
// DOSYA   : BankaSubeEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / BankaSubeForms
// AMAÇ    : Banka şubesi kartı ekleme ve düzenleme formu.
//           txtBanka (MyButtonEdit) ile banka seçilir → BankaListForm açılır.
// KONTROLLER (Designer.cs'de tanımlı):
//   myDataLayoutControl1 — DataLayoutControl
//   txtKod               — MyKodTextEdit
//   txtSubeAdi           — MyTextEdit     (ZorunluAlan: "Şube Adı")
//   txtBanka             — MyButtonEdit   → BankaListForm açılır (ZorunluAlan)
//   txtAciklama          — MyMemoEdit
//   tglDurum             — MyToggleSwitch
// NESNE   : NesneyiKontrollereBagla'da oldEntity → (BankaSubeS) cast yapılır.
//           BankaSubeS : BankaSube + BankaAdi (JOIN ile SubeBll.Single() tarafından doldurulur).
//           (BankaSube) cast yapılırsa BankaAdi null gelir!
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Forms.BankaForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;
using ToptanSatisTakip.UI.Win.UserControls.Controls;

namespace ToptanSatisTakip.UI.Win.Forms.BankaSubeForms
{
    /// <summary>
    /// Banka şubesi kartı düzenleme formu.
    /// txtBanka butonu ile BankaListForm dialog açılır.
    /// NesneyiKontrollereBagla'da (BankaSubeS) cast edilir
    /// (BankaAdi JOIN ile BankaSubeBll.Single()'dan gelir).
    /// </summary>
    public partial class BankaSubeEditForm : BaseEditForm
    {
        /// <summary>
        /// Constructor — BLL, KartTuru ve DataLayoutControl atanır.
        /// EventsLoad() → BindButtonEditEvents() txtBanka butonunu otomatik bağlar.
        /// </summary>
        public BankaSubeEditForm()
        {
            InitializeComponent();
            bll = new BankaSubeBll(this);
            kartTuru = KartTuru.BankaSube;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Banka Şubesi Kartı";
            EventsLoad();
        }

        /// <summary>
        /// Formu Insert veya Update moduna göre doldurur.
        /// Insert: tüm kontroller sıfırlanır, txtBanka null.
        /// Update: BankaSubeBll.Single() → BankaSubeS DTO gelir.
        /// </summary>
        protected internal override void Yukle()
        {
            while (true)
            {
                if (BaseIslemTuru == IslemTuru.EntityInsert)
                {
                    oldEntity = new BankaSube();
                    id = BaseIslemTuru.IdOlustur((BankaSube)oldEntity);
                    txtKod.Text = ((BankaSubeBll)bll).YeniKodVer();
                    tglDurum.IsOn = true;
                    txtSubeAdi.Text = string.Empty;
                    txtAciklama.Text = string.Empty;
                    txtBanka.Id = null;
                    txtBanka.EditValue = null;
                }
                else
                {
                    oldEntity = ((BankaSubeBll)bll)
                        .Single(FilterFunctions.Filter<BankaSube>(id));
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    NesneyiKontrollereBagla();
                }
                break;
            }
        }

        /// <summary>
        /// Update modunda kayıt verilerini kontrollere bağlar.
        /// ÖNEMLI: oldEntity → (BankaSubeS) cast yapılır — (BankaSube) değil!
        /// BankaSubeS içinde BankaAdi JOIN ile gelir.
        /// (BankaSube) cast yapılırsa BankaAdi null kalır, txtBanka boş görünür.
        /// </summary>
        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;

            // DOĞRU: BankaSubeS cast — BankaAdi JOIN ile BankaSubeBll.Single()'dan gelir
            // YANLIŞ: (BankaSube) cast — navigation property yüklenmez, BankaAdi null olur
            var e = oldEntity as BankaSubeS;
            if (e == null) return;

            txtKod.Text = e.Kod;
            txtSubeAdi.Text = e.SubeAdi;
            txtAciklama.Text = e.Aciklama;
            txtBanka.Id = e.BankaId;
            txtBanka.EditValue = e.BankaAdi; // JOIN ile gelen DTO alanı (null gelmez)
            tglDurum.IsOn = e.Durum;
        }

        /// <summary>
        /// Kontrol değerlerinden yeni BankaSube entity'si oluşturur.
        /// BankaId zorunludur — ZorunluAlan validation ile kontrol edilir.
        /// </summary>
        protected override void GuncelNesneOlustur()
        {
            currentEntity = new BankaSube
            {
                Id = id,
                Kod = txtKod.Text,
                SubeAdi = txtSubeAdi.Text,
                Aciklama = txtAciklama.Text,
                BankaId = txtBanka.Id ?? 0, // ZorunluAlan ile 0 yakalanır
                Durum = tglDurum.IsOn
            };
            ButonEnabledDurumu();
        }

        /// <summary>
        /// txtBanka (MyButtonEdit) tıklandığında BankaListForm açılır.
        /// Dönen entity → BankaL DTO cast edilir (BankaBll.List() BankaL döndürür).
        /// BaseEditForm.BindButtonEditEvents() bu metodu otomatik çağırır.
        /// </summary>
        protected override void SecimYap(object sender)
        {
            if (!(sender is MyButtonEdit btn)) return;

            if (btn == txtBanka)
            {
                // ShowDialogListForm → BankaL DTO döner (Banka entity'si değil)
                var entity = ShowListForms<BankaListForm>
                    .ShowDialogListForm(KartTuru.Banka, txtBanka.Id);
                if (entity == null) return;

                var banka = entity as BankaL;
                if (banka == null) return;

                txtBanka.Id = banka.Id;
                txtBanka.EditValue = banka.BankaAdi;
            }
        }

        /// <summary>Yeni banka şubesi ekler. Aynı Kod ile başka kayıt olamaz.</summary>
        protected override bool EntityInsert()
            => ((BankaSubeBll)bll).Insert(currentEntity, x => x.Kod == currentEntity.Kod);

        /// <summary>Banka şubesini günceller. Aynı Kod, farklı Id'li başka kayıt olamaz.</summary>
        protected override bool EntityUpdate()
            => ((BankaSubeBll)bll).Update(oldEntity, currentEntity,
                x => x.Kod == currentEntity.Kod && x.Id != currentEntity.Id);
    }
}