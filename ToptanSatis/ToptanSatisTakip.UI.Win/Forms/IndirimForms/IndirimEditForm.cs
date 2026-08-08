// =============================================================================
// DOSYA   : IndirimEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / IndirimForms
// AMAÇ    : İndirim kartı ekleme ve düzenleme formu.
//           ALT TABLOLU İLK FORM — İndirim Ürün Bilgileri grid'i içerir.
//           İndirimin hangi Stok / Ürün Grubu / Ürün Kategorisi'ne
//           uygulanacağı alt tabloda satır satır tanımlanır.
//           Alt tablo, referans proje (OgrenciTakip) IndiriminUygulanacagiHizmetler
//           Table ile aynı desende, ToptanSatis'in kendi BaseTablo kalıbını
//           (RolYetkileriTable/SiparisKalemleriTable ile aynı) izleyen
//           IndirimUrunBilgileriTable UserControl'üne taşındı — eski ad-hoc
//           GridControl + BindingList + MessageBox mekanizması kaldırıldı.
// KONTROLLER (Designer.cs'de tanımlı):
//   myDataLayoutControl1     — DataLayoutControl (Dock=Top)
//   txtKod                   — MyKodTextEdit
//   txtIndirimAdi            — MyTextEdit     (ZorunluAlan: "İndirim Adı")
//   txtIndirimTuru           — MyButtonEdit   → IndirimTuruListForm (ZorunluAlan)
//   txtIndirimOrani          — MyCalcEdit     (ZorunluAlan)
//   txtOzelKod1              — MyButtonEdit   → OzelKodListForm
//   txtOzelKod2              — MyButtonEdit   → OzelKodListForm
//   txtAciklama              — MyMemoEdit
//   tglDurum                 — MyToggleSwitch
//   indirimUrunBilgileriTable — IndirimUrunBilgileriTable (Dock=Fill, BaseTablo türevi)
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Forms.IndirimTuruForms;
using ToptanSatisTakip.UI.Win.Forms.OzelKodForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;
using ToptanSatisTakip.UI.Win.UserControls.Controls;

namespace ToptanSatisTakip.UI.Win.Forms.IndirimForms
{
    /// <summary>
    /// İndirim kartı düzenleme formu.
    /// İndirim kapsamı (Stok/Ürün Grubu/Ürün Kategorisi) alt tablosu
    /// indirimUrunBilgileriTable (BaseTablo türevi) ile yönetilir —
    /// kaydetme akışı diğer tüm alt tablolu formlarla aynı (bkz. TabloYukle/Kaydet).
    /// </summary>
    public partial class IndirimEditForm : BaseEditForm
    {
        /// <summary>
        /// Constructor — BLL, KartTuru atanır.
        /// </summary>
        public IndirimEditForm()
        {
            InitializeComponent();
            bll = new IndirimBll(this);
            kartTuru = KartTuru.Indirim;
            dataLayoutControl = myDataLayoutControl1;
            Text = "İndirim Kartı";

            EventsLoad();
        }

        // ── BaseEditForm Overrides ────────────────────────────────────────────

        /// <summary>
        /// Alt tablo UserControl'ünü yükler — diğer tüm BaseTablo'lu
        /// EditForm'larla aynı desen.
        /// </summary>
        protected override void TabloYukle()
        {
            indirimUrunBilgileriTable.OwnerForm = this;
            indirimUrunBilgileriTable.Yukle();
        }

        /// <summary>
        /// Formu Insert veya Update moduna göre doldurur.
        /// Alt tablo TabloYukle() ile Yukle()'nin sonunda ayrıca doldurulur.
        /// </summary>
        protected internal override void Yukle()
        {
            while (true)
            {
                if (BaseIslemTuru == IslemTuru.EntityInsert)
                {
                    oldEntity = new Indirim();
                    id = BaseIslemTuru.IdOlustur((Indirim)oldEntity);
                    txtKod.Text = ((IndirimBll)bll).YeniKodVer();
                    tglDurum.IsOn = true;
                    txtIndirimAdi.Text = string.Empty;
                    txtIndirimOrani.Value = 0;
                    txtAciklama.Text = string.Empty;
                    txtIndirimTuru.Id = null; txtIndirimTuru.EditValue = null;
                    txtOzelKod1.Id = null; txtOzelKod1.EditValue = null;
                    txtOzelKod2.Id = null; txtOzelKod2.EditValue = null;
                }
                else
                {
                    oldEntity = ((IndirimBll)bll).Single(FilterFunctions.Filter<Indirim>(id));
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    NesneyiKontrollereBagla();
                }
                break;
            }

            TabloYukle();
        }

        /// <summary>
        /// Update modunda kayıt verilerini kontrollere bağlar.
        /// (IndirimS) cast — IndirimTuruAdi, OzelKod adları JOIN ile gelir.
        /// Alt tablo kayıtları TabloYukle() → indirimUrunBilgileriTable.Yukle()
        /// ile Yukle()'nin sonunda ayrıca yüklenir.
        /// </summary>
        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;

            var e = oldEntity as IndirimS;
            if (e == null) return;

            txtKod.Text = e.Kod;
            txtIndirimAdi.Text = e.IndirimAdi;
            txtIndirimOrani.Value = e.IndirimOrani;
            txtAciklama.Text = e.Aciklama;
            tglDurum.IsOn = e.Durum;
            txtIndirimTuru.Id = e.IndirimTuruId;
            txtIndirimTuru.EditValue = e.IndirimTuruAdi;
            txtOzelKod1.Id = e.OzelKod1Id;
            txtOzelKod1.EditValue = e.OzelKod1Adi;
            txtOzelKod2.Id = e.OzelKod2Id;
            txtOzelKod2.EditValue = e.OzelKod2Adi;
        }

        /// <summary>
        /// Kontrol değerlerinden yeni Indirim entity'si oluşturur.
        /// NOT: Alt tablo satırları burada entity'ye bağlanmaz.
        /// Alt tablo satırları EntityInsert()/EntityUpdate() içinde
        /// indirimUrunBilgileriTable.Kaydet() ile ayrıca kaydedilir
        /// (diğer tüm BaseTablo'lu formlarla aynı desen).
        /// </summary>
        protected override void GuncelNesneOlustur()
        {
            currentEntity = new Indirim
            {
                Id = id,
                Kod = txtKod.Text,
                IndirimAdi = txtIndirimAdi.Text,
                IndirimTuruId = txtIndirimTuru.Id ?? 0,
                IndirimOrani = txtIndirimOrani.Value,
                Aciklama = txtAciklama.Text,
                OzelKod1Id = txtOzelKod1.Id,
                OzelKod2Id = txtOzelKod2.Id,
                Durum = tglDurum.IsOn
            };
            ButonEnabledDurumu();
        }

        /// <summary>
        /// txtIndirimTuru → IndirimTuruListForm,
        /// txtOzelKod1/2 → OzelKodListForm.
        /// </summary>
        protected override void SecimYap(object sender)
        {
            if (!(sender is MyButtonEdit btn)) return;

            if (btn == txtIndirimTuru)
            {
                var entity = ShowListForms<IndirimTuruListForm>
                    .ShowDialogListForm(KartTuru.IndirimTuru, txtIndirimTuru.Id);
                if (entity == null) return;
                var it = entity as IndirimTuruL;
                if (it == null) return;
                txtIndirimTuru.Id = it.Id;
                txtIndirimTuru.EditValue = it.IndirimTuruAdi;
            }
            else if (btn == txtOzelKod1 || btn == txtOzelKod2)
            {
                var entity = ShowListForms<OzelKodListForm>
                    .ShowDialogListForm(KartTuru.OzelKod, btn.Id, KartTuru.Indirim);
                if (entity == null) return;
                var ok = entity as OzelKodL;
                if (ok == null) return;
                btn.Id = ok.Id;
                btn.EditValue = ok.OzelKodAdi;
            }
        }

        /// <summary>Yeni indirim + alt tablo satırlarını ekler.</summary>
        protected override bool EntityInsert()
            => ((IndirimBll)bll).Insert(currentEntity, x => x.Kod == currentEntity.Kod)
                && indirimUrunBilgileriTable.Kaydet();

        /// <summary>İndirimi ve alt tablosunu günceller.</summary>
        protected override bool EntityUpdate()
            => ((IndirimBll)bll).Update(oldEntity, currentEntity,
                x => x.Kod == currentEntity.Kod && x.Id != currentEntity.Id)
                && indirimUrunBilgileriTable.Kaydet();
    }
}