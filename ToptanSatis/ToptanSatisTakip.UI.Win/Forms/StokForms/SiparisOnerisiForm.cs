// =============================================================================
// DOSYA   : SiparisOnerisiForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / StokForms
// AMAÇ    : Otomatik sipariş önerisi (reorder point) ekranı. Kritik stok
//           seviyesinin (Stok.KritikStokMiktari) altına düşen kartları, son
//           30 gün tüketim hızı ve önerilen sipariş miktarıyla listeler.
//           Grid'de SelectRowFunctions ile çoklu satır seçimi yapılabilir;
//           "Seçilenlerden Sipariş Oluştur" ile Tedarikçi/Şube seçtirilip
//           TEK bir "Beklemede" durumunda Satın Alma Siparişi (başlık +
//           kalemler) doğrudan bu ekrandan oluşturulur. Oluşan sipariş
//           normal SatinAlmaSiparisListForm üzerinden incelenip onaylanabilir.
// =============================================================================

using System;
using System.Linq;
using DevExpress.XtraBars;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Forms.CariForms;
using ToptanSatisTakip.UI.Win.Forms.SubeForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.GeneralForms;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.StokForms
{
    public partial class SiparisOnerisiForm : BaseListForm
    {
        public SiparisOnerisiForm()
        {
            InitializeComponent();
            bll = new StokBll();
            Text = "Sipariş Önerisi";

            HideItems = new BarItem[] { btnYeni, btnDuzelt, btnSil };
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.SiparisOnerisi;
            navigator = longNavigator.Navigator;

            // Çoklu satır seçimi (onay kutusu kolonu) — ShowListForms'un
            // dialog-multiSelect akışıyla AYNI kurulum, sadece burada dialog
            // olarak değil normal MDI liste formu olarak kullanılıyor.
            RowSelect = new SelectRowFunctions(Tablo);
        }

        protected override void Listele()
        {
            var liste = new StokBll().SiparisOnerileri().ToList();
            grid.DataSource = liste;
            Tablo.ViewCaption = $"Sipariş Önerisi (Kritik Stok Seviyesi) — {liste.Count} kalem";
        }

        protected override void ShowEditForm(long id) { }
        protected override void EntityDelete() { }

        protected override void Button_ItemClick(object sender, ItemClickEventArgs e)
        {
            base.Button_ItemClick(sender, e);
            if (e.Item == btnSiparisOlustur) SiparisOlustur();
        }

        /// <summary>
        /// Seçili kalemlerden Tedarikçi + Şube seçtirip TEK bir "Beklemede"
        /// durumunda Satın Alma Siparişi (başlık + kalemler) oluşturur.
        /// SatinAlmaSiparisEditForm.Yukle()/GuncelNesneOlustur() ile AYNI
        /// desende: Id, IslemTuru.IdOlustur() ile üretilir (BaseEntity manuel
        /// atanan long Id kullanır), Kod SatinAlmaSiparisBll.YeniKodVer() ile.
        /// </summary>
        private void SiparisOlustur()
        {
            if (RowSelect.SelectedRowCount() == 0)
            {
                Messages.KartSecmemeUyariMesaji();
                return;
            }

            var secili = RowSelect.GetSelectedRows().Cast<StokSiparisOnerisiL>().ToList();

            var tedarikci = ShowListForms<CariListForm>.ShowDialogListForm(KartTuru.Cari, null);
            if (tedarikci == null) return;

            var sube = ShowListForms<SubeListForm>.ShowDialogListForm(KartTuru.Sube, null);
            if (sube == null) return;

            var siparisBll = new SatinAlmaSiparisBll();
            var header = new SatinAlmaSiparis
            {
                Id = IslemTuru.EntityInsert.IdOlustur(new SatinAlmaSiparis()),
                Kod = siparisBll.YeniKodVer(),
                SiparisTarihi = DateTime.Now,
                CariId = tedarikci.Id,
                SubeId = sube.Id,
                SiparisDurumu = SiparisDurumu.Beklemede,
                GenelToplam = secili.Sum(x => x.OnerilenSiparisMiktari * x.AlisFiyati),
                Aciklama = "Sipariş Önerisi ekranından otomatik oluşturuldu."
            };

            if (!siparisBll.Insert(header)) return;

            var kalemler = secili.Select(x => (BaseHareketEntity)new SatinAlmaSiparisKalemleri
            {
                SatinAlmaSiparisId = header.Id,
                StokId = x.Id,
                BirimId = x.BirimId,
                Miktar = x.OnerilenSiparisMiktari,
                BirimFiyat = x.AlisFiyati,
                SatirToplami = x.OnerilenSiparisMiktari * x.AlisFiyati
            }).ToList();

            if (!new SatinAlmaSiparisKalemleriBll().Insert(kalemler))
            {
                Messages.UyariMesaji(
                    "Sipariş başlığı oluşturuldu ancak kalemler eklenemedi. " +
                    "Lütfen Satın Alma Siparişleri ekranından kontrol edin.");
                return;
            }

            Messages.BilgiMesaji($"'{header.Kod}' numaralı satın alma siparişi oluşturuldu.");
            Listele();
        }
    }
}
