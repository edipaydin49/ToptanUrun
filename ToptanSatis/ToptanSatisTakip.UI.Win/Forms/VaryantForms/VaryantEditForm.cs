// =============================================================================
// DOSYA   : VaryantEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / VaryantForms
// AMAÇ    : Varyant kartı ekleme ve düzenleme formu.
//           BedenTuru ComboBox ile seçilir.
//           txtUrunGrubu → UrunGrubuListForm dialog ile seçilir.
// KONTROLLER (Designer.cs'de tanımlı):
//   myDataLayoutControl1 — DataLayoutControl
//   txtKod               — MyKodTextEdit
//   txtVaryantAdi        — MyTextEdit     (ZorunluAlan: "Varyant Adı")
//   cmbBedenTuru         — MyComboBoxEdit (BedenTuru enum — Description string)
//   txtUrunGrubu         — MyButtonEdit   (ZorunluAlan: "Ürün Grubu")
//   txtAciklama          — MyMemoEdit
//   tglDurum             — MyToggleSwitch
// COMBOBOX: Properties.Items.Add() ile Description string eklenir.
//           EditValue → .ToName() ile atanır, okunurken .GetEnum<>() ile çevrilir.
// NESNE    : NesneyiKontrollereBagla'da oldEntity → VaryantS cast edilir.
//           VaryantS : Varyant + UrunGrubuAdi (JOIN ile gelir).
//           UrunGrubu?.UrunGrubuAdi KULLANILMAZ — navigation yüklenmez.
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Forms.UrunGrubuForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;
using ToptanSatisTakip.UI.Win.UserControls.Controls;

namespace ToptanSatisTakip.UI.Win.Forms.VaryantForms
{
    /// <summary>
    /// Varyant kartı düzenleme formu.
    /// BedenTuru ComboBox (Properties.Items) ile seçilir.
    /// UrunGrubu zorunludur; UrunGrubuListForm'dan seçilir.
    /// NesneyiKontrollereBagla'da VaryantS DTO cast edilir
    /// (UrunGrubuAdi JOIN ile gelen alandır — null gelmez).
    /// </summary>
    public partial class VaryantEditForm : BaseEditForm
    {
        /// <summary>
        /// Constructor — BLL, KartTuru atanır.
        /// BedenTuru enum ComboBox EventsLoad öncesi doldurulur.
        /// EventsLoad() → BindButtonEditEvents() txtUrunGrubu butonunu otomatik bağlar.
        /// </summary>
        public VaryantEditForm()
        {
            InitializeComponent();
            bll = new VaryantBll(this);
            kartTuru = KartTuru.Varyant;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Varyant Kartı";

            // BedenTuru enum → cmbBedenTuru items (Description string olarak eklenir)
            // DevExpress ComboBoxEdit: DataSource DEĞİL, Properties.Items.Add kullanılır
            cmbBedenTuru.Properties.Items.Clear();
            foreach (var item in EnumFunctions.GetEnumList<BedenTuru>())
                cmbBedenTuru.Properties.Items.Add(item.Value); // "Standart Tek Beden", "Karışık" vb.

            EventsLoad();
        }

        /// <summary>
        /// Formu Insert veya Update moduna göre doldurur.
        /// Insert: cmbBedenTuru varsayılan değerle açılır, txtUrunGrubu null.
        /// Update: VaryantBll.Single() → VaryantS DTO, NesneyiKontrollereBagla çağrılır.
        /// </summary>
        protected internal override void Yukle()
        {
            while (true)
            {
                if (BaseIslemTuru == IslemTuru.EntityInsert)
                {
                    oldEntity = new Varyant();
                    id = BaseIslemTuru.IdOlustur((Varyant)oldEntity);
                    txtKod.Text = ((VaryantBll)bll).YeniKodVer();
                    tglDurum.IsOn = true;
                    txtVaryantAdi.Text = string.Empty;
                    // Varsayılan enum Description string olarak atanır
                    cmbBedenTuru.EditValue = BedenTuru.StandartTekBeden.ToName();
                    txtAciklama.Text = string.Empty;
                    txtUrunGrubu.Id = null;
                    txtUrunGrubu.EditValue = null;
                }
                else
                {
                    oldEntity = ((VaryantBll)bll).Single(FilterFunctions.Filter<Varyant>(id));
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    NesneyiKontrollereBagla();
                }
                break;
            }
        }

        /// <summary>
        /// Update modunda kayıt verilerini kontrollere bağlar.
        /// ÖNEMLI: oldEntity → VaryantS cast edilir.
        /// VaryantS içinde UrunGrubuAdi (JOIN ile gelir) mevcuttur.
        /// Varyant.BedenTuru → .ToName() ile Description string'e çevrilir (ComboBox eşleşmesi).
        /// </summary>
        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;

            // Single() → VaryantS DTO döndürür (UrunGrubuAdi JOIN ile gelir)
            var e = oldEntity as VaryantS;
            if (e == null) return;

            txtKod.Text = e.Kod;
            txtVaryantAdi.Text = e.VaryantAdi;
            // enum → Description string (ComboBox items ile eşleşmesi için zorunlu)
            cmbBedenTuru.EditValue = e.BedenTuru.ToName();
            txtAciklama.Text = e.Aciklama;
            txtUrunGrubu.Id = e.UrunGrubuId;
            txtUrunGrubu.EditValue = e.UrunGrubuAdi; // JOIN ile gelen DTO alanı (null gelmez)
            tglDurum.IsOn = e.Durum;
        }

        /// <summary>
        /// Kontrol değerlerinden yeni Varyant entity'si oluşturur.
        /// cmbBedenTuru.EditValue (Description string) → .GetEnum() ile enum'a çevrilir.
        /// UrunGrubuId zorunludur — ZorunluAlan attribute validation ile kontrol edilir.
        /// </summary>
        protected override void GuncelNesneOlustur()
        {
            currentEntity = new Varyant
            {
                Id = id,
                Kod = txtKod.Text,
                VaryantAdi = txtVaryantAdi.Text,
                // Description string → enum: "Standart Tek Beden" → BedenTuru.StandartTekBeden
                BedenTuru = (cmbBedenTuru.EditValue?.ToString() ?? "").GetEnum<BedenTuru>(),
                Aciklama = txtAciklama.Text,
                UrunGrubuId = txtUrunGrubu.Id ?? 0,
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

        /// <summary>Yeni varyant ekler. Aynı Kod ile başka kayıt olamaz.</summary>
        protected override bool EntityInsert()
            => ((VaryantBll)bll).Insert(currentEntity, x => x.Kod == currentEntity.Kod);

        /// <summary>Varyantı günceller. Aynı Kod, farklı Id'li başka kayıt olamaz.</summary>
        protected override bool EntityUpdate()
            => ((VaryantBll)bll).Update(oldEntity, currentEntity,
                x => x.Kod == currentEntity.Kod && x.Id != currentEntity.Id);
    }
}