// =============================================================================
// DOSYA   : OzelKodListForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / OzelKodForms
// AMAÇ    : Özel kod kayıtlarını listeleyen form. İki modda çalışır:
//           1. Ana menüden parametresiz açılınca → TÜM özel kodlar listelenir.
//           2. Stok/Cari/UrunGrubu/Plasiyer/Banka/BankaHesap/Indirim/
//              SatisFatura/Kasa EditForm'larından ShowDialogListForm
//              (KartTuru.OzelKod, id, hedefKartTuru) ile açılınca → sadece o
//              formun ait olduğu KartTuru'ya (örn. Stok) sahip özel kodlar
//              listelenir (bkz. IlceListForm'daki aynı desen).
// GRID    : Id | Kod | Özel Kod Adı | Kod Türü | Kart Türü
// NOT     : OzelKod : BaseEntity → Durum alanı YOKTUR.
//           aktif/pasif butonu çalışmaz.
//           SecimYap'ta dönen entity → OzelKodL DTO (OzelKodAdi alanı kullanılır).
// DÜZELTME: Önceden bu form her zaman TÜM özel kodları (72 kart türünün
//           hepsini karışık) gösteriyordu — bir Stok kartı için özel kod
//           seçerken Cari/Banka gibi alakasız kart türlerinin özel kodları
//           da listede görünüyordu. Artık çağıran EditForm hangi kart
//           türünden seçim yapılacağını (prm) bildirebiliyor.
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.OzelKodForms
{
    /// <summary>
    /// Özel kod listesi formu.
    /// OzelKodBll.List() → OzelKodL DTO listesi döndürür.
    /// KodTuru ve KartTuru enum değerleri grid'de gösterilir.
    /// </summary>
    public partial class OzelKodListForm : BaseListForm
    {
        /// <summary>
        /// Filtrelenecek hedef kart türü. Null ise tüm özel kodlar listelenir.
        /// </summary>
        private readonly KartTuru? _hedefKartTuru;

        /// <summary>
        /// Parametresiz constructor — ana menüden açılınca tüm özel kodlar listelenir.
        /// </summary>
        public OzelKodListForm()
        {
            InitializeComponent();
            bll = new OzelKodBll();
            _hedefKartTuru = null;
            Text = "Özel Kod Listesi";

            tablo.CustomColumnDisplayText += Tablo_CustomColumnDisplayText;
        }

        /// <summary>
        /// Kart türü filtreli constructor — bir EditForm'un SecimYap()
        /// metodundan ShowDialogListForm(KartTuru.OzelKod, id, hedefKartTuru)
        /// ile açılınca sadece o kart türüne ait özel kodlar listelenir.
        /// </summary>
        /// <param name="hedefKartTuru">Filtrelenecek kart türü (örn. KartTuru.Stok).</param>
        public OzelKodListForm(KartTuru hedefKartTuru)
        {
            InitializeComponent();
            bll = new OzelKodBll();
            _hedefKartTuru = hedefKartTuru;
            Text = "Özel Kod Listesi";

            tablo.CustomColumnDisplayText += Tablo_CustomColumnDisplayText;
        }

        /// <summary>KodTuru ve KartTuru enum değerlerini Türkçe açıklamayla gösterir.</summary>
        private void Tablo_CustomColumnDisplayText(object sender, DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventArgs e)
        {
            if (e.Column == colKodTuru && e.Value is OzelKodTuru kodTuru)
                e.DisplayText = kodTuru.ToName();
            else if (e.Column == colKartTuru && e.Value is KartTuru kartTuru)
                e.DisplayText = kartTuru.ToName();
        }

        /// <summary>
        /// Grid, navigator ve form tipi tanımlamaları.
        /// formShow: OzelKodEditForm açılacağını belirtir.
        /// </summary>
        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.OzelKod;
            formShow = new ShowEditForms<OzelKodEditForm>();
            navigator = longNavigator.Navigator;
        }

        /// <summary>
        /// Grid'i doldurur.
        /// OzelKod : BaseEntity — Durum yok; FilterFunctions.Filter KULLANILMAZ.
        /// _hedefKartTuru verilmişse (bir EditForm'dan seçim amacıyla açıldıysa)
        /// sadece o kart türüne ait özel kodlar listelenir; verilmemişse
        /// (ana menüden bağımsız açılış) tüm özel kodlar listelenir.
        /// OzelKodBll.List() → OzelKodL DTO listesi (koda göre sıralı).
        /// </summary>
        protected override void Listele()
        {
            if (_hedefKartTuru.HasValue)
            {
                grid.DataSource = ((OzelKodBll)bll)
                    .List(x => x.KartTuru == _hedefKartTuru.Value);
                Tablo.ViewCaption = "Özel Kodlar (" + _hedefKartTuru.Value.ToName() + ")";
            }
            else
            {
                grid.DataSource = ((OzelKodBll)bll).List(x => true);
                Tablo.ViewCaption = "Özel Kodlar (Tümü)";
            }
        }
    }
}