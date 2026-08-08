// =============================================================================
// DOSYA   : ShowListForms.cs
// KATMAN  : ToptanSatisTakip.UI.Yonetim / Show
// AMAÇ    : Liste formlarını MDI veya dialog olarak açan generic yardımcı sınıf.
//           TForm: BaseListForm türevi herhangi bir liste formu olabilir.
//
//           Overloadlar:
//             ShowListForm(kartTuru)              → MDI pencere olarak aç
//             ShowListForm(kartTuru, prm)         → MDI pencere, parametreli
//             ShowDialogListForm(kartTuru, id)    → Dialog, tek seçim, id ile
//             ShowDialogListForm()                → Dialog, aktif/pasif toggle
//             ShowDialogListForm(kartTuru, list, multiSelect, prm) → Çoklu seçim
//             ShowDialogListForm(list, multiSelect, prm) → Yetki kontrolsüz çoklu
//             ShowDialogListForm(kartTuru, multiSelect, prm) → Liste dışı yok
//
//           KULLANIM: AnaForm menü butonları ve SelectFunctions.Sec() içinden.
//             ShowListForms<BankaListForm>.ShowListForm(KartTuru.Banka);
//             var entity = ShowListForms<BankaListForm>
//                 .ShowDialogListForm(KartTuru.Banka, txtBanka.Id);
// =============================================================================

using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities.Base;
using ToptanSatisTakip.Model.Entities.Base.Interfaces;
using ToptanSatisTakip.UI.Yonetim.Forms.BaseForms;
using ToptanSatisTakip.UI.Yonetim.Functions;

namespace ToptanSatisTakip.UI.Yonetim.Show
{
    /// <summary>
    /// BaseListForm türevi formları açan generic statik sınıf.
    /// Yetki kontrolü, MDI bağlama ve dialog modu bu sınıf tarafından yönetilir.
    /// </summary>
    /// <typeparam name="TForm">Açılacak liste formu tipi (BaseListForm türevi)</typeparam>
    public class ShowListForms<TForm> where TForm : BaseListForm
    {
        /// <summary>
        /// Liste formunu MDI alt penceresi olarak açar.
        /// Görüntüleme yetkisi kontrolü yapılır.
        /// Kullanım: ShowListForms&lt;CariListForm&gt;.ShowListForm(KartTuru.Cari);
        /// </summary>
        public static void ShowListForm(KartTuru kartTuru)
        {
            if (!kartTuru.YetkiKontrolu(YetkiTuru.Gorebilir)) return;

            var frm = (TForm)Activator.CreateInstance(typeof(TForm));
            frm.MdiParent = Form.ActiveForm;
            frm.Yukle();
            frm.Show();
        }

        /// <summary>
        /// Parametreli liste formunu MDI alt penceresi olarak açar.
        /// Alt liste formları için kullanılır (örn: BankaSubeListForm banka id alır).
        /// </summary>
        public static void ShowListForm(KartTuru kartTuru, params object[] prm)
        {
            if (!kartTuru.YetkiKontrolu(YetkiTuru.Gorebilir)) return;

            var frm = (TForm)Activator.CreateInstance(typeof(TForm), prm);
            frm.MdiParent = Form.ActiveForm;
            frm.Yukle();
            frm.Show();
        }

        /// <summary>
        /// Liste formunu dialog olarak açar ve seçilen kaydı döndürür.
        /// SelectFunctions.Sec() içinden çağrılır.
        /// seciliGelecekId: halihazırda seçili olan Id — form açılınca o satıra odaklanır.
        /// </summary>
        /// <returns>Seçilen BaseEntity, iptal edilirse null</returns>
        public static BaseEntity ShowDialogListForm(
            KartTuru kartTuru,
            long? seciliGelecekId,
            params object[] prm)
        {
            if (!kartTuru.YetkiKontrolu(YetkiTuru.Gorebilir)) return null;

            using (var frm = (TForm)Activator.CreateInstance(typeof(TForm), prm))
            {
                frm.seciliGelecekId = seciliGelecekId;
                frm.Yukle();

                if (!frm.IsDisposed)
                    frm.ShowDialog();

                return frm.DialogResult == DialogResult.OK
                    ? frm.selectedEntity
                    : null;
            }
        }

