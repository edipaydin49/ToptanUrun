// =============================================================================
// DOSYA   : StokEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / StokForms
// AMAÇ    : Stok kartı ekleme ve düzenleme formu.
//           Onaylanan mockup tasarımına göre: Kimlik / Sınıflandırma /
//           Birim-Paket / Fiyat-KDV grupları.
// KONTROLLER (Designer.cs'de tanımlı — mockup grupları LayoutControlGroup ile):
//   myDataLayoutControl1   — DataLayoutControl
//   ── Kimlik ──
//   txtKod                 — MyKodTextEdit
//   txtStokAdi             — MyTextEdit    (ZorunluAlan: "Stok Adı")
//   txtBarkod              — MyTextEdit
//   ── Sınıflandırma ──
//   txtUrunGrubu           — MyButtonEdit  → UrunGrubuListForm (ZorunluAlan)
//   txtUrunKategorisi      — MyButtonEdit  → UrunKategorisiListForm (isteğe bağlı)
//   txtMarka               — MyButtonEdit  → MarkaListForm (isteğe bağlı)
//   cmbUrunTuru            — MyComboBoxEdit (UrunTuru: Tayt/Pijama/Diğer)
//   txtOzelKod1/2          — MyButtonEdit  → OzelKodListForm
//   ── Birim / Paket ──
//   txtBirim               — MyButtonEdit  → BirimListForm (ZorunluAlan)
//   txtIkincilBirim        — MyButtonEdit  → BirimListForm (isteğe bağlı — çuval)
//   cmbPaketlemeTuru       — MyComboBoxEdit (PaketlemeTuru enum)
//   txtPaketAdedi          — MySpinEdit    (Tayt=50, Pijama=12)
//   txtCuvaldakiPaketAdedi — MySpinEdit    (Pijama ~45)
//   ── Fiyat / KDV ──
//   txtAlisFiyati          — MyParaEdit
//   txtSatisFiyati         — MyParaEdit
//   cmbKdvSekli            — MyComboBoxEdit (Dahil/Hariç)
//   txtKdvOrani            — MySpinEdit    (byte — Convert.ToByte ile okunur)
//   txtKritikStokMiktari   — MySpinEdit    (decimal — Azalan Malzeme Raporu eşiği)
//   txtStokMiktari         — MySpinEdit    (decimal — açılış/toplam stok miktarı,
//                                            en küçük birim/Adet cinsinden; satış/
//                                            sevkiyat/stok hareketi ile Birim.Carpan'a
//                                            göre otomatik düşer/artar)
//   ── Diğer ──
//   txtAciklama            — MyMemoEdit
//   tglDurum               — MyToggleSwitch
// KURAL   : Ürün Grubu değişince Ürün Kategorisi sıfırlanır
//           (kategori gruba bağlıdır — tutarsız eşleşme önlenir).
//           SpinEdit.Value decimal → Convert.ToInt32/ToByte ile çevrilir
//           ((int)/(byte) direkt cast InvalidCastException fırlatır).
// NESNE   : NesneyiKontrollereBagla'da (StokS) cast — tüm JOIN adları gelir.
// =============================================================================

using System;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Forms.BirimForms;
using ToptanSatisTakip.UI.Win.Forms.MarkaForms;
using ToptanSatisTakip.UI.Win.Forms.OzelKodForms;
using ToptanSatisTakip.UI.Win.Forms.UrunGrubuForms;
using ToptanSatisTakip.UI.Win.Forms.UrunKategorisiForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;
using ToptanSatisTakip.UI.Win.UserControls.Controls;

