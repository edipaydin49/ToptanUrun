// =============================================================================
// DOSYA   : SelectRowFunctions.cs
// KATMAN  : ToptanSatisTakip.UI.Yonetim / Functions
// AMAÇ    : Grid üzerinde çoklu satır seçimi yönetimi.
//           Seçim kolonu grid'e dinamik olarak eklenir — onay kutusu gösterir.
//
//           Özellikler:
//             - Kolon başlığındaki onay kutusu: Tümünü Seç / Seçimi Kaldır
//             - Satıra tıklama veya Space tuşu: tek satır seç/kaldır
//             - Seçili satırlar sarı ile vurgulanır
//             - GetSelectedRows() ile seçili BaseEntity listesi alınır
//
//           KULLANIM: BelgeSecimListForm gibi çoklu seçim gereken liste formlarında.
//           BaseListForm.RowSelect = new SelectRowFunctions(Tablo);
// =============================================================================

using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.Utils.Drawing;
using DevExpress.XtraEditors.Drawing;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraEditors.ViewInfo;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.UI.Yonetim.Functions
{
    /// <summary>
    /// Grid üzerinde onay kutusu sütunuyla çoklu satır seçimi sağlar.
    /// BelgeSecimListForm gibi birden fazla kayıt seçilmesi gereken formlarda kullanılır.
    /// </summary>
    public class SelectRowFunctions
    {
        #region Değişkenler

        private GridView _tablo;
        private GridColumn _column;      // Onay kutusu kolonu
        private RepositoryItemCheckEdit _checkEdit;   // Onay kutusu editör
        private readonly IList<BaseEntity> _selectedRow; // Seçili kayıtlar listesi

        #endregion

        #region Yapıcı Metot

        /// <summary>
        /// SelectRowFunctions oluşturur ve grid'e seçim kolonu ekler.
        /// Kullanım: RowSelect = new SelectRowFunctions(Tablo);
        /// </summary>
        /// <param name="tablo">Çoklu seçim eklenecek GridView</param>
        public SelectRowFunctions(GridView tablo)
        {
            _tablo = tablo;
            _selectedRow = new List<BaseEntity>();

            RemoveEvents(); // Önceki event'leri temizle
            AddEvents(tablo);
        }

        #endregion

        #region Event Yönetimi

        /// <summary>
        /// Grid'e seçim kolonu ve event'lerini ekler.
        /// </summary>
        private void AddEvents(GridView tablo)
        {
            if (tablo == null) return;

            _selectedRow.Clear();
            _tablo = tablo;

            // Onay kutusu repository item oluştur
            _checkEdit = (RepositoryItemCheckEdit)_tablo.GridControl
                .RepositoryItems.Add("CheckEdit");

            // Seçim kolonu oluştur ve yapılandır
            _column = tablo.Columns.Add();
            _column.OptionsColumn.AllowSort = DefaultBoolean.False;
            _column.Visible = true;
            _column.VisibleIndex = 0;    // En sol kolon
            _column.FieldName = "Secim";
            _column.OptionsColumn.ShowCaption = false;
            _column.OptionsColumn.AllowEdit = false;
            _column.OptionsColumn.AllowSize = false;
            _column.UnboundType = UnboundColumnType.Boolean;
            _column.Width = 35;
            _column.OptionsColumn.FixedWidth = true;
            _column.ColumnEdit = _checkEdit;
            _tablo.FocusedColumn = _column;

            // Event'leri bağla
            _tablo.Click += Tablo_Click;
            _tablo.CustomDrawColumnHeader += Tablo_CustomDrawColumnHeader;
            _tablo.CustomUnboundColumnData += Tablo_CustomUnboundColumnData;
            _tablo.KeyDown += Tablo_KeyDown;
            _tablo.RowStyle += Tablo_RowStyle;
        }

        /// <summary>
        /// Grid event'lerini ve seçim kolonunu temizler.
        /// </summary>
        private void RemoveEvents()
        {
            if (_tablo == null) return;

            _column?.Dispose();

            if (_checkEdit != null)
            {
                _tablo.GridControl.RepositoryItems.Remove(_checkEdit);
                _checkEdit.Dispose();
            }

            _tablo.Click -= Tablo_Click;
            _tablo.CustomDrawColumnHeader -= Tablo_CustomDrawColumnHeader;
            _tablo.CustomUnboundColumnData -= Tablo_CustomUnboundColumnData;
            _tablo.KeyDown -= Tablo_KeyDown;
            _tablo.RowStyle -= Tablo_RowStyle;
            _tablo = null;
        }

        #endregion

        #region Satır Seçim İşlemleri

        /// <summary>
        /// Grid görünümünü yeniler (seçim durumu değişince çağrılır).
        /// </summary>
        private void Update()
        {
            _tablo.BeginUpdate();
            _tablo.EndUpdate();
        }

        /// <summary>
        /// Belirtilen satırı seçer veya seçimini kaldırır.
        /// Zaten istenen durumda ise işlem yapmaz.
        /// </summary>
        private void SelectRow(int rowHandle, bool select)
        {
            if (IsRowSelected(rowHandle) == select) return;

            var row = _tablo.GetRow<BaseEntity>(rowHandle);

            if (select)
                _selectedRow.Add(row);
            else
                _selectedRow.Remove(row);

            Update();
        }

        /// <summary>
        /// Kolon başlığı onay kutusunu çizer.
        /// Tüm satırlar seçiliyse işaretli, değilse işaretsiz gösterilir.
        /// </summary>
        private void CheckBoxEkle(GraphicsCache cache, Rectangle r, bool check)
        {
            var info = (CheckEditViewInfo)_checkEdit.CreateViewInfo();
            var painter = (CheckEditPainter)_checkEdit.CreatePainter();

            if (info == null) return;

            info.EditValue = check;
            info.Bounds = r;
            info.CalcViewInfo(cache.Graphics);

            var arg = new ControlGraphicsInfoArgs(info, cache, r);
            painter?.Draw(arg);
        }

        #endregion

        #region Public Metodlar

        /// <summary>Seçili satır sayısını döndürür.</summary>
        public int SelectedRowCount() => _selectedRow.Count;

        /// <summary>Seçili satırların BaseEntity listesini döndürür.</summary>
        public IList<BaseEntity> GetSelectedRows() => _selectedRow;

        /// <summary>Seçili satırlar içindeki entity'nin indeksini döndürür.</summary>
        public int GetSelectedRowIndex(BaseEntity row) => _selectedRow.IndexOf(row);

        /// <summary>
        /// Belirtilen rowHandle'daki satırın seçili olup olmadığını döndürür.
        /// </summary>
        public bool IsRowSelected(int rowHandle)
        {
            var row = (BaseEntity)_tablo.GetRow(rowHandle);
            return GetSelectedRowIndex(row) > -1;
        }

        /// <summary>
        /// Tüm satırları seçer.
        /// Kolon başlığına tıklanınca çağrılır.
        /// </summary>
        public void SelectAll()
        {
            _selectedRow.Clear();

            for (int i = 0; i < _tablo.DataRowCount; i++)
                _selectedRow.Add(_tablo.GetRow<BaseEntity>(i));

            Update();
        }

        /// <summary>
        /// Tüm seçimleri kaldırır.
        /// Tümü seçiliyken kolon başlığına tıklanınca çağrılır.
        /// </summary>
        public void ClearSelection()
        {
            _selectedRow.Clear();
            Update();
        }

        /// <summary>
        /// Belirtilen satırın seçim durumunu tersine çevirir.
        /// Tıklama veya Space tuşunda çağrılır.
        /// </summary>
        public void RowSelection(int rowHandle)
        {
            if (!_tablo.IsDataRow(rowHandle)) return;
            SelectRow(rowHandle, !IsRowSelected(rowHandle));
        }

        /// <summary>
        /// Seçili satırları indeks ile döndürür.
        /// </summary>
        public BaseEntity GetSelectedRow(int index) => _selectedRow[index];

        #endregion

        #region Grid Event Handler'ları

        /// <summary>
        /// Grid üzerine tıklandığında:
        /// - Seçim kolonuna tıklanırsa: tek satır seç/kaldır
        /// - Kolon başlığına tıklanırsa: tümünü seç / tümünü kaldır
        /// - Başka satıra tıklanırsa: o satırı seç/kaldır
        /// </summary>
        private void Tablo_Click(object sender, EventArgs e)
        {
            var point = _tablo.GridControl.PointToClient(Control.MousePosition);
            var info = _tablo.CalcHitInfo(point);

            if (info.Column == _column)
            {
                if (info.InColumn)
                {
                    // Başlığa tıklandı — tümü seçiliyse kaldır, değilse tümünü seç
                    if (SelectedRowCount() == _tablo.DataRowCount)
                        ClearSelection();
                    else
                        SelectAll();
                }
                else if (info.InRowCell)
                {
                    RowSelection(info.RowHandle);
                }
            }
            else if (info.InRow)
            {
                RowSelection(info.RowHandle);
            }
        }

        /// <summary>
        /// Seçim kolonu başlığını özel çizer (checkbox görünümü).
        /// </summary>
        private void Tablo_CustomDrawColumnHeader(object sender, ColumnHeaderCustomDrawEventArgs e)
        {
            if (e.Column != _column) return;

            e.Info.InnerElements.Clear();
            e.Painter.DrawObject(e.Info);

            // Tüm satırlar seçiliyse işaretli checkbox çiz
            CheckBoxEkle(e.Cache, e.Bounds, SelectedRowCount() == _tablo.DataRowCount);

            // Standart çizimi engelle
            e.Handled = true;
        }

        /// <summary>
        /// Seçim kolonu değerini dinamik olarak sağlar (unbound kolon).
        /// </summary>
        private void Tablo_CustomUnboundColumnData(object sender, CustomColumnDataEventArgs e)
        {
            if (e.Column != _column) return;
            e.Value = IsRowSelected(_tablo.GetRowHandle(e.ListSourceRowIndex));
        }

        /// <summary>
        /// Space tuşunda satır seçimini toggle eder.
        /// </summary>
        private void Tablo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Space) return;
            RowSelection(_tablo.FocusedRowHandle);
        }

        /// <summary>
        /// Seçili satırların arka planını sistem vurgulama rengiyle boyar.
        /// </summary>
        private void Tablo_RowStyle(object sender, RowStyleEventArgs e)
        {
            if (!IsRowSelected(e.RowHandle)) return;

            // Seçili satır — sistem highlight rengiyle vurgula
            e.Appearance.BackColor = SystemColors.Highlight;
            e.Appearance.ForeColor = SystemColors.HighlightText;
        }

        #endregion
    }
}