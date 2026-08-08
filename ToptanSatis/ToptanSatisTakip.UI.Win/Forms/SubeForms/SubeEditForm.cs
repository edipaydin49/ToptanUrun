// =============================================================================
// DOSYA   : SubeEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / SubeForms
// AMAÇ    : Şube kartı ekleme ve düzenleme formu.
//           İl/İlçe seçimi, logo (byte[]) ve tüm iletişim bilgileri yönetilir.
// KONTROLLER (Designer.cs'de tanımlı):
//   myDataLayoutControl1 — DataLayoutControl
//   txtKod               — MyKodTextEdit
//   txtSubeAdi           — MyTextEdit         (ZorunluAlan: "Şube Adı")
//   txtIl                — MyButtonEdit        → IlListForm açılır
//   txtIlce              — MyButtonEdit        → IlceListForm açılır (il seçili olmalı)
//   txtAdres             — MyMemoEdit
//   txtTelefon           — MyTelefonNoTextEdit
//   txtFax               — MyTelefonNoTextEdit
//   txtIbanNo            — MyIbanTextEdit
//   imgLogo              — MyPictureEdit       (EditValue → byte[] olarak kaydedilir)
//   txtGrupAdi           — MyTextEdit
//   txtSiraNo            — MySpinEdit
//   tglDurum             — MyToggleSwitch
// ÖNEMLİ: txtSehir YOKTUR — İl/İlçe seçimi yapılır (txtIl + txtIlce butonları).
//          Sehir alanı DB'de vardır ama formda gösterilmez.
// KURAL   : txtIl seçilmeden txtIlce açılamaz (uyarı mesajı verilir).
//           txtIl değiştiğinde txtIlce otomatik sıfırlanır.
//           imgLogo.EditValue → (byte[]) cast ile Logo entity alanına atanır.
// NESNE   : NesneyiKontrollereBagla'da oldEntity → (SubeS) cast yapılır.
//           SubeS: IlAdi + IlceAdi JOIN ile SubeBll.Single() tarafından doldurulur.
//           (Sube) cast yapılırsa İl/İlçe adları null gelir!
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Forms.IlForms;
using ToptanSatisTakip.UI.Win.Forms.IlceForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;
using ToptanSatisTakip.UI.Win.UserControls.Controls;

namespace ToptanSatisTakip.UI.Win.Forms.SubeForms
{
    /// <summary>
    /// Şube kartı düzenleme formu.
    /// Şehir alanı kaldırılmış, İl ve İlçe MyButtonEdit ile seçilir.
    /// txtIl  → IlListForm dialog; seçilince txtIlce sıfırlanır.
    /// txtIlce → İl seçili değilse uyarı; seçiliyse IlceListForm dialog.
    /// Logo MyPictureEdit.EditValue üzerinden byte[] olarak bağlanır.
    /// NesneyiKontrollereBagla'da SubeS cast edilir (IlAdi/IlceAdi JOIN ile gelir).
    /// </summary>
    public partial class SubeEditForm : BaseEditForm
    {
        /// <summary>
        /// Constructor — BLL, KartTuru ve DataLayoutControl atanır.
        /// EventsLoad() → BindButtonEditEvents() txtIl ve txtIlce butonlarını otomatik bağlar.
        /// </summary>
        public SubeEditForm()
        {
            InitializeComponent();
            bll = new SubeBll(this);
            kartTuru = KartTuru.Sube;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Şube Kartı";
            EventsLoad();
        }

        /// <summary>
        /// Formu Insert veya Update moduna göre doldurur.
        /// Insert: tüm kontroller sıfırlanır, logo null, durum true.
        /// Update: SubeBll.Single() → SubeS DTO gelir, NesneyiKontrollereBagla çağrılır.
        /// txtSehir YOK — İl ve İlçe txtIl + txtIlce butonları ile seçilir.
        /// </summary>
        protected internal override void Yukle()
        {
            while (true)
            {
                if (BaseIslemTuru == IslemTuru.EntityInsert)
                {
                    oldEntity = new Sube();
                    id = BaseIslemTuru.IdOlustur((Sube)oldEntity);
                    txtKod.Text = ((SubeBll)bll).YeniKodVer();
                    tglDurum.IsOn = true;
                    txtSubeAdi.Text = string.Empty;
                    txtAdres.Text = string.Empty;
                    txtTelefon.Text = string.Empty;
                    txtFax.Text = string.Empty;
                    txtIbanNo.Text = string.Empty;
                    txtGrupAdi.Text = string.Empty;
                    txtSiraNo.Value = 0;
                    // İl ve İlçe sıfırla
                    txtIl.Id = null;
                    txtIl.EditValue = null;
                    txtIlce.Id = null;
                    txtIlce.EditValue = null;
                    imgLogo.EditValue = null; // MyPictureEdit.EditValue (Value değil)
                }
                else
                {
                    oldEntity = ((SubeBll)bll).Single(FilterFunctions.Filter<Sube>(id));
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    NesneyiKontrollereBagla();
                }
                break;
            }
        }

        /// <summary>
        /// Update modunda kayıt verilerini form kontrollerine bağlar.
        /// ÖNEMLI: oldEntity → (SubeS) cast yapılır — (Sube) değil!
        /// SubeS içinde IlAdi ve IlceAdi JOIN ile SubeBll.Single()'dan gelir.
        /// (Sube) cast yapılırsa İl/İlçe adları null kalır, butonlar boş görünür.
        /// </summary>
        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;