namespace ToptanSatisTakip.UI.Win.Forms.StokForms
{
    /// <summary>
    /// Stok kartı düzenleme formu.
    /// UrunTuru, PaketlemeTuru ve KdvSekli enum ComboBox'larla seçilir.
    /// Ürün Grubu (zorunlu) değişince kategori sıfırlanır.
    /// NesneyiKontrollereBagla'da StokS cast edilir (JOIN adları gelir).
    /// </summary>
    public partial class StokEditForm : BaseEditForm
    {
        /// <summary>
        /// Constructor — BLL, KartTuru atanır; üç enum ComboBox doldurulur.
        /// ComboBox'lar EventsLoad ÖNCESİ doldurulur (DevExpress kuralı).
        /// </summary>
        public StokEditForm()
        {
            InitializeComponent();
            bll = new StokBll(this);
            kartTuru = KartTuru.Stok;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Stok Kartı";

            // UrunTuru enum → ComboBox (Tayt / Pijama / Diğer)
            cmbUrunTuru.Properties.Items.Clear();
            foreach (var item in EnumFunctions.GetEnumList<UrunTuru>())
                cmbUrunTuru.Properties.Items.Add(item.Value);

            // PaketlemeTuru enum → ComboBox (Tek Beden Paket / Karışık / Çuval ...)
            cmbPaketlemeTuru.Properties.Items.Clear();
            foreach (var item in EnumFunctions.GetEnumList<PaketlemeTuru>())
                cmbPaketlemeTuru.Properties.Items.Add(item.Value);

            // KdvSekli enum → ComboBox (Dahil / Hariç)
            cmbKdvSekli.Properties.Items.Clear();
            foreach (var item in EnumFunctions.GetEnumList<KdvSekli>())
                cmbKdvSekli.Properties.Items.Add(item.Value);

            EventsLoad();
        }

        /// <summary>
        /// Formu Insert veya Update moduna göre doldurur.
        /// Insert varsayılanları: UrunTuru=Tayt, PaketlemeTuru=TekBedenPaket,
        /// KdvSekli=Dahil (entity default'u), PaketAdedi=1.
        /// </summary>
        protected internal override void Yukle()
        {
            while (true)
            {
                if (BaseIslemTuru == IslemTuru.EntityInsert)
                {
                    oldEntity = new Stok();
                    id = BaseIslemTuru.IdOlustur((Stok)oldEntity);
                    Text = "Stok Kartı";
                    txtKod.Text = ((StokBll)bll).YeniKodVer();
                    tglDurum.IsOn = true;
                    txtStokAdi.Text = string.Empty;
                    txtBarkod.Text = string.Empty;
                    cmbUrunTuru.EditValue = UrunTuru.Tayt.ToName();
                    cmbPaketlemeTuru.EditValue = PaketlemeTuru.TekBedenPaket.ToName();
                    cmbKdvSekli.EditValue = KdvSekli.Dahil.ToName();
                    txtPaketAdedi.Value = 1;   // entity default'u
                    txtCuvaldakiPaketAdedi.Value = 0;
                    txtAlisFiyati.Value = 0;
                    txtSatisFiyati.Value = 0;
                    txtKdvOrani.Value = 10;  // tekstil KDV varsayılanı
                    txtKritikStokMiktari.Value = 0;   // 0 = kritik takip yok
                    // Stok girişinde toplam miktar burada elle girilir — sonrasında
                    // satış/sevkiyat/stok hareketi ile Birim.Carpan'a göre otomatik düşer.
                    txtStokMiktari.Value = 0;
                    txtAciklama.Text = string.Empty;
                    txtUrunGrubu.Id = null; txtUrunGrubu.EditValue = null;
                    txtUrunKategorisi.Id = null; txtUrunKategorisi.EditValue = null;
                    txtMarka.Id = null; txtMarka.EditValue = null;
                    txtBirim.Id = null; txtBirim.EditValue = null;
                    txtIkincilBirim.Id = null; txtIkincilBirim.EditValue = null;
                    txtOzelKod1.Id = null; txtOzelKod1.EditValue = null;
                    txtOzelKod2.Id = null; txtOzelKod2.EditValue = null;
                }
                else
                {
                    oldEntity = ((StokBll)bll).Single(FilterFunctions.Filter<Stok>(id));
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    NesneyiKontrollereBagla();
                }
                break;
            }
        }

        /// <summary>
        /// Update modunda kayıt verilerini kontrollere bağlar.
        /// ÖNEMLI: oldEntity → (StokS) cast — JOIN adları (UrunGrubuAdi,
        /// KategoriAdi, MarkaAdi, BirimAdi, OzelKod adları) StokS'te gelir.
        /// (Stok) cast yapılırsa buton adları boş kalır.
        /// </summary>
        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;

            var e = oldEntity as StokS;
            if (e == null) return;