        /// <summary>
        /// Aktif/Pasif toggle butonu görünür şekilde dialog açar.
        /// Filtre şablonu yönetim ekranı gibi özel durumlarda kullanılır.
        /// </summary>
        public static void ShowDialogListForm()
        {
            using (var frm = (TForm)Activator.CreateInstance(typeof(TForm)))
            {
                // Aktif/Pasif toggle butonunu göster
                frm.AktifPasifButtonGoster = true;
                frm.Yukle();
                frm.ShowDialog();
            }
        }

        /// <summary>
        /// Çoklu seçim modunda liste formunu dialog olarak açar.
        /// MakbuzEditForm'daki BelgeSecimListForm gibi çoklu belge seçimi için.
        /// listeDisiTutulacakKayitlar: zaten seçili olan Id'ler — listede gösterilmez.
        /// </summary>
        /// <returns>Seçilen entity koleksiyonu, iptal edilirse null</returns>
        public static IEnumerable<IBaseEntity> ShowDialogListForm(
            KartTuru kartTuru,
            IList<long> listeDisiTutulacakKayitlar,
            bool multiSelect,
            params object[] prm)
        {
            if (!kartTuru.YetkiKontrolu(YetkiTuru.Gorebilir)) return null;

            using (var frm = (TForm)Activator.CreateInstance(typeof(TForm), prm))
            {
                frm.ListeDisiTutulacakKayitlar = listeDisiTutulacakKayitlar;
                frm.multiSelect = multiSelect;
                frm.Yukle();

                // Seçim kolonu ekle
                frm.RowSelect = new SelectRowFunctions(frm.Tablo);

                if (frm.EklenebilecekEntityVar)
                    frm.ShowDialog();

                return frm.DialogResult == DialogResult.OK
                    ? frm.SelectedEntities
                    : null;
            }
        }

        /// <summary>
        /// Yetki kontrolsüz çoklu seçim dialog.
        /// Aynı form içinden çağrılan iç seçimlerde kullanılır.
        /// </summary>
        public static IEnumerable<IBaseEntity> ShowDialogListForm(
            IList<long> listeDisiTutulacakKayitlar,
            bool multiSelect,
            params object[] prm)
        {
            using (var frm = (TForm)Activator.CreateInstance(typeof(TForm), prm))
            {
                frm.ListeDisiTutulacakKayitlar = listeDisiTutulacakKayitlar;
                frm.multiSelect = multiSelect;
                frm.Yukle();
                frm.RowSelect = new SelectRowFunctions(frm.Tablo);

                if (frm.EklenebilecekEntityVar)
                    frm.ShowDialog();

                return frm.DialogResult == DialogResult.OK
                    ? frm.SelectedEntities
                    : null;
            }
        }

        /// <summary>
        /// Liste dışı tutulacak Id listesi olmadan çoklu seçim dialog.
        /// Tüm kayıtların seçilebilir olduğu durumlarda kullanılır.
        /// </summary>
        public static IEnumerable<IBaseEntity> ShowDialogListForm(
            KartTuru kartTuru,
            bool multiSelect,
            params object[] prm)
        {
            if (!kartTuru.YetkiKontrolu(YetkiTuru.Gorebilir)) return null;

            using (var frm = (TForm)Activator.CreateInstance(typeof(TForm), prm))
            {
                frm.multiSelect = multiSelect;
                frm.Yukle();
                frm.RowSelect = new SelectRowFunctions(frm.Tablo);
                frm.ShowDialog();

                return frm.DialogResult == DialogResult.OK
                    ? frm.SelectedEntities
                    : null;
            }
        }
    }
}