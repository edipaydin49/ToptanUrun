// =============================================================================
// DOSYA   : SelectRepositoryFunctions.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Functions
// AMAÇ    : Alt tablo grid'lerinde (BaseTablo türevi) ilişkili kayıt seçimi.
//           Grid içindeki RepositoryItemButtonEdit hücrelerinden F4 ile
//           popup liste açar ve seçilen değeri ilgili kolona yazar.
//
//           SelectFunctions'tan farkı:
//             SelectFunctions  → EditForm üzerindeki MyButtonEdit için
//             SelectRepositoryFunctions → Grid hücresi içindeki ButtonEdit için
//
//           Kullanım:
//             colStokAdi.Sec(tablo, navigator, repositoryStok, colStokId);
//             F4, Alt+Aşağı, Çift tıklama → popup açar
//             Ctrl+Shift+Delete → hücreyi temizler
//
//           KULLANIM: SiparisKalemleriTable, FaturaKalemleriTable gibi
//                     alt tablo UserControl'lerinde.
// =============================================================================

using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Windows.Forms;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.UI.Win.Forms.BankaForms;
using ToptanSatisTakip.UI.Win.Forms.BankaHesapForms;
using ToptanSatisTakip.UI.Win.Forms.BankaSubeForms;
using ToptanSatisTakip.UI.Win.Forms.KasaForms;
using ToptanSatisTakip.UI.Win.Forms.OdemeTuruForms;
using ToptanSatisTakip.UI.Win.Forms.StokForms;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Functions
{
    /// <summary>
    /// Alt tablo grid'lerindeki ButtonEdit hücrelerinden ilişkili kayıt seçimini yönetir.
    /// ToptanSatiş'e özgü form bağımlılıkları form sınıfları oluşturuldukça eklenecektir.
    /// </summary>
    public static class SelectRepositoryFunctions
    {
        #region Değişkenler

        private static GridView _tablo;
        private static ControlNavigator _navigator;
        private static RepositoryItemButtonEdit _buttonEdit;
        private static GridColumn _idColumn;      // Id yazılacak kolon
        private static GridColumn _nameColumn;    // Ad yazılacak kolon
        private static GridColumn _prmIdColumn;   // Parametre Id kolonu (örn: BankaId)
        private static GridColumn _prmNameColumn; // Parametre Ad kolonu
        private static bool _sadeceStoguOlanlar;  // repositoryStok: 0/altı miktarlı ürünleri listeden gizle

        #endregion

        #region Event Temizleme

        /// <summary>
        /// Önceki bağlı event'leri temizler.
        /// </summary>
        private static void RemoveEvent()
        {
            if (_buttonEdit == null) return;

            _buttonEdit.ButtonClick -= ButtonEdit_ButtonClick;
            _buttonEdit.KeyDown -= ButtonEdit_KeyDown;
            _buttonEdit.DoubleClick -= ButtonEdit_DoubleClick;
            _tablo.KeyDown -= Tablo_KeyDown;
        }

        #endregion

        #region Public API — Sec Overloadları

        /// <summary>
        /// Tek kolon seçimi için event bağlama.
        /// Stok, OdemeTuru gibi tek referans içeren hücre seçimleri için.
        /// Kullanım: colStokAdi.Sec(tablo, navigator, repositoryStok, colStokId);
        /// sadeceStoguOlanlar: sadece repositoryStok için geçerlidir — true ise
        /// açılan Stok Listesi'nde StokMiktari 0/altında olan ürünler hiç
        /// görünmez (satış amaçlı kalem seçimlerinde kullanılır; Satın Alma
        /// gibi tükenmiş ürünü de görmek/seçmek gereken akışlarda false kalır).
        /// </summary>
        public static void Sec(
            this GridColumn nameColumn,
            GridView tablo,
            ControlNavigator navigator,
            RepositoryItemButtonEdit buttonEdit,
            GridColumn idColumn,
            bool sadeceStoguOlanlar = false)
        {
            RemoveEvent();

            _tablo = tablo;
            _navigator = navigator;
            _buttonEdit = buttonEdit;
            _idColumn = idColumn;
            _nameColumn = nameColumn;
            _sadeceStoguOlanlar = sadeceStoguOlanlar;

            _buttonEdit.ButtonClick += ButtonEdit_ButtonClick;
            _buttonEdit.KeyDown += ButtonEdit_KeyDown;
            _buttonEdit.DoubleClick += ButtonEdit_DoubleClick;
            _tablo.KeyDown += Tablo_KeyDown;
        }

        /// <summary>
        /// Çift kolon seçimi için event bağlama.
        /// BankaSube gibi üst referansa (Banka) bağlı seçimler için.
        /// Kullanım: colBankaSubeAdi.Sec(tablo, nav, repo, colBankaSubeId, colBankaId, colBankaAdi);
        /// </summary>
        public static void Sec(
            this GridColumn nameColumn,
            GridView tablo,
            ControlNavigator navigator,
            RepositoryItemButtonEdit buttonEdit,
            GridColumn idColumn,
            GridColumn prmIdColumn,
            GridColumn prmNameColumn)
        {
            RemoveEvent();

            _tablo = tablo;
            _navigator = navigator;
            _buttonEdit = buttonEdit;
            _idColumn = idColumn;
            _nameColumn = nameColumn;
            _prmIdColumn = prmIdColumn;
            _prmNameColumn = prmNameColumn;

            _buttonEdit.ButtonClick += ButtonEdit_ButtonClick;
            _buttonEdit.KeyDown += ButtonEdit_KeyDown;
            _buttonEdit.DoubleClick += ButtonEdit_DoubleClick;
            _tablo.KeyDown += Tablo_KeyDown;
        }

        #endregion

        #region Event Handler'lar

        private static void ButtonEdit_ButtonClick(
            object sender,
            DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            SecimYap();
        }

        private static void ButtonEdit_DoubleClick(object sender, EventArgs e)
        {
            SecimYap();
        }

        private static void ButtonEdit_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Delete when e.Control && e.Shift:
                    // Ctrl+Shift+Delete → hücreyi temizle
                    _tablo.SetFocusedRowCellValue(_idColumn, null);
                    _tablo.SetFocusedRowCellValue(_nameColumn, null);
                    _navigator.Buttons.DoClick(_navigator.Buttons.EndEdit);
                    break;

                case Keys.F4:
                case Keys.Down when e.Alt:
                    SecimYap();
                    break;
            }
        }

        private static void Tablo_KeyDown(object sender, KeyEventArgs e)
        {
            if (_tablo.FocusedColumn.ColumnEdit == null) return;

            var type = _tablo.FocusedColumn.ColumnEdit.GetType();
            if (type != typeof(RepositoryItemButtonEdit)) return;

            switch (e.KeyCode)
            {
                case Keys.Delete when e.Control && e.Shift:
                    _tablo.SetFocusedRowCellValue(_idColumn, null);
                    _tablo.SetFocusedRowCellValue(_nameColumn, null);
                    _navigator.Buttons.DoClick(_navigator.Buttons.EndEdit);
                    break;

                case Keys.F4:
                case Keys.Down when e.Alt:
                    SecimYap();
                    break;
            }
        }

        #endregion

        #region Seçim Yap

        /// <summary>
        /// En son Sec() çağrısıyla bağlanan hücre için seçim popup'ını dışarıdan
        /// (ör. HareketEkle() sonrası, kullanıcı F4'e basmadan) tetikler.
        /// </summary>
        public static void SecimiTetikle() => SecimYap();

        /// <summary>
        /// Aktif hücre adına göre ilgili popup liste formunu açar ve
        /// seçilen değeri Id ve Ad kolonlarına yazar.
        /// ToptanSatiş'e özgü alanlar buraya eklenir.
        /// </summary>
        private static void SecimYap()
        {
            switch (_buttonEdit.Name)
            {
                // ── Banka ───────────────────────────────────────────────────
                case "repositoryBanka":
                    {
                        if (!_nameColumn.OptionsColumn.AllowEdit) return;

                        var id = _tablo.GetRowCellId(_idColumn);
                        var entity = (BankaL)ShowListForms<BankaListForm>
                            .ShowDialogListForm(KartTuru.Banka, id);
                        if (entity == null) return;
                        _tablo.SetFocusedRowCellValue(_idColumn, entity.Id);
                        _tablo.SetFocusedRowCellValue(_nameColumn, entity.BankaAdi);
                        _navigator.Buttons.DoClick(_navigator.Buttons.EndEdit);
                        break;
                    }

                // ── Banka Şube ───────────────────────────────────────────────
                case "repositoryBankaSube":
                    {
                        if (!_nameColumn.OptionsColumn.AllowEdit) return;

                        var id = _tablo.GetRowCellId(_idColumn);
                        var entity = (BankaSubeL)ShowListForms<BankaSubeListForm>
                            .ShowDialogListForm(KartTuru.BankaSube, id);
                        if (entity == null) return;
                        _tablo.SetFocusedRowCellValue(_idColumn, entity.Id);
                        _tablo.SetFocusedRowCellValue(_nameColumn, entity.SubeAdi);
                        _navigator.Buttons.DoClick(_navigator.Buttons.EndEdit);
                        break;
                    }

                // ── Banka Hesap ───────────────────────────────────────────────
                case "repositoryBankaHesap":
                    {
                        if (!_nameColumn.OptionsColumn.AllowEdit) return;

                        var id = _tablo.GetRowCellId(_idColumn);
                        var entity = (BankaHesapL)ShowListForms<BankaHesapListForm>
                            .ShowDialogListForm(KartTuru.BankaHesap, id);
                        if (entity == null) return;
                        _tablo.SetFocusedRowCellValue(_idColumn, entity.Id);
                        _tablo.SetFocusedRowCellValue(_nameColumn, entity.HesapAdi);
                        _navigator.Buttons.DoClick(_navigator.Buttons.EndEdit);
                        break;
                    }

                // ── Kasa ─────────────────────────────────────────────────────
                case "repositoryKasa":
                    {
                        if (!_nameColumn.OptionsColumn.AllowEdit) return;

                        var id = _tablo.GetRowCellId(_idColumn);
                        var entity = (KasaL)ShowListForms<KasaListForm>
                            .ShowDialogListForm(KartTuru.Kasa, id);
                        if (entity == null) return;
                        _tablo.SetFocusedRowCellValue(_idColumn, entity.Id);
                        _tablo.SetFocusedRowCellValue(_nameColumn, entity.KasaAdi);
                        _navigator.Buttons.DoClick(_navigator.Buttons.EndEdit);
                        break;
                    }

                // ── Stok ─────────────────────────────────────────────────────
                case "repositoryStok":
                    {
                        if (!_nameColumn.OptionsColumn.AllowEdit) return;

                        var id = _tablo.GetRowCellId(_idColumn);
                        var entity = (StokL)ShowListForms<StokListForm>
                            .ShowDialogListForm(KartTuru.Stok, id, _sadeceStoguOlanlar);
                        if (entity == null) return;
                        _tablo.SetFocusedRowCellValue(_idColumn, entity.Id);
                        _tablo.SetFocusedRowCellValue(_nameColumn, entity.StokAdi);
                        _navigator.Buttons.DoClick(_navigator.Buttons.EndEdit);
                        break;
                    }

                // ── Ödeme Türü ────────────────────────────────────────────────
                case "repositoryOdemeTuru":
                    {
                        if (!_nameColumn.OptionsColumn.AllowEdit) return;

                        var id = _tablo.GetRowCellId(_idColumn);
                        var entity = (OdemeTuruL)ShowListForms<OdemeTuruListForm>
                            .ShowDialogListForm(KartTuru.OdemeTuru, id);
                        if (entity == null) return;
                        _tablo.SetFocusedRowCellValue(_idColumn, entity.Id);
                        _tablo.SetFocusedRowCellValue(_nameColumn, entity.OdemeTuruAdi);
                        _navigator.Buttons.DoClick(_navigator.Buttons.EndEdit);
                        break;
                    }

                // ── Geri Ödeme Hesabı ─────────────────────────────────────────
                case "repositoryHesap":
                    {
                        // KasaListForm/BankaHesapListForm ikisi de mevcut, ancak
                        // GeriOdemeBilgileri'nin KasaId/BankaHesapId AYRI iki FK
                        // alanı olduğundan (_idColumn tek kolon varsayan bu sınıfın
                        // genel deseniyle uyuşmuyor) satır bazlı MakbuzHesapTuru'na
                        // göre hangi FK'ya yazılacağının seçilmesi gerekiyor.
                        // Şu an hiçbir grid kolonu "repositoryHesap" kullanmıyor —
                        // ileride GeriOdeme alt tablosu grid'e taşınırsa, satırın
                        // HesapTuru değerine göre Kasa/BankaHesap dalı seçilip ilgili
                        // FK kolonuna yazılacak şekilde tamamlanmalı.
                        break;
                    }
            }
        }

        #endregion
    }
}