            txtKod.Text = e.Kod;
            txtStokAdi.Text = e.StokAdi;
            txtBarkod.Text = e.Barkod;
            cmbUrunTuru.EditValue = e.UrunTuru.ToName();
            cmbPaketlemeTuru.EditValue = e.PaketlemeTuru.ToName();
            cmbKdvSekli.EditValue = e.KdvSekli.ToName();
            txtPaketAdedi.Value = e.PaketAdedi;          // int → decimal (sorunsuz)
            txtCuvaldakiPaketAdedi.Value = e.CuvaldakiPaketAdedi;
            txtAlisFiyati.Value = e.AlisFiyati;
            txtSatisFiyati.Value = e.SatisFiyati;
            txtKdvOrani.Value = e.KdvOrani;            // byte → decimal (sorunsuz)
            txtKritikStokMiktari.Value = e.KritikStokMiktari;
            txtStokMiktari.Value = e.StokMiktari;
            txtAciklama.Text = e.Aciklama;
            tglDurum.IsOn = e.Durum;

            // JOIN adları — StokS'ten
            txtUrunGrubu.Id = e.UrunGrubuId;
            txtUrunGrubu.EditValue = e.UrunGrubuAdi;
            txtUrunKategorisi.Id = e.UrunKategorisiId;
            txtUrunKategorisi.EditValue = e.UrunKategorisiAdi;
            txtMarka.Id = e.MarkaId;
            txtMarka.EditValue = e.MarkaAdi;
            txtBirim.Id = e.BirimId;
            txtBirim.EditValue = e.BirimAdi;
            txtIkincilBirim.Id = e.IkincilBirimId;
            txtIkincilBirim.EditValue = e.IkincilBirimAdi;
            txtOzelKod1.Id = e.OzelKod1Id;
            txtOzelKod1.EditValue = e.OzelKod1Adi;
            txtOzelKod2.Id = e.OzelKod2Id;
            txtOzelKod2.EditValue = e.OzelKod2Adi;

            // Mevcut stok miktarı — StokBll.Single() içinde StokHareketleriBll
            // ile ayrıca hesaplanıp StokS.MevcutMiktar'a doldurulmuş olarak
            // gelir. Designer.cs'e yeni alan eklemeden başlıkta gösterilir.
            Text = string.Format("Stok Kartı  —  Mevcut Miktar: {0:n2} {1}", e.MevcutMiktar, e.BirimAdi);
        }

        /// <summary>
        /// Kontrol değerlerinden yeni Stok entity'si oluşturur.
        /// SpinEdit.Value (decimal) → Convert.ToInt32 / Convert.ToByte
        /// ile çevrilir; (int)/(byte) direkt cast InvalidCastException fırlatır.
        /// </summary>
        protected override void GuncelNesneOlustur()
        {
            currentEntity = new Stok
            {
                Id = id,
                Kod = txtKod.Text,
                StokAdi = txtStokAdi.Text,
                Barkod = txtBarkod.Text,
                UrunGrubuId = txtUrunGrubu.Id ?? 0,       // ZorunluAlan yakalar
                UrunKategorisiId = txtUrunKategorisi.Id,       // nullable
                MarkaId = txtMarka.Id,                // nullable
                BirimId = txtBirim.Id ?? 0,           // ZorunluAlan yakalar
                IkincilBirimId = txtIkincilBirim.Id,         // nullable
                UrunTuru = (cmbUrunTuru.EditValue?.ToString() ?? "")
                                        .GetEnum<UrunTuru>(),
                PaketlemeTuru = (cmbPaketlemeTuru.EditValue?.ToString() ?? "")
                                        .GetEnum<PaketlemeTuru>(),
                // decimal → int/byte: Convert kullanılır (direkt cast YASAK)
                PaketAdedi = Convert.ToInt32(txtPaketAdedi.Value),
                CuvaldakiPaketAdedi = Convert.ToInt32(txtCuvaldakiPaketAdedi.Value),
                AlisFiyati = txtAlisFiyati.Value,
                SatisFiyati = txtSatisFiyati.Value,
                KdvSekli = (cmbKdvSekli.EditValue?.ToString() ?? "")
                                        .GetEnum<KdvSekli>(),
                KdvOrani = Convert.ToByte(txtKdvOrani.Value),
                KritikStokMiktari = txtKritikStokMiktari.Value, // decimal — direkt
                // Insert modunda kullanıcının elle girdiği açılış miktarı; Update
                // modunda formda gösterilen (satış/sevkiyat ile otomatik güncellenen)
                // değer olduğu gibi geri yazılır — BaseUpdate sadece DEĞİŞEN alanları
                // gönderdiği için StokMiktari kullanıcı tarafından değiştirilmediyse
                // zaten fark oluşmaz.
                StokMiktari = txtStokMiktari.Value,
                OzelKod1Id = txtOzelKod1.Id,
                OzelKod2Id = txtOzelKod2.Id,
                Aciklama = txtAciklama.Text,
                Durum = tglDurum.IsOn
            };
            ButonEnabledDurumu();
        }

