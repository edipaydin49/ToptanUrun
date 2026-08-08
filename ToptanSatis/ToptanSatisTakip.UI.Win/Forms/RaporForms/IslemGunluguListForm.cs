// =============================================================================
// DOSYA   : IslemGunluguListForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / RaporForms
// AMAÇ    : İşlem denetim izini (audit log) gösteren salt-okunur ekran.
//           Kayıtlar BaseBll.BaseInsert/BaseUpdate/BaseDelete tarafından
//           otomatik yazılır — bu ekran sadece görüntüleme içindir.
//           Varsayılan: son 30 gün (hacim yüksek olabileceğinden). "Tarih
//           Aralığı" ribbon butonuyla genişletilebilir.
// =============================================================================

using DevExpress.XtraBars;
using DevExpress.XtraGrid.Views.Base;
using System;
using System.Linq;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;

namespace ToptanSatisTakip.UI.Win.Forms.RaporForms
{
    public partial class IslemGunluguListForm : BaseListForm
    {
        private DateTime _baslangic = DateTime.Today.AddDays(-30);
        private DateTime _bitis = DateTime.Today;

        public IslemGunluguListForm()
        {
            InitializeComponent();
            bll = new IslemGunluguBll();
            Text = "İşlem Denetim İzi";

            HideItems = new BarItem[] { btnYeni, btnDuzelt, btnSil };

            tablo.CustomColumnDisplayText += Tablo_CustomColumnDisplayText;
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.IslemGunlugu;
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            // _bitis.AddDays(1) doğrudan lambda içinde çağrılırsa EF6 bunu
            // "x alanına bağlı sabit" sanıp SQL'e çevirmeye çalışıyor ve
            // CS0234/NotSupportedException fırlatıyor — bu yüzden sonucu
            // sorgudan önce ayrı bir yerel değişkene alıyoruz.
            var bitisDahil = _bitis.AddDays(1);
            grid.DataSource = ((IslemGunluguBll)bll)
                .Listele(x => x.Tarih >= _baslangic && x.Tarih <= bitisDahil)
                .ToList();
            Tablo.ViewCaption = $"İşlem Denetim İzi ({_baslangic:dd.MM.yyyy} - {_bitis:dd.MM.yyyy})";
        }

        private void Tablo_CustomColumnDisplayText(object sender, CustomColumnDisplayTextEventArgs e)
        {
            if (e.Column == colIslemTuru && e.Value is IslemTuru islemTuru)
                e.DisplayText = islemTuru.ToName();
        }

        protected override void ShowEditForm(long id) { }
        protected override void EntityDelete() { }

        protected override void Button_ItemClick(object sender, ItemClickEventArgs e)
        {
            base.Button_ItemClick(sender, e);
            if (e.Item == btnTarihAraligi) TarihAraligiSec();
        }

        private void TarihAraligiSec()
        {
            using (var form = new TarihAraligiSecForm(_baslangic, _bitis))
            {
                if (form.ShowDialog() != System.Windows.Forms.DialogResult.OK) return;

                _baslangic = form.Baslangic;
                _bitis = form.Bitis;

                Listele();
            }
        }
    }
}
