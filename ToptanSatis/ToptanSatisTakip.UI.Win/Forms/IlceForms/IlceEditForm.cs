// =============================================================================
// DOSYA   : IlceEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / IlceForms
// AMAÇ    : İlçe kartı ekleme ve düzenleme formu.
//           txtIl (MyButtonEdit) ile bağlı il seçilir → IlListForm açılır.
// KONTROLLER (Designer.cs'de tanımlı):
//   myDataLayoutControl1 — DataLayoutControl
//   txtKod               — MyKodTextEdit
//   txtIlceAdi           — MyTextEdit   (ZorunluAlan: "İlçe Adı")
//   txtIl                — MyButtonEdit (ZorunluAlan: "İl")
//                          F4 / çift tık / buton → IlListForm açılır
// NOT     : Ilce : BaseEntity → Durum alanı YOKTUR, tglDurum ekleme.
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Forms.IlForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;
using ToptanSatisTakip.UI.Win.UserControls.Controls;

namespace ToptanSatisTakip.UI.Win.Forms.IlceForms
{
    /// <summary>
    /// İlçe kartı düzenleme formu.
    /// txtIl butonu ile il seçilir; seçilen ile ait ilçe adı girilir.
    /// CRUD işlemleri IlceBll üzerinden yapılır.
    /// </summary>
    public partial class IlceEditForm : BaseEditForm
    {
        /// <summary>
        /// Constructor — BLL, KartTuru ve DataLayoutControl atanır.
        /// EventsLoad() → BindButtonEditEvents() txtIl butonunu otomatik bağlar.
        /// </summary>
        public IlceEditForm()
        {
            InitializeComponent();
            bll = new IlceBll(this);
            kartTuru = KartTuru.Ilce;
            dataLayoutControl = myDataLayoutControl1;
            Text = "İlçe Kartı";
            EventsLoad();
        }

        /// <summary>
        /// Formu Insert veya Update moduna göre doldurur.
        /// Insert: yeni Ilce nesnesi, otomatik kod, boş alanlar.
        /// Update: IlceBll.Single() ile kayıt getirilir.
        /// </summary>
        protected internal override void Yukle()
        {
            while (true)
            {
                if (BaseIslemTuru == IslemTuru.EntityInsert)
                {
                    oldEntity = new Ilce();
                    id = BaseIslemTuru.IdOlustur((Ilce)oldEntity);
                    txtKod.Text = ((IlceBll)bll).YeniKodVer();
                    txtIlceAdi.Text = string.Empty;
                    txtIl.Id = null;
                    txtIl.EditValue = null;
                }
                else
                {
                    oldEntity = ((IlceBll)bll).Single(x => x.Id == id);
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    NesneyiKontrollereBagla();
                }
                break;
            }
        }

        /// <summary>
        /// Update modunda kayıt verilerini kontrollere bağlar.
        /// IlceS.IlAdi (JOIN ile doldurulan DTO alanı) ile il adı gösterilir.
        /// </summary>

        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;
            // IlceBll.Single() IlceS döndürür — Il navigation property EF
            // projeksiyonunda hiç doldurulmaz (her zaman null), join edilen
            // isim IlAdi alanındadır.
            var e = (IlceS)oldEntity;
            txtKod.Text = e.Kod;
            txtIlceAdi.Text = e.IlceAdi;
            txtIl.Id = e.IlId;
            txtIl.EditValue = e.IlAdi;
        }

        /// <summary>
        /// Kontrol değerlerinden yeni Ilce entity'si oluşturur.
        /// txtIl.Id null ise 0 atanır — ZorunluAlan validasyonu yakalar.
        /// </summary>
        protected override void GuncelNesneOlustur()
        {
            currentEntity = new Ilce
            {
                Id = id,
                Kod = txtKod.Text,
                IlceAdi = txtIlceAdi.Text,
                IlId = txtIl.Id ?? 0 // ZorunluAlan validation ile kontrol edilir
            };
            ButonEnabledDurumu();
        }

        /// <summary>
        /// txtIl (MyButtonEdit) tıklandığında IlListForm dialog olarak açılır.
        /// Seçilen IlL DTO'dan Id ve IlAdi alınır.
        /// BaseEditForm.BindButtonEditEvents() bu metodu otomatik çağırır.
        /// </summary>
        protected override void SecimYap(object sender)
        {
            if (!(sender is MyButtonEdit btn)) return;

            if (btn == txtIl)
            {
                // ShowDialogListForm → IlL DTO döndürür, Il entity'si değil
                var entity = ShowListForms<IlListForm>
                    .ShowDialogListForm(KartTuru.Il, txtIl.Id);
                if (entity == null) return;

                var il = entity as IlL;
                if (il == null) return;

                txtIl.Id = il.Id;
                txtIl.EditValue = il.IlAdi;
            }
        }

        /// <summary>Yeni ilçe ekler. Aynı Kod ile başka kayıt olamaz.</summary>
        protected override bool EntityInsert()
            => ((IlceBll)bll).Insert(currentEntity, x => x.Kod == currentEntity.Kod);

        /// <summary>İlçeyi günceller. Aynı Kod, farklı Id'li başka kayıt olamaz.</summary>
        protected override bool EntityUpdate()
            => ((IlceBll)bll).Update(oldEntity, currentEntity,
                x => x.Kod == currentEntity.Kod && x.Id != currentEntity.Id);
    }
}