        /// <summary>
        /// MyButtonEdit seçim popup'ları:
        /// txtUrunGrubu → UrunGrubuListForm (seçilince kategori sıfırlanır),
        /// txtUrunKategorisi → grup seçili değilse uyarı; UrunKategorisiListForm,
        /// txtMarka → MarkaListForm, txtBirim/txtIkincilBirim → BirimListForm,
        /// txtOzelKod1/2 → OzelKodListForm.
        /// </summary>
        protected override void SecimYap(object sender)
        {
            if (!(sender is MyButtonEdit btn)) return;

            if (btn == txtUrunGrubu)
            {
                var entity = ShowListForms<UrunGrubuListForm>
                    .ShowDialogListForm(KartTuru.UrunGrubu, txtUrunGrubu.Id);
                if (entity == null) return;
                var ug = entity as UrunGrubuL;
                if (ug == null) return;
                txtUrunGrubu.Id = ug.Id;
                txtUrunGrubu.EditValue = ug.UrunGrubuAdi;
                // Grup değişince kategori sıfırlanır — kategori gruba bağlıdır
                txtUrunKategorisi.Id = null;
                txtUrunKategorisi.EditValue = null;
            }
            else if (btn == txtUrunKategorisi)
            {
                if (txtUrunGrubu.Id == null)
                {
                    System.Windows.Forms.MessageBox.Show(
                        "Kategori seçimi için önce Ürün Grubu seçiniz.", "Uyarı",
                        System.Windows.Forms.MessageBoxButtons.OK,
                        System.Windows.Forms.MessageBoxIcon.Warning);
                    return;
                }
                var entity = ShowListForms<UrunKategorisiListForm>
                    .ShowDialogListForm(KartTuru.UrunKategorisi, txtUrunKategorisi.Id);
                if (entity == null) return;
                var uk = entity as UrunKategorisiL;
                if (uk == null) return;
                txtUrunKategorisi.Id = uk.Id;
                txtUrunKategorisi.EditValue = uk.KategoriAdi;
            }
            else if (btn == txtMarka)
            {
                var entity = ShowListForms<MarkaListForm>
                    .ShowDialogListForm(KartTuru.Marka, txtMarka.Id);
                if (entity == null) return;
                // MarkaBll varsayılan List kullanır — Marka ENTITY döner (MarkaL DTO yok)
                var m = entity as Marka;
                if (m == null) return;
                txtMarka.Id = m.Id;
                txtMarka.EditValue = m.MarkaAdi;
            }
            else if (btn == txtBirim || btn == txtIkincilBirim)
            {
                // Birim ve İkincil Birim aynı listeden seçilir
                var entity = ShowListForms<BirimListForm>
                    .ShowDialogListForm(KartTuru.Birim, btn.Id);
                if (entity == null) return;
                var b = entity as BirimL;
                if (b == null) return;
                btn.Id = b.Id;
                btn.EditValue = b.BirimAdi;
            }
            else if (btn == txtOzelKod1 || btn == txtOzelKod2)
            {
                var entity = ShowListForms<OzelKodListForm>
                    .ShowDialogListForm(KartTuru.OzelKod, btn.Id, KartTuru.Stok);
                if (entity == null) return;
                var ok = entity as OzelKodL;
                if (ok == null) return;
                btn.Id = ok.Id;
                btn.EditValue = ok.OzelKodAdi;
            }
        }

        /// <summary>Yeni stok ekler. Aynı Kod ile başka kayıt olamaz.</summary>
        protected override bool EntityInsert()
            => ((StokBll)bll).Insert(currentEntity, x => x.Kod == currentEntity.Kod);

        /// <summary>Stoku günceller. Aynı Kod, farklı Id'li başka kayıt olamaz.</summary>
        protected override bool EntityUpdate()
            => ((StokBll)bll).Update(oldEntity, currentEntity,
                x => x.Kod == currentEntity.Kod && x.Id != currentEntity.Id);
    }
}
