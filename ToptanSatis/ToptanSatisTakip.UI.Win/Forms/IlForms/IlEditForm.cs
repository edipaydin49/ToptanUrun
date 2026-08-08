// =============================================================================
// DOSYA   : IlEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / IlForms
// AMAÇ    : İl kartı ekleme ve düzenleme formu.
//           Yeni il eklenebilir, mevcut il güncellenebilir.
// KONTROLLER (Designer.cs'de tanımlı):
//   myDataLayoutControl1 — DataLayoutControl
//   txtKod               — MyKodTextEdit   (otomatik üretilir)
//   txtIlAdi             — MyTextEdit      (ZorunluAlan: "İl Adı")
//   txtPlakKodu          — MyTextEdit      (isteğe bağlı)
// NOT     : Il : BaseEntity → Durum alanı YOKTUR, tglDurum ekleme.
//           FilterFunctions.Filter kullanılmaz — x => x.Id == id şeklinde filtre.
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;

namespace ToptanSatisTakip.UI.Win.Forms.IlForms
{
    /// <summary>
    /// İl kartı düzenleme formu.
    /// BaseEditForm'dan türer; CRUD işlemleri IlBll üzerinden yapılır.
    /// </summary>
    public partial class IlEditForm : BaseEditForm
    {
        /// <summary>
        /// Constructor — BLL, KartTuru ve DataLayoutControl atanır.
        /// EventsLoad() tüm ribbon butonlarına event bağlar.
        /// </summary>
        public IlEditForm()
        {
            InitializeComponent();
            bll = new IlBll(this); // her zaman "this" — form referansı
            kartTuru = KartTuru.Il;
            dataLayoutControl = myDataLayoutControl1;
            Text = "İl Kartı";
            EventsLoad();
        }

        /// <summary>
        /// Formu Insert veya Update moduna göre doldurur.
        /// Insert: yeni Il nesnesi oluşturulur, kod otomatik verilir.
        /// Update: IlBll.Single() ile kayıt getirilir; bulunamazsa Insert'e düşer.
        /// </summary>
        protected internal override void Yukle()
        {
            while (true)
            {
                if (BaseIslemTuru == IslemTuru.EntityInsert)
                {
                    oldEntity = new Il();
                    id = BaseIslemTuru.IdOlustur((Il)oldEntity);
                    txtKod.Text = ((IlBll)bll).YeniKodVer();
                    txtIlAdi.Text = string.Empty;
                    txtPlakKodu.Text = string.Empty;
                }
                else
                {
                    // Id bazlı filtre — BaseEntity'de Durum yok, FilterFunctions kullanılmaz
                    oldEntity = ((IlBll)bll).Single(x => x.Id == id);
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    NesneyiKontrollereBagla();
                }
                break;
            }
        }

        /// <summary>
        /// Update modunda: kayıt verilerini form kontrollerine bağlar.
        /// Il entity'si doğrudan cast edilir (IlS DTO miras aldığından güvenli).
        /// </summary>
        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;
            var e = (Il)oldEntity;
            txtKod.Text = e.Kod;
            txtIlAdi.Text = e.IlAdi;
            txtPlakKodu.Text = e.PlakKodu;
        }

        /// <summary>
        /// Kontrol değerlerinden yeni Il entity'si oluşturur.
        /// ButonEnabledDurumu() ile kaydet butonu aktif/pasif güncellenir.
        /// </summary>
        protected override void GuncelNesneOlustur()
        {
            currentEntity = new Il
            {
                Id = id,
                Kod = txtKod.Text,
                IlAdi = txtIlAdi.Text,
                PlakKodu = txtPlakKodu.Text
            };
            ButonEnabledDurumu();
        }

        /// <summary>
        /// Yeni il kaydı ekler.
        /// Duplicate kontrolü: aynı Kod ile başka kayıt olmamalı.
        /// </summary>
        protected override bool EntityInsert()
            => ((IlBll)bll).Insert(currentEntity, x => x.Kod == currentEntity.Kod);

        /// <summary>
        /// Mevcut il kaydını günceller.
        /// Duplicate kontrolü: aynı Kod, farklı Id'li başka kayıt olmamalı.
        /// </summary>
        protected override bool EntityUpdate()
            => ((IlBll)bll).Update(oldEntity, currentEntity,
                x => x.Kod == currentEntity.Kod && x.Id != currentEntity.Id);
    }
}