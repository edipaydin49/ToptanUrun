// =============================================================================
// DOSYA   : GecikmeAciklamalariEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / GecikmeAciklamalariForms
// AMAÇ    : Vadesi geçen bir ödeme belgesine (OdemeBilgileri) eklenen
//           gecikme açıklaması (görüşme notu) ekleme/düzenleme formu.
// KONTROLLER (Designer.cs'de tanımlı):
//   myDataLayoutControl1 — DataLayoutControl
//   txtKod                — MyKodTextEdit
//   txtCariAdi            — MyButtonEdit  → OdemeBilgileriId'nin bağlı olduğu
//                            fatura/cari bilgisini salt okunur gösterir
//                            (seçim popup'ı yok; belge üst ekrandan sabitlenir)
//   txtTarih              — MyDateEdit    (TarihSaat)
//   txtAciklama           — MyMemoEdit    (Aciklama, ZorunluAlan)
// NOT     : OdemeBilgileriId, formu açan üst ekrandan (vadesi geçen ödemeler
//           listesi) constructor parametresi olarak gelir. OdemeBilgileri bir
//           "hareket" (BaseHareketEntity) tablosu olduğundan Id'si int'tir —
//           long değil.
// =============================================================================

using System;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.GeneralForms;

namespace ToptanSatisTakip.UI.Win.Forms.GecikmeAciklamalariForms
{
    /// <summary>
    /// Gecikme açıklaması düzenleme formu.
    /// OdemeBilgileriId sabittir; txtCariAdi sadece ilgili fatura/cari
    /// bilgisini salt okunur gösterir, seçim yapılamaz (bkz. Designer:
    /// txtCariAdi.Properties.ReadOnly = true, buton yok).
    /// </summary>
    public partial class GecikmeAciklamalariEditForm : BaseEditForm
    {
        // Insert modunda üst ekrandan gelir; Update modunda oldEntity'den
        // (veritabanından) çözülür — bkz. Yukle(). Parametresiz constructor
        // GecikmeAciklamalariListForm'un standart formShow mekanizmasının
        // (Activator.CreateInstance(typeof(T))) çalışabilmesi içindir.
        private int _odemeBilgileriId;

        public GecikmeAciklamalariEditForm() : this(0) { }

        public GecikmeAciklamalariEditForm(int odemeBilgileriId)
        {
            InitializeComponent();
            bll = new GecikmeAciklamalariBll(this);
            kartTuru = KartTuru.Aciklama;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Gecikme Açıklaması";
            _odemeBilgileriId = odemeBilgileriId;
            EventsLoad();
        }

        /// <summary>
        /// Formu Insert veya Update moduna göre doldurur.
        /// Update modunda _odemeBilgileriId, veritabanından okunan oldEntity
        /// üzerinden çözülür (parametresiz constructor ile açılmış olsa bile
        /// doğru cari/fatura bilgisi gösterilir).
        /// </summary>
        protected internal override void Yukle()
        {
            while (true)
            {
                if (BaseIslemTuru == IslemTuru.EntityInsert)
                {
                    oldEntity = new GecikmeAciklamalari { OdemeBilgileriId = _odemeBilgileriId };
                    id = BaseIslemTuru.IdOlustur((GecikmeAciklamalari)oldEntity);
                    txtKod.Text = ((GecikmeAciklamalariBll)bll).YeniKodVer();
                    txtTarih.DateTime = DateTime.Now;
                    txtAciklama.Text = string.Empty;
                }
                else
                {
                    oldEntity = ((GecikmeAciklamalariBll)bll)
                        .Single(FilterFunctions.Filter<GecikmeAciklamalari>(id));
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    _odemeBilgileriId = ((GecikmeAciklamalariS)oldEntity).OdemeBilgileriId;
                    NesneyiKontrollereBagla();
                }
                break;
            }

            txtCariAdi.Id = _odemeBilgileriId;
            txtCariAdi.EditValue = new OdemeBilgileriBll().CariFaturaBilgisiGetir(_odemeBilgileriId);
        }

        /// <summary>
        /// Update modunda kayıt verilerini kontrollere bağlar.
        /// (GecikmeAciklamalariS) cast — KullaniciAdi JOIN ile gelir, formda gösterilmez.
        /// </summary>
        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;

            var e = oldEntity as GecikmeAciklamalariS;
            if (e == null) return;

            txtKod.Text = e.Kod;
            txtTarih.DateTime = e.TarihSaat;
            txtAciklama.Text = e.Aciklama;
        }

        /// <summary>
        /// Kontrol değerlerinden yeni GecikmeAciklamalari entity'si oluşturur.
        /// KullaniciId, oturum açan kullanıcıdan (AnaForm.KullaniciId) alınır.
        /// </summary>
        protected override void GuncelNesneOlustur()
        {
            currentEntity = new GecikmeAciklamalari
            {
                Id = id,
                Kod = txtKod.Text,
                OdemeBilgileriId = _odemeBilgileriId,
                KullaniciId = AnaForm.KullaniciId,
                TarihSaat = txtTarih.DateTime,
                Aciklama = txtAciklama.Text
            };
            ButonEnabledDurumu();
        }

        protected override bool EntityInsert()
            => ((GecikmeAciklamalariBll)bll).Insert(currentEntity, x => x.Kod == currentEntity.Kod);

        protected override bool EntityUpdate()
            => ((GecikmeAciklamalariBll)bll).Update(oldEntity, currentEntity,
                x => x.Kod == currentEntity.Kod && x.Id != currentEntity.Id);
    }
}
