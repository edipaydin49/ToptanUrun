// =============================================================================
// DOSYA   : KullaniciBirimYetkileriListForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / KullaniciBirimYetkileriForms
// AMAÇ    : Kullanıcı bazlı şube erişim kısıtlamalarını (KullaniciBirimYetkileri)
//           yöneten ekran. Standart Yeni/Düzelt akışı yoktur (BaseHareketEntity,
//           Kod alanı yok, "değiştirme" anlamsız) — "Yeni Ekle" özel butonu
//           KullaniciBirimYetkileriEkleForm dialog'unu açar, Sil ile kayıt
//           kaldırılır. Bkz. GeneralFunctions.SubeYetkiKontrolu() — bu kayıtlar
//           o metod tarafından okunur.
// =============================================================================

using System.Collections.Generic;
using DevExpress.XtraBars;
using System.Windows.Forms;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.Entities.Base;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;

namespace ToptanSatisTakip.UI.Win.Forms.KullaniciBirimYetkileriForms
{
    public partial class KullaniciBirimYetkileriListForm : BaseListForm
    {
        public KullaniciBirimYetkileriListForm()
        {
            InitializeComponent();
            bll = new KullaniciBirimYetkileriBll();
            Text = "Kullanıcı Şube Yetkileri";

            // Standart Yeni/Düzelt akışı yok — bkz. dosya başlığı.
            HideItems = new BarItem[] { btnYeni, btnDuzelt };
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.KullaniciBirimYetkileri;
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            grid.DataSource = ((KullaniciBirimYetkileriBll)bll).List(x => true);
            Tablo.ViewCaption = "Kullanıcı Şube Yetkileri";
        }

        /// <summary>Düzenlenebilir bir kayıt yok — çift tıklamada hiçbir şey yapmamalı.</summary>
        protected override void ShowEditForm(long id) { }

        /// <summary>
        /// KullaniciBirimYetkileriBll (BaseHareketBll) IBaseCommonBll uygulamaz —
        /// temel sınıfın Delete() cast'i InvalidCastException fırlatır, bu
        /// yüzden burada Delete(IList&lt;BaseHareketEntity&gt;) ile özel olarak yönetilir.
        /// </summary>
        protected override void EntityDelete()
        {
            var entity = Tablo.GetRow<BaseHareketEntity>();
            if (entity == null) return;
            if (Messages.SilMesaj("Şube Yetkisi") != DialogResult.Yes) return;

            using (var yetkiBll = new KullaniciBirimYetkileriBll())
            {
                if (!yetkiBll.Delete(new List<BaseHareketEntity> { entity })) return;
            }

            Tablo.DeleteSelectedRows();
            Tablo.RowFocus(Tablo.FocusedRowHandle);
        }

        protected override void Button_ItemClick(object sender, ItemClickEventArgs e)
        {
            base.Button_ItemClick(sender, e);
            if (e.Item == btnYeniEkle) YeniEkle();
        }

        private void YeniEkle()
        {
            using (var frm = new KullaniciBirimYetkileriEkleForm())
            {
                if (frm.ShowDialog() != DialogResult.OK) return;

                using (var yetkiBll = new KullaniciBirimYetkileriBll())
                {
                    if (!yetkiBll.InsertSingle(frm.Sonuc))
                    {
                        Messages.HataMesaji("Kayıt eklenemedi.");
                        return;
                    }
                }

                Listele();
            }
        }
    }
}