            // DOĞRU: SubeS cast — IlAdi ve IlceAdi JOIN ile doldurulmuş
            // YANLIŞ: (Sube) cast — navigation property yüklenmez, IlAdi null olur
            var e = oldEntity as SubeS;
            if (e == null) return;

            txtKod.Text = e.Kod;
            txtSubeAdi.Text = e.SubeAdi;
            txtAdres.Text = e.Adres;
            // txtSehir YOK — İl ve İlçe aşağıda atanıyor
            txtTelefon.Text = e.Telefon;
            txtFax.Text = e.Fax;
            txtIbanNo.Text = e.IbanNo;
            txtGrupAdi.Text = e.GrupAdi;
            txtSiraNo.Value = e.SiraNo ?? 0;
            imgLogo.EditValue = e.Logo;      // byte[] → MyPictureEdit.EditValue
            tglDurum.IsOn = e.Durum;

            // İl — SubeS.IlId + SubeS.IlAdi (JOIN ile gelir)
            txtIl.Id = e.IlId;
            txtIl.EditValue = e.IlAdi;    // "İstanbul" gibi il adı

            // İlçe — SubeS.IlceId + SubeS.IlceAdi (JOIN ile gelir)
            txtIlce.Id = e.IlceId;
            txtIlce.EditValue = e.IlceAdi;  // "Kadıköy" gibi ilçe adı
        }

        /// <summary>
        /// Kontrol değerlerinden yeni Sube entity'si oluşturur.
        /// IlId  ve IlceId → nullable long, seçilmemişse null olarak kaydedilir.
        /// Logo → imgLogo.EditValue as byte[] cast ile atanır.
        /// Sehir alanı formda olmadığından entity'ye atanmaz (DB'de null kalır).
        /// </summary>
        protected override void GuncelNesneOlustur()
        {
            currentEntity = new Sube
            {
                Id = id,
                Kod = txtKod.Text,
                SubeAdi = txtSubeAdi.Text,
                Adres = txtAdres.Text,
                // Sehir atanmıyor — formda txtSehir kontrolü yok
                Telefon = txtTelefon.Text,
                Fax = txtFax.Text,
                IbanNo = txtIbanNo.Text,
                GrupAdi = txtGrupAdi.Text,
                SiraNo = (int?)txtSiraNo.Value,
                Logo = imgLogo.EditValue as byte[], // MyPictureEdit → byte[]
                IlId = txtIl.Id,                   // nullable — seçilmezse null
                IlceId = txtIlce.Id,                 // nullable — seçilmezse null
                Durum = tglDurum.IsOn
            };
            ButonEnabledDurumu();
        }

        /// <summary>
        /// MyButtonEdit tıklaması ile İl ve İlçe seçim popup'larını yönetir.
        /// txtIl   → IlListForm dialog açılır; seçim sonrası txtIlce sıfırlanır.
        /// txtIlce → txtIl.Id null ise uyarı verilir; değilse IlceListForm açılır.
        /// BaseEditForm.BindButtonEditEvents() bu metodu F4/çift tık/buton için bağlar.
        /// </summary>
        protected override void SecimYap(object sender)
        {
            if (!(sender is MyButtonEdit btn)) return;

            if (btn == txtIl)
            {
                // İl seçim listesi — IlBll.List() → IlL DTO döner
                var entity = ShowListForms<IlListForm>
                    .ShowDialogListForm(KartTuru.Il, txtIl.Id);
                if (entity == null) return;

                var il = entity as IlL;
                if (il == null) return;

                txtIl.Id = il.Id;
                txtIl.EditValue = il.IlAdi; // "İstanbul"

                // İl değişince ilçe sıfırlanır — eski ilçe yeni ile ait olmayabilir
                txtIlce.Id = null;
                txtIlce.EditValue = null;
            }
            else if (btn == txtIlce)
            {
                // İlçe seçimi için önce il seçili olmalı
                if (txtIl.Id == null)
                {
                    System.Windows.Forms.MessageBox.Show(
                        "İlçe seçimi yapabilmek için önce İl seçiniz.",
                        "Uyarı",
                        System.Windows.Forms.MessageBoxButtons.OK,
                        System.Windows.Forms.MessageBoxIcon.Warning);
                    return;
                }

                // İlçe seçim listesi — seçili ile ait ilçeler filtrelenir
                // ShowDialogListForm(kartTuru, seciliId, prm[]) ile IlId geçilir
                // IlceListForm(long ilId) constructor'ı bu parametreyi alır
                var entity = ShowListForms<IlceListForm>
                    .ShowDialogListForm(KartTuru.Ilce, txtIlce.Id, txtIl.Id.Value);
                if (entity == null) return;

                var ilce = entity as IlceL;
                if (ilce == null) return;

                txtIlce.Id = ilce.Id;
                txtIlce.EditValue = ilce.IlceAdi; // "Kadıköy"
            }
        }

        /// <summary>Yeni şube kaydı ekler. Aynı Kod ile başka kayıt olamaz.</summary>
        protected override bool EntityInsert()
            => ((SubeBll)bll).Insert(currentEntity, x => x.Kod == currentEntity.Kod);

        /// <summary>Şube kaydını günceller. Aynı Kod, farklı Id'li başka kayıt olamaz.</summary>
        protected override bool EntityUpdate()
            => ((SubeBll)bll).Update(oldEntity, currentEntity,
                x => x.Kod == currentEntity.Kod && x.Id != currentEntity.Id);
    }
}