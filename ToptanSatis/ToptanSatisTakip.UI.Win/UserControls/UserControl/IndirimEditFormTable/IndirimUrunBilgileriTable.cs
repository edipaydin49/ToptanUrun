// =============================================================================
// DOSYA   : IndirimUrunBilgileriTable.cs
// KATMAN  : ToptanSatisTakip.UI.Win / UserControls / UserControl / IndirimEditFormTable
// AMAÇ    : IndirimEditForm içine gömülen indirim kapsamı alt tablosu
//           (BaseTablo türevi) — referans proje (OgrenciTakip)
//           IndiriminUygulanacagiHizmetlerTable ile aynı desende, RolYetkileriTable
//           ile aynı yerel BaseTablo kalıbını izler.
//           Her satır: indirimin uygulanacağı TEK bir kapsam — Stok, Ürün
//           Grubu veya Ürün Kategorisi (üçü karşılıklı dışlayıcı).
// =============================================================================

using System.Linq;
using System.Windows.Forms;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.UI.Win.Forms.StokForms;
using ToptanSatisTakip.UI.Win.Forms.UrunGrubuForms;
using ToptanSatisTakip.UI.Win.Forms.UrunKategorisiForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;
using ToptanSatisTakip.UI.Win.UserControls.UserControl.Base;

namespace ToptanSatisTakip.UI.Win.UserControls.UserControl.IndirimEditFormTable
{
    public partial class IndirimUrunBilgileriTable : BaseTablo
    {
        public IndirimUrunBilgileriTable()
        {
            InitializeComponent();

            Bll = new IndirimUrunBilgileriBll();
            Tablo = tablo;
            EventsLoad();
        }

        protected internal override void Listele()
        {
            tablo.GridControl.DataSource = ((IndirimUrunBilgileriBll)Bll)
                .List(x => x.IndirimId == OwnerForm.id)
                .ToBindingList<IndirimUrunBilgileriL>();
        }

        /// <summary>
        /// Kullanıcıya hangi kapsam türünü ekleyeceği sorulur (Stok / Ürün
        /// Grubu / Ürün Kategorisi), seçilen türe göre ilgili liste formu
        /// dialog olarak açılır. Aynı kayıt ikinci kez eklenemez.
        /// </summary>
        protected override void HareketEkle()
        {
            var kapsamTuru = MessageBox.Show(
                "Stok bazlı indirim kapsamı eklemek için EVET,\n" +
                "Ürün Grubu veya Ürün Kategorisi bazlı eklemek için HAYIR seçiniz.",
                "İndirim Kapsamı",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (kapsamTuru == DialogResult.Cancel) return;

            if (kapsamTuru == DialogResult.Yes)
            {
                EkleStok();
                return;
            }

            var altTur = MessageBox.Show(
                "Ürün Grubu bazlı eklemek için EVET,\n" +
                "Ürün Kategorisi bazlı eklemek için HAYIR seçiniz.",
                "İndirim Kapsamı",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (altTur == DialogResult.Yes) EkleUrunGrubu();
            else if (altTur == DialogResult.No) EkleUrunKategorisi();
        }

        private void EkleStok()
        {
            var source = tablo.DataController.ListSource;
            var mevcutlar = source.Cast<IndirimUrunBilgileriL>().Where(x => !x.Delete).ToList();

            var entity = ShowListForms<StokListForm>.ShowDialogListForm(KartTuru.Stok, null);
            if (entity == null) return;
            var stok = entity as StokL;
            if (stok == null) return;

            if (mevcutlar.Any(x => x.StokId == stok.Id))
            {
                MessageBox.Show("Bu stok zaten ekli.", "Uyarı");
                return;
            }

            SatirEkle(new IndirimUrunBilgileriL
            {
                IndirimId = OwnerForm.id,
                StokId = stok.Id,
                StokAdi = stok.StokAdi,
                Insert = true
            });
        }

        private void EkleUrunGrubu()
        {
            var source = tablo.DataController.ListSource;
            var mevcutlar = source.Cast<IndirimUrunBilgileriL>().Where(x => !x.Delete).ToList();

            var entity = ShowListForms<UrunGrubuListForm>.ShowDialogListForm(KartTuru.UrunGrubu, null);
            if (entity == null) return;
            var ug = entity as UrunGrubuL;
            if (ug == null) return;

            if (mevcutlar.Any(x => x.UrunGrubuId == ug.Id))
            {
                MessageBox.Show("Bu ürün grubu zaten ekli.", "Uyarı");
                return;
            }

            SatirEkle(new IndirimUrunBilgileriL
            {
                IndirimId = OwnerForm.id,
                UrunGrubuId = ug.Id,
                UrunGrubuAdi = ug.UrunGrubuAdi,
                Insert = true
            });
        }

        private void EkleUrunKategorisi()
        {
            var source = tablo.DataController.ListSource;
            var mevcutlar = source.Cast<IndirimUrunBilgileriL>().Where(x => !x.Delete).ToList();

            var entity = ShowListForms<UrunKategorisiListForm>.ShowDialogListForm(KartTuru.UrunKategorisi, null);
            if (entity == null) return;
            var uk = entity as UrunKategorisiL;
            if (uk == null) return;

            if (mevcutlar.Any(x => x.UrunKategorisiId == uk.Id))
            {
                MessageBox.Show("Bu ürün kategorisi zaten ekli.", "Uyarı");
                return;
            }

            SatirEkle(new IndirimUrunBilgileriL
            {
                IndirimId = OwnerForm.id,
                UrunKategorisiId = uk.Id,
                UrunKategorisiAdi = uk.KategoriAdi,
                Insert = true
            });
        }

        private void SatirEkle(IndirimUrunBilgileriL row)
        {
            tablo.DataController.ListSource.Add(row);
            tablo.Focus();
            tablo.RefleshDataSource();
            tablo.FocusedRowHandle = tablo.DataRowCount - 1;
            ButtonEnabledDurumu(true);
        }
    }
}
