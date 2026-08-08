// =============================================================================
// DOSYA   : OzelKodEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / OzelKodForms
// AMAÇ    : Özel kod kartı ekleme ve düzenleme formu.
//           KodTuru ve KartTuru enum ComboBox'lardan seçilir.
// KONTROLLER (Designer.cs'de tanımlı):
//   myDataLayoutControl1 — DataLayoutControl
//   txtKod               — MyKodTextEdit
//   txtOzelKodAdi        — MyTextEdit     (ZorunluAlan: "Özel Kod Adı")
//   cmbKodTuru           — MyComboBoxEdit (OzelKodTuru enum — Description string)
//   cmbKartTuru          — MyComboBoxEdit (KartTuru enum — Description string)
//   txtAciklama          — MyMemoEdit
//   !! tglDurum YOK !!   — OzelKod : BaseEntity → Durum alanı yoktur
// COMBOBOX KURALI:
//   Properties.Items.Add() ile Description string eklenir (DataSource DEĞİL).
//   EditValue → .ToName() ile atanır, okunurken .GetEnum<>() ile geri çevrilir.
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;

namespace ToptanSatisTakip.UI.Win.Forms.OzelKodForms
{
    /// <summary>
    /// Özel kod kartı düzenleme formu.
    /// OzelKod : BaseEntity'den türer → Durum alanı YOKTUR.
    /// tglDurum kontrolü EKLENMEZ, GuncelNesneOlustur'da Durum atanmaz.
    /// KodTuru ve KartTuru ComboBox ile seçilir (Properties.Items.Add yöntemi).
    /// </summary>
    public partial class OzelKodEditForm : BaseEditForm
    {
        /// <summary>
        /// Constructor — BLL, KartTuru atanır.
        /// ComboBox'lar EventsLoad öncesi doldurulur (DevExpress kuralı).
        /// </summary>
        public OzelKodEditForm()
        {
            InitializeComponent();
            bll = new OzelKodBll(this);
            kartTuru = KartTuru.OzelKod;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Özel Kod Kartı";

            // OzelKodTuru enum → cmbKodTuru items (Description string olarak eklenir)
            cmbKodTuru.Properties.Items.Clear();
            foreach (var item in EnumFunctions.GetEnumList<OzelKodTuru>())
                cmbKodTuru.Properties.Items.Add(item.Value); // "Özel Kod-1", "Özel Kod-2" ...

            // KartTuru enum → cmbKartTuru items (tüm kart türleri listelenir)
            cmbKartTuru.Properties.Items.Clear();
            foreach (var item in EnumFunctions.GetEnumList<KartTuru>())
                cmbKartTuru.Properties.Items.Add(item.Value); // "Banka Kartı", "Plasiyer Kartı" ...

            EventsLoad();
        }

        /// <summary>
        /// Formu Insert veya Update moduna göre doldurur.
        /// Insert: ComboBox'lar varsayılan değerlerle açılır.
        /// Update: OzelKodBll.Single() → OzelKod entity gelir, kontrollere bağlanır.
        /// </summary>
        protected internal override void Yukle()
        {
            while (true)
            {
                if (BaseIslemTuru == IslemTuru.EntityInsert)
                {
                    oldEntity = new OzelKod();
                    id = BaseIslemTuru.IdOlustur((OzelKod)oldEntity);
                    txtKod.Text = ((OzelKodBll)bll).YeniKodVer();
                    txtOzelKodAdi.Text = string.Empty;
                    // Varsayılan enum değerleri Description string olarak atanır
                    cmbKodTuru.EditValue = OzelKodTuru.OzelKod1.ToName(); // "Özel Kod-1"
                    cmbKartTuru.EditValue = null;
                    txtAciklama.Text = string.Empty;
                    // tglDurum YOK — OzelKod'da Durum alanı yok
                }
                else
                {
                    // Id bazlı filtre — BaseEntity'de Durum yok
                    oldEntity = ((OzelKodBll)bll).Single(x => x.Id == id);
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    NesneyiKontrollereBagla();
                }
                break;
            }
        }

        /// <summary>
        /// Update modunda kayıt verilerini form kontrollerine bağlar.
        /// Enum değerleri .ToName() ile Description string'e çevrilir.
        /// </summary>
        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;
            var e = (OzelKod)oldEntity;
            txtKod.Text = e.Kod;
            txtOzelKodAdi.Text = e.OzelKodAdi;
            cmbKodTuru.EditValue = e.KodTuru.ToName();  // enum → "Özel Kod-1" string
            cmbKartTuru.EditValue = e.KartTuru.ToName(); // enum → "Banka Kartı" string
            txtAciklama.Text = e.Aciklama;
            // tglDurum YOK
        }

        /// <summary>
        /// Kontrol değerlerinden yeni OzelKod entity'si oluşturur.
        /// EditValue string → .GetEnum() ile enum değerine çevrilir.
        /// Durum alanı YOKTUR — entity'ye atanmaz.
        /// </summary>
        protected override void GuncelNesneOlustur()
        {
            currentEntity = new OzelKod
            {
                Id = id,
                Kod = txtKod.Text,
                OzelKodAdi = txtOzelKodAdi.Text,
                // Description string → enum: "Özel Kod-1" → OzelKodTuru.OzelKod1
                KodTuru = (cmbKodTuru.EditValue?.ToString() ?? "").GetEnum<OzelKodTuru>(),
                // Description string → enum: "Banka Kartı" → KartTuru.Banka
                KartTuru = (cmbKartTuru.EditValue?.ToString() ?? "").GetEnum<KartTuru>(),
                Aciklama = txtAciklama.Text
                // Durum YOK — OzelKod : BaseEntity
            };
            ButonEnabledDurumu();
        }

        /// <summary>Yeni özel kod ekler. Aynı Kod ile başka kayıt olamaz.</summary>
        protected override bool EntityInsert()
            => ((OzelKodBll)bll).Insert(currentEntity, x => x.Kod == currentEntity.Kod);

        /// <summary>Özel kodu günceller. Aynı Kod, farklı Id'li başka kayıt olamaz.</summary>
        protected override bool EntityUpdate()
            => ((OzelKodBll)bll).Update(oldEntity, currentEntity,
                x => x.Kod == currentEntity.Kod && x.Id != currentEntity.Id);
    }
}