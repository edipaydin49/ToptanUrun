// =============================================================================
// DOSYA   : SelectPictureFunctions.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Functions
// AMAÇ    : MyPictureEdit kontrolünde resim seç/sil işlemlerini yönetir.
//           Sağ tık popup menüsü, F4 ve çift tıklama ile resim seçilir.
//           Delete tuşu veya menü ile resim silinir.
//
//           Kullanım:
//             resimEdit.Sec(popUpMenu);  ← BaseEditForm içinde çağrılır
//             F4 veya çift tık → Dosya seçici açılır
//             Delete → Resim silinir
//             Sağ tık → Popup menü açılır
//                         [0] Resim Seç
//                         [1] Resim Sil (resim yoksa pasif)
//
//           KULLANIM: Şube logosu, kurum logosu gibi resim alanları içeren
//                     tüm EditForm'larda.
// =============================================================================

using DevExpress.XtraBars;
using System;
using System.Windows.Forms;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.UI.Win.UserControls.Controls;

namespace ToptanSatisTakip.UI.Win.Functions
{
    /// <summary>
    /// MyPictureEdit için resim seçim ve silme işlemleri yardımcı sınıfı.
    /// Static metodlar ile event bağlama ve temizleme yapılır.
    /// </summary>
    public static class SelectPictureFunctions
    {
        #region Değişkenler

        private static MyPictureEdit _pictureEdit; // Aktif resim kontrolü
        private static PopupMenu _popUpMenu;   // Sağ tık menüsü

        #endregion

        #region Event Temizleme

        /// <summary>
        /// Önceki bağlı event'leri temizler.
        /// Aynı resim kontrolüne birden fazla kez Sec() çağrılınca event birikimini önler.
        /// </summary>
        private static void RemoveEvents()
        {
            if (_pictureEdit == null) return;

            _pictureEdit.KeyDown -= PictureEdit_KeyDown;
            _pictureEdit.DoubleClick -= PictureEdit_DoubleClick;
            _pictureEdit.MouseUp -= PictureEdit_MouseUp;
            _popUpMenu.Popup -= PopUpMenu_Popup;

            foreach (BarItemLink link in _popUpMenu.ItemLinks)
                link.Item.ItemClick -= Buttons_ItemClick;
        }

        #endregion

        #region Public API

        /// <summary>
        /// MyPictureEdit kontrolüne resim seç/sil event'lerini bağlar.
        /// BaseEditForm içinde form yüklenirken çağrılır.
        /// Kullanım: txtLogo.Sec(popUpMenuResim);
        /// </summary>
        /// <param name="pictureEdit">Resim seçimi yönetilecek kontrol</param>
        /// <param name="popUpMenu">
        ///   Sağ tık menüsü — 2 buton içermelidir:
        ///   [0] Resim Seç butonu
        ///   [1] Resim Sil butonu
        /// </param>
        public static void Sec(this MyPictureEdit pictureEdit, PopupMenu popUpMenu)
        {
            RemoveEvents();

            _pictureEdit = pictureEdit;
            _popUpMenu = popUpMenu;

            // Klavye event'i — F4, Insert, Delete
            _pictureEdit.KeyDown += PictureEdit_KeyDown;

            // Çift tıklama — resim seçici açar
            _pictureEdit.DoubleClick += PictureEdit_DoubleClick;

            // Sağ tık — popup menü gösterir
            _pictureEdit.MouseUp += PictureEdit_MouseUp;

            // Popup menü açılınca sil butonunun durumunu güncelle
            _popUpMenu.Popup += PopUpMenu_Popup;

            // Menü butonlarını bağla
            foreach (BarItemLink link in _popUpMenu.ItemLinks)
                link.Item.ItemClick += Buttons_ItemClick;
        }

        #endregion

        #region Resim İşlemleri

        /// <summary>
        /// Dosya seçici diyalogu açar ve seçilen resmi kontrole yükler.
        /// </summary>
        private static void ResimSec()
        {
            var resim = GeneralFunctions.ResimYukle();
            if (resim == null) return;

            _pictureEdit.EditValue = resim;
        }

        /// <summary>
        /// Resim varsa kullanıcıdan onay alır ve kontrolü temizler.
        /// </summary>
        private static void ResimSil()
        {
            if (_pictureEdit.Image == null) return;

            if (Messages.SilMesaj("Resim") != DialogResult.Yes) return;

            _pictureEdit.EditValue = null;
        }

        #endregion

        #region Event Handler'lar

        /// <summary>
        /// Klavye kısayolları:
        ///   F4, Insert, Alt+Aşağı → Resim Seç
        ///   Delete → Resim Sil
        /// </summary>
        private static void PictureEdit_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Delete:
                    ResimSil();
                    break;

                case Keys.Insert:
                case Keys.F4:
                case Keys.Down when e.Modifiers == Keys.Alt:
                    ResimSec();
                    break;
            }
        }

        /// <summary>Çift tıklama → Resim Seç</summary>
        private static void PictureEdit_DoubleClick(object sender, EventArgs e)
        {
            ResimSec();
        }

        /// <summary>Sağ tık → Popup menü göster</summary>
        private static void PictureEdit_MouseUp(object sender, MouseEventArgs e)
        {
            e.ShowPopUpMenu(_popUpMenu);
        }

        /// <summary>
        /// Popup menü açılırken Sil butonunu günceller.
        /// Resim yoksa Sil butonu pasif olur.
        /// </summary>
        private static void PopUpMenu_Popup(object sender, EventArgs e)
        {
            // [1] indeksli buton = Resim Sil — resim yoksa pasif
            _popUpMenu.ItemLinks[1].Item.Enabled = _pictureEdit.Image != null;
        }

        /// <summary>
        /// Popup menü buton tıklama:
        ///   [0] = Resim Seç
        ///   [1] = Resim Sil
        /// </summary>
        private static void Buttons_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (e.Item == _popUpMenu.ItemLinks[0].Item)
                ResimSec();
            else if (e.Item == _popUpMenu.ItemLinks[1].Item)
                ResimSil();
        }

        #endregion
    }
}