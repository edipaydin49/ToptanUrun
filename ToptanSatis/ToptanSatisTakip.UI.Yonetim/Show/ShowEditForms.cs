// =============================================================================
// DOSYA   : ShowEditForms.cs
// KATMAN  : ToptanSatisTakip.UI.Yonetim / Show
// AMAÇ    : Düzenleme formlarını dialog olarak açan generic yardımcı sınıf.
//           IBaseFormShow'u implement eder — BaseListForm.formShow buna atanır.
//           TForm: BaseEditForm türevi herhangi bir düzenleme formu olabilir.
//
//           Overloadlar:
//             ShowDialogEditForms(kartTuru, id)          → Yetki kontrolü ile
//             ShowDialogEditForms(kartTuru, id, prm)     → Yetki + parametreli
//             ShowDialogEditForms(id, prm)               → Yetki kontrolsüz
//             ShowDialogEditForms(id?, prm)              → Sadece Yukle() çağırır
//             ShowDialogEditForms(prm)                   → bool döner
//             ShowDialogEditForms(kartTuru, prm)         → Yetki + bool döner
//             ShowDialogEditForms(kartTuru)              → Update modu
//             ShowDialogEditForms()                      → Parametresiz
//             ShowDialogEditForms(islemTuru, prm)        → IslemTuru belirlenen
//             ShowDialogEditForms<T>(prm)                → Entity döner (DokumParametleri vb.)
//
//           KULLANIM: BaseListForm.formShow = new ShowEditForms<BankaEditForm>();
//             formShow.ShowDialogEditForms(KartTuru.Banka, secilenId);
// =============================================================================

using System;
using System.Windows.Forms;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities.Base.Interfaces;
using ToptanSatisTakip.UI.Yonetim.Forms.BaseForms;
using ToptanSatisTakip.UI.Yonetim.Functions;
using ToptanSatisTakip.UI.Yonetim.Show.Interfaces;

namespace ToptanSatisTakip.UI.Yonetim.Show
{
    /// <summary>
    /// BaseEditForm türevi formları açan generic statik sınıf.
    /// IBaseFormShow'u implement eder.
    /// </summary>
    /// <typeparam name="TForm">Açılacak düzenleme formu tipi (BaseEditForm türevi)</typeparam>
    public class ShowEditForms<TForm> : IBaseFormShow where TForm : BaseEditForm
    {
        /// <summary>
        /// IBaseFormShow implementasyonu — BaseListForm tarafından instance üzerinden çağrılır.
        /// Yetki kontrolü, Insert/Update modu ve formu açma işlemlerini yapar.
        /// id = 0 → Insert, id > 0 → Update modu.
        /// </summary>
        /// <returns>Kaydedilen Id, iptal edilirse 0</returns>
        public long ShowDialogEditForms(KartTuru kartTuru, long id)
        {
            if (!Functions.GeneralFunctions.EditFormYetkiKontrolu(id, kartTuru)) return 0;

            using (var frm = (TForm)Activator.CreateInstance(typeof(TForm)))
            {
                frm.BaseIslemTuru = id > 0 ? IslemTuru.EntityUpdate : IslemTuru.EntityInsert;
                frm.id = id;
                frm.Yukle();
                frm.ShowDialog();
                return frm.refreshYapilacak ? frm.id : 0;
            }
        }

        /// <summary>
        /// Parametreli, yetki kontrolü ile EditForm dialog olarak açar.
        /// MakbuzEditForm gibi constructor parametre alan formlar için.
        /// </summary>
        public static long ShowDialogEditForms(KartTuru kartTuru, long id, params object[] prm)
        {
            if (!Functions.GeneralFunctions.EditFormYetkiKontrolu(id, kartTuru)) return 0;

            using (var frm = (TForm)Activator.CreateInstance(typeof(TForm), prm))
            {
                frm.BaseIslemTuru = id > 0 ? IslemTuru.EntityUpdate : IslemTuru.EntityInsert;
                frm.id = id;
                frm.Yukle();
                frm.ShowDialog();
                return frm.refreshYapilacak ? frm.id : 0;
            }
        }

        /// <summary>
        /// Yetki kontrolsüz, parametreli EditForm dialog olarak açar.
        /// Formun kendi içinden açılan alt formlar için kullanılır.
        /// </summary>
        public static long ShowDialogEditForms(long id, params object[] prm)
        {
            using (var frm = (TForm)Activator.CreateInstance(typeof(TForm), prm))
            {
                frm.BaseIslemTuru = id > 0 ? IslemTuru.EntityUpdate : IslemTuru.EntityInsert;
                frm.id = id;
                frm.Yukle();
                frm.ShowDialog();
                return frm.refreshYapilacak ? frm.id : 0;
            }
        }

        /// <summary>
        /// Nullable id ile EditForm açar — sadece Yukle() çağırır, IslemTuru atamaz.
        /// KurumBilgileriEditForm gibi sabit tekil kayıt formları için.
        /// </summary>
        public static void ShowDialogEditForms(long? id, params object[] prm)
        {
            using (var frm = (TForm)Activator.CreateInstance(typeof(TForm), prm))
            {
                frm.Yukle();
                frm.ShowDialog();
            }
        }

        /// <summary>
        /// Parametreli, bool dönen EditForm dialog.
        /// DialogResult.OK ise true, Iptal/Kapat ise false döner.
        /// </summary>
        public static bool ShowDialogEditForms(params object[] prm)
        {
            using (var frm = (TForm)Activator.CreateInstance(typeof(TForm), prm))
            {
                frm.Yukle();
                return frm.DialogResult == DialogResult.OK;
            }
        }

        /// <summary>
        /// Yetki kontrolü ile bool dönen EditForm dialog.
        /// Görüntüleme yetkisi yoksa false döner.
        /// </summary>
        public static bool ShowDialogEditForms(KartTuru kartTuru, params object[] prm)
        {
            if (!kartTuru.YetkiKontrolu(YetkiTuru.Gorebilir)) return false;

            using (var frm = (TForm)Activator.CreateInstance(typeof(TForm), prm))
            {
                frm.Yukle();
                frm.ShowDialog();
                return frm.DialogResult == DialogResult.OK;
            }
        }

        /// <summary>
        /// Update modunda, yetki kontrolü ile EditForm açar.
        /// Tek kayıtlı ayar formları için (KullaniciParametreEditForm vb.).
        /// </summary>
        public static void ShowDialogEditForms(KartTuru kartTuru)
        {
            if (!kartTuru.YetkiKontrolu(YetkiTuru.Gorebilir)) return;

            using (var frm = (TForm)Activator.CreateInstance(typeof(TForm)))
            {
                frm.BaseIslemTuru = IslemTuru.EntityUpdate;
                frm.Yukle();
                frm.ShowDialog();
            }
        }

        /// <summary>
        /// Parametresiz EditForm dialog açar.
        /// Basit tek kayıtlı formlar için kullanılır.
        /// </summary>
        public static void ShowDialogEditForms()
        {
            using (var frm = (TForm)Activator.CreateInstance(typeof(TForm)))
            {
                frm.Yukle();
                frm.ShowDialog();
            }
        }

        /// <summary>
        /// IslemTuru manuel belirtilerek EditForm dialog açar.
        /// refreshYapilacak true ise true döner.
        /// </summary>
        public static bool ShowDialogEditForms(IslemTuru islemTuru, params object[] prm)
        {
            using (var frm = (TForm)Activator.CreateInstance(typeof(TForm), prm))
            {
                frm.BaseIslemTuru = IslemTuru.EntityUpdate;
                frm.Yukle();
                frm.ShowDialog();
                return frm.refreshYapilacak;
            }
        }

        /// <summary>
        /// Generic entity dönen EditForm dialog.
        /// TabloDokumParametreleri → DokumParametleri gibi formun doldurup döndürdüğü
        /// entity nesneleri için kullanılır.
        /// Kullanım: var dp = ShowEditForms&lt;TabloDokumParametreleri&gt;
        ///     .ShowDialogEditForms&lt;DokumParametleri&gt;(raporBaslik);
        /// </summary>
        public static T ShowDialogEditForms<T>(params object[] prm) where T : IBaseEntity
        {
            using (var frm = (TForm)Activator.CreateInstance(typeof(TForm), prm))
            {
                frm.Yukle();
                frm.ShowDialog();
                return (T)frm.ReturnEntity();
            }
        }
    }
}