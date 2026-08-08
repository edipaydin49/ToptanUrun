// =============================================================================
// DOSYA   : UrunGrubuEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / UrunGrubuForms
// AMAÇ    : Ürün grubu kartı ekleme ve düzenleme formu.
//           txtOzelKod1 ve txtOzelKod2 → OzelKodListForm dialog ile seçilir.
// KONTROLLER (Designer.cs'de tanımlı):
//   myDataLayoutControl1 — DataLayoutControl
//   txtKod               — MyKodTextEdit
//   txtUrunGrubuAdi      — MyTextEdit     (ZorunluAlan: "Ürün Grubu Adı")
//   txtOzelKod1          — MyButtonEdit   → OzelKodListForm açılır
//   txtOzelKod2          — MyButtonEdit   → OzelKodListForm açılır
//   txtAciklama          — MyMemoEdit
//   tglDurum             — MyToggleSwitch
// SECIM    : ShowDialogListForm → OzelKodL DTO döndürür.
//           ((OzelKodL)entity).OzelKodAdi ile EditValue atanır.
// NESNE    : NesneyiKontrollereBagla'da oldEntity → UrunGrubuS cast edilir.
//           UrunGrubuS : UrunGrubu + OzelKod1Adi + OzelKod2Adi (JOIN ile gelir).
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Forms.OzelKodForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;
using ToptanSatisTakip.UI.Win.UserControls.Controls;

namespace ToptanSatisTakip.UI.Win.Forms.UrunGrubuForms
{
    /// <summary>
    /// Ürün grubu kartı düzenleme formu.
    /// OzelKod1 ve OzelKod2 alanları MyButtonEdit ile OzelKodListForm'dan seçilir.
    /// NesneyiKontrollereBagla'da UrunGrubuS DTO'su cast edilir
    /// (OzelKod1Adi ve OzelKod2Adi JOIN ile gelen alanlardır).
    /// </summary>
    public partial class UrunGrubuEditForm : BaseEditForm
    {
        /// <summary>
        /// Constructor — BLL, KartTuru ve DataLayoutControl atanır.
        /// EventsLoad() → BindButtonEditEvents() txtOzelKod1/2 butonlarını otomatik bağlar.
        /// </summary>
        public UrunGrubuEditForm()
        {
            InitializeComponent();
            bll = new UrunGrubuBll(this);
            kartTuru = KartTuru.UrunGrubu;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Ürün Grubu Kartı";
            EventsLoad();
        }

        /// <summary>
        /// Formu Insert veya Update moduna göre doldurur.
        /// Insert: tüm kontroller sıfırlanır, OzelKod butonları null.
        /// Update: UrunGrubuBll.Single() → UrunGrubuS DTO, NesneyiKontrollereBagla çağrılır.
        /// </summary>
        protected internal override void Yukle()
        {
            while (true)
            {
                if (BaseIslemTuru == IslemTuru.EntityInsert)
                {
                    oldEntity = new UrunGrubu();
                    id = BaseIslemTuru.IdOlustur((UrunGrubu)oldEntity);
                    txtKod.Text = ((UrunGrubuBll)bll).YeniKodVer();
                    tglDurum.IsOn = true;
                    txtUrunGrubuAdi.Text = string.Empty;
                    txtAciklama.Text = string.Empty;
                    txtOzelKod1.Id = null;
                    txtOzelKod1.EditValue = null;
                    txtOzelKod2.Id = null;
                    txtOzelKod2.EditValue = null;
                }
                else
                {
                    oldEntity = ((UrunGrubuBll)bll).Single(FilterFunctions.Filter<UrunGrubu>(id));
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    NesneyiKontrollereBagla();
                }
                break;
            }
        }

        /// <summary>
        /// Update modunda kayıt verilerini kontrollere bağlar.
        /// oldEntity → UrunGrubuS cast edilir (OzelKod1Adi ve OzelKod2Adi JOIN alanları).
        /// UrunGrubuBll.Single() UrunGrubuS döndürdüğünden bu cast güvenlidir.
        /// </summary>
        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;

            // Single() → UrunGrubuS DTO döndürür; UrunGrubu entity'si değil
            var e = oldEntity as UrunGrubuS;
            if (e == null) return;

            txtKod.Text = e.Kod;
            txtUrunGrubuAdi.Text = e.UrunGrubuAdi;
            txtAciklama.Text = e.Aciklama;
            txtOzelKod1.Id = e.OzelKod1Id;
            txtOzelKod1.EditValue = e.OzelKod1Adi; // JOIN ile gelen DTO alanı
            txtOzelKod2.Id = e.OzelKod2Id;
            txtOzelKod2.EditValue = e.OzelKod2Adi; // JOIN ile gelen DTO alanı
            tglDurum.IsOn = e.Durum;
        }

        /// <summary>
        /// Kontrol değerlerinden yeni UrunGrubu entity'si oluşturur.
        /// OzelKod1Id/2Id null olabilir (isteğe bağlı alan).
        /// </summary>
        protected override void GuncelNesneOlustur()
        {
            currentEntity = new UrunGrubu
            {
                Id = id,
                Kod = txtKod.Text,
                UrunGrubuAdi = txtUrunGrubuAdi.Text,
                Aciklama = txtAciklama.Text,
                OzelKod1Id = txtOzelKod1.Id, // null olabilir
                OzelKod2Id = txtOzelKod2.Id, // null olabilir
                Durum = tglDurum.IsOn
            };
            ButonEnabledDurumu();
        }

        /// <summary>
        /// MyButtonEdit tıklaması ile OzelKodListForm popup açılır.
        /// txtOzelKod1 veya txtOzelKod2 için tek metot — btn referansı ile ayrılır.
        /// Dönen entity → OzelKodL DTO cast edilir (OzelKodBll.List() OzelKodL döndürür).
        /// BaseEditForm.BindButtonEditEvents() bu metodu otomatik çağırır.
        /// </summary>
        protected override void SecimYap(object sender)
        {
            if (!(sender is MyButtonEdit btn)) return;

            if (btn == txtOzelKod1 || btn == txtOzelKod2)
            {
                // ShowDialogListForm → OzelKodL DTO döner (OzelKod entity'si değil)
                var entity = ShowListForms<OzelKodListForm>
                    .ShowDialogListForm(KartTuru.OzelKod, btn.Id, KartTuru.UrunGrubu);
                if (entity == null) return;

                var ozelKod = entity as OzelKodL;
                if (ozelKod == null) return;

                // Hangi butona tıklandıysa o butonun Id ve EditValue'su güncellenir
                btn.Id = ozelKod.Id;
                btn.EditValue = ozelKod.OzelKodAdi;
            }
        }

        /// <summary>Yeni ürün grubu ekler. Aynı Kod ile başka kayıt olamaz.</summary>
        protected override bool EntityInsert()
            => ((UrunGrubuBll)bll).Insert(currentEntity, x => x.Kod == currentEntity.Kod);

        /// <summary>Ürün grubunu günceller. Aynı Kod, farklı Id'li başka kayıt olamaz.</summary>
        protected override bool EntityUpdate()
            => ((UrunGrubuBll)bll).Update(oldEntity, currentEntity,
                x => x.Kod == currentEntity.Kod && x.Id != currentEntity.Id);
    }
}