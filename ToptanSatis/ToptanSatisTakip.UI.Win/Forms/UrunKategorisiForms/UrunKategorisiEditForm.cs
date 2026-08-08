// =============================================================================
// DOSYA   : UrunKategorisiEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / UrunKategorisiForms
// AMAÇ    : Ürün kategorisi kartı ekleme ve düzenleme formu.
//           txtUrunGrubu → UrunGrubuListForm dialog ile seçilir.
// KONTROLLER (Designer.cs'de tanımlı):
//   myDataLayoutControl1 — DataLayoutControl
//   txtKod               — MyKodTextEdit
//   txtUrunKategoriAdi   — MyTextEdit     (ZorunluAlan: "Kategori Adı")
//   txtUrunGrubu         — MyButtonEdit   → UrunGrubuListForm açılır (ZorunluAlan)
//   txtAciklama          — MyMemoEdit
//   tglDurum             — MyToggleSwitch
// SECIM    : ShowDialogListForm → UrunGrubuL DTO döndürür.
//           ((UrunGrubuL)entity).UrunGrubuAdi ile EditValue atanır.
// NESNE    : NesneyiKontrollereBagla'da oldEntity → UrunKategorisiS cast edilir.
//           UrunKategorisiS : UrunKategorisi + UrunGrubuAdi (JOIN ile gelir).
//           UrunGrubu?.UrunGrubuAdi yerine DTO'daki UrunGrubuAdi kullanılır —
//           bu sayede listeden seçim sonrası ürün grubu adı doğru görünür.
// HATA     : oldEntity doğrudan (UrunKategorisi) cast yapılırsa
//           UrunGrubuAdi null gelir çünkü entity navigation yüklemez.
//           DOĞRU: (UrunKategorisiS) cast yapılmalıdır.
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Forms.UrunGrubuForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;
using ToptanSatisTakip.UI.Win.UserControls.Controls;

namespace ToptanSatisTakip.UI.Win.Forms.UrunKategorisiForms
{
    /// <summary>
    /// Ürün kategorisi kartı düzenleme formu.
    /// UrunGrubu alanı zorunludur; MyButtonEdit ile UrunGrubuListForm'dan seçilir.
    /// NesneyiKontrollereBagla'da UrunKategorisiS DTO cast edilir
    /// (UrunGrubuAdi JOIN ile gelen alandır — null gelmez).
    /// </summary>
    public partial class UrunKategorisiEditForm : BaseEditForm
    {
        /// <summary>
        /// Constructor — BLL, KartTuru ve DataLayoutControl atanır.
        /// EventsLoad() → BindButtonEditEvents() txtUrunGrubu butonunu otomatik bağlar.
        /// </summary>
        public UrunKategorisiEditForm()
        {
            InitializeComponent();
            bll = new UrunKategorisiBll(this);
            kartTuru = KartTuru.UrunKategorisi;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Ürün Kategorisi Kartı";
            EventsLoad();
        }

        /// <summary>
        /// Formu Insert veya Update moduna göre doldurur.
        /// Insert: tüm kontroller sıfırlanır.
        /// Update: UrunKategorisiBll.Single() → UrunKategorisiS DTO,
        ///         NesneyiKontrollereBagla çağrılır.
        /// </summary>
        protected internal override void Yukle()
        {
            while (true)
            {
                if (BaseIslemTuru == IslemTuru.EntityInsert)
                {
                    oldEntity = new UrunKategorisi();
                    id = BaseIslemTuru.IdOlustur((UrunKategorisi)oldEntity);
                    txtKod.Text = ((UrunKategorisiBll)bll).YeniKodVer();
                    tglDurum.IsOn = true;
                    txtUrunKategoriAdi.Text = string.Empty;
                    txtAciklama.Text = string.Empty;
                    txtUrunGrubu.Id = null;
                    txtUrunGrubu.EditValue = null;
                }
                else
                {
                    oldEntity = ((UrunKategorisiBll)bll).Single(
                        FilterFunctions.Filter<UrunKategorisi>(id));
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    NesneyiKontrollereBagla();
                }
                break;
            }
        }

        /// <summary>
        /// Update modunda kayıt verilerini kontrollere bağlar.
        /// ÖNEMLI: oldEntity → UrunKategorisiS cast edilir.
        /// UrunKategorisiS içinde UrunGrubuAdi (JOIN ile gelir) mevcuttur.
        /// Doğrudan (UrunKategorisi) cast yapılırsa UrunGrubu?.UrunGrubuAdi
        /// navigation yüklenmediği için null gelir — bu hataya yol açar.
        /// </summary>
        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;

            // Single() → UrunKategorisiS DTO döndürür (UrunGrubuAdi JOIN ile gelir)
            var e = oldEntity as UrunKategorisiS;
            if (e == null) return;

            txtKod.Text = e.Kod;
            txtUrunKategoriAdi.Text = e.KategoriAdi;
            txtAciklama.Text = e.Aciklama;
            txtUrunGrubu.Id = e.UrunGrubuId;
            txtUrunGrubu.EditValue = e.UrunGrubuAdi; // JOIN ile gelen DTO alanı (null gelmez)
            tglDurum.IsOn = e.Durum;
        }

        /// <summary>
        /// Kontrol değerlerinden yeni UrunKategorisi entity'si oluşturur.
        /// UrunGrubuId zorunludur — ZorunluAlan attribute validation ile kontrol edilir.
        /// </summary>
        protected override void GuncelNesneOlustur()
        {
            currentEntity = new UrunKategorisi
            {
                Id = id,
                Kod = txtKod.Text,
                KategoriAdi = txtUrunKategoriAdi.Text,
                Aciklama = txtAciklama.Text,
                UrunGrubuId = txtUrunGrubu.Id ?? 0, // ZorunluAlan ile 0 yakalanır
                Durum = tglDurum.IsOn
            };
            ButonEnabledDurumu();
        }

        /// <summary>
        /// txtUrunGrubu (MyButtonEdit) tıklandığında UrunGrubuListForm açılır.
        /// Dönen entity → UrunGrubuL DTO cast edilir.
        /// BaseEditForm.BindButtonEditEvents() bu metodu otomatik çağırır.
        /// </summary>
        protected override void SecimYap(object sender)
        {
            if (!(sender is MyButtonEdit btn)) return;

            if (btn == txtUrunGrubu)
            {
                // ShowDialogListForm → UrunGrubuL DTO döner (UrunGrubu entity'si değil)
                var entity = ShowListForms<UrunGrubuListForm>
                    .ShowDialogListForm(KartTuru.UrunGrubu, txtUrunGrubu.Id);
                if (entity == null) return;

                var ug = entity as UrunGrubuL;
                if (ug == null) return;

                txtUrunGrubu.Id = ug.Id;
                txtUrunGrubu.EditValue = ug.UrunGrubuAdi;
            }
        }

        /// <summary>Yeni kategori ekler. Aynı Kod ile başka kayıt olamaz.</summary>
        protected override bool EntityInsert()
            => ((UrunKategorisiBll)bll).Insert(currentEntity,
                x => x.Kod == currentEntity.Kod);

        /// <summary>Kategoriyi günceller. Aynı Kod, farklı Id'li başka kayıt olamaz.</summary>
        protected override bool EntityUpdate()
            => ((UrunKategorisiBll)bll).Update(oldEntity, currentEntity,
                x => x.Kod == currentEntity.Kod && x.Id != currentEntity.Id);
    }
}