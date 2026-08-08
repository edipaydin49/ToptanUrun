// =============================================================================
// DOSYA   : BaseTablo.cs
// KATMAN  : ToptanSatisTakip.UI.Win / UserControls / UserControl / Base
// AMAÇ    : Belge kalemleri / yetki matrisi gibi EditForm'a gömülü alt tablo
//           UserControl'lerinin türediği temel sınıf.
//           Referans proje (OgrenciTakip) BaseTablo sınıfı birebir baz alınmıştır.
//
//           Alt sınıflar override eder:
//             Listele()            → Grid DataSource'unu doldurur (zorunlu)
//             HareketEkle()        → Yeni satır ekleme (genelde bir seçim
//                                     popup'ı açıp seçilen kayıtları satır olarak ekler)
//             HareketSil()         → Satırı "silinecek" işaretler (varsayılan: Delete=true + RefleshDataSource)
//             RowCellAllowEdit()   → Seçili satıra göre kolon düzenlenebilirliğini ayarlar
//             Tablo_CellValueChanged → Hücre değişince hesaplama/işaretleme
//
//           Kullanım (EditForm tarafında):
//             protected override void TabloYukle()
//             {
//                 xxxTable.OwnerForm = this;
//                 xxxTable.Yukle();
//             }
//             protected override bool EntityInsert()
//                 => ((XxxBll)bll).Insert(currentEntity, ...) && xxxTable.Kaydet();
// =============================================================================

using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Linq;
using System.Windows.Forms;
using ToptanSatisTakip.Bll.Interfaces;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.Entities.Base;
using ToptanSatisTakip.Model.Entities.Base.Interfaces;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Interfaces;

namespace ToptanSatisTakip.UI.Win.UserControls.UserControl.Base
{
    /// <summary>
    /// Alt tablo (hareket/kalem) UserControl'lerinin temel sınıfı.
    /// Kendi Insert/Update/Delete akışını (Kaydet) ve satır ekle/sil
    /// navigasyonunu (InsUptNavigator) kendi içinde yönetir.
    /// </summary>
    public partial class BaseTablo : XtraUserControl
    {
        private bool _isLoaded;
        private bool _tabloSablonKayitEdilecek;

        protected internal GridView Tablo;
        protected internal bool TableValueChanged;
        protected internal BaseEditForm OwnerForm;
        protected BarItem[] ShowItems;
        protected BarItem[] HideItems;
        protected IBaseBll Bll;
        protected System.Collections.Generic.IList<long> ListeDisiTutulacakKayitlar;

        public BaseTablo()
        {
            InitializeComponent();
        }

        protected void EventsLoad()
        {
            foreach (BarItem button in barManager.Items)
                button.ItemClick += Button_ItemClick;

            foreach (DevExpress.XtraGrid.Columns.GridColumn column in Tablo.Columns)
            {
                if (column.ColumnEdit == null) continue;
                if (column.ColumnEdit.GetType() == typeof(RepositoryItemCheckEdit))
                    ((RepositoryItemCheckEdit)column.ColumnEdit).CheckedChanged += CheckEdit_CheckedChanged;
            }

            insUptNavigator.Navigator.ButtonClick += Navigator_ButtonClick;

            Tablo.CellValueChanged += Tablo_CellValueChanged;
            Tablo.MouseUp += Tablo_MouseUp;
            Tablo.GotFocus += Tablo_GotFocus;
            Tablo.LostFocus += Tablo_LostFocus;
            Tablo.KeyDown += Tablo_KeyDown;
            Tablo.FocusedColumnChanged += Tablo_FocusedColumnChanged;
            Tablo.ColumnPositionChanged += Tablo_SablonChanged;
            Tablo.ColumnWidthChanged += Tablo_SablonChanged;
            Tablo.EndSorting += Tablo_SablonChanged;
            Tablo.DoubleClick += Tablo_DoubleClick;
            Tablo.FocusedRowObjectChanged += Tablo_FocusedRowObjectChanged;
            Tablo.RowCountChanged += Tablo_RowCountChanged;
        }

        /// <summary>
        /// Alt tabloyu yükler. EditForm'un TabloYukle() override'ından çağrılır.
        /// </summary>
        protected internal void Yukle()
        {
            _isLoaded = true;
            TableValueChanged = false;
            OwnerForm.ButonEnabledDurumu();
            insUptNavigator.Navigator.NavigatableControl = Tablo.GridControl;
            SablonYukle();
            Listele();
            ButtonGizleGoster();
            Tablo_LostFocus(Tablo, EventArgs.Empty);
        }

        private void SablonKaydet()
        {
            if (_tabloSablonKayitEdilecek)
                Tablo.TabloSablonKaydet(Tablo.ViewCaption);
        }

        private void SablonYukle()
        {
            Tablo.TabloSablonYukle(Tablo.ViewCaption);
        }

        /// <summary>Grid DataSource'unu doldurur. Her alt sınıf zorunlu override eder.</summary>
        protected internal virtual void Listele() { }

        private void ButtonGizleGoster()
        {
            if (ShowItems != null) foreach (var x in ShowItems) x.Visibility = BarItemVisibility.Always;
            if (HideItems != null) foreach (var x in HideItems) x.Visibility = BarItemVisibility.Never;
        }

        /// <summary>Yeni satır ekleme — genelde bir seçim popup'ı açar.</summary>
        protected virtual void HareketEkle() { }

        /// <summary>Seçili satırı "silinecek" işaretler (soft-delete, gerçek silme Kaydet()'te olur).</summary>
        protected virtual void HareketSil()
        {
            if (Tablo.DataRowCount == 0) return;
            if (Messages.SilMesaj("İşlem Satırı") != DialogResult.Yes) return;

            Tablo.GetRow<IBaseHareketEntity>().Delete = true;
            Tablo.RefleshDataSource();
            ButtonEnabledDurumu(true);
        }

        protected void ButtonEnabledDurumu(bool durum)
        {
            TableValueChanged = durum;
            OwnerForm.ButonEnabledDurumu();
        }

        protected internal virtual bool HataliGiris() { return false; }
        protected virtual void OpenEntity() { }
        protected virtual void SutunGizleGoster() { }
        protected virtual void RowCellAllowEdit() { }
        protected virtual void IptalEt() { }
        protected virtual void IptalGeriAl() { }
        protected virtual void TumunuSec() { }
        protected virtual void TumSecimleriKaldir() { }
        protected virtual void BelgeHareketleri() { }

        /// <summary>
        /// Tablodaki Insert/Update/Delete işaretli satırları BLL üzerinden kaydeder.
        /// EditForm'un EntityInsert()/EntityUpdate() metodundan çağrılır.
        /// </summary>
        protected internal bool Kaydet()
        {
            insUptNavigator.Navigator.Buttons.DoClick(insUptNavigator.Navigator.Buttons.EndEdit);
            var source = Tablo.DataController.ListSource;

            var insert = source.Cast<IBaseHareketEntity>().Where(x => x.Insert && !x.Delete).Cast<BaseHareketEntity>().ToList();
            var update = source.Cast<IBaseHareketEntity>().Where(x => x.Update && !x.Delete).Cast<BaseHareketEntity>().ToList();
            var delete = source.Cast<IBaseHareketEntity>().Where(x => x.Delete && !x.Insert).Cast<BaseHareketEntity>().ToList();

            if (insert.Any() && !((IBaseHareketGenelBll)Bll).Insert(insert))
            {
                Messages.HataMesaji($"{Tablo.ViewCaption} tablosundaki hareketler eklenemedi.");
                return false;
            }
            if (update.Any() && !((IBaseHareketGenelBll)Bll).Update(update))
            {
                Messages.HataMesaji($"{Tablo.ViewCaption} tablosundaki hareketler güncellenemedi.");
                return false;
            }
            if (delete.Any() && !((IBaseHareketGenelBll)Bll).Delete(delete))
            {
                Messages.HataMesaji($"{Tablo.ViewCaption} tablosundaki hareketler silinemedi.");
                return false;
            }

            ButtonEnabledDurumu(false);
            return true;
        }

        private void Button_ItemClick(object sender, ItemClickEventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;

            if (e.Item == btnHareketEkle) HareketEkle();
            else if (e.Item == btnHareketSil) HareketSil();
            else if (e.Item == btnKartDuzenle) OpenEntity();
            else if (e.Item == btnIptalEt) IptalEt();
            else if (e.Item == btnIptalGeriAl) IptalGeriAl();
            else if (e.Item == btnBelgeHareketleri) BelgeHareketleri();
            else if (e.Item == btnTumunuSec) TumunuSec();
            else if (e.Item == btnTumSecimleriKaldir) TumSecimleriKaldir();

            Cursor.Current = DefaultCursor;
        }

        protected virtual void CheckEdit_CheckedChanged(object sender, EventArgs e) { }

        private void Navigator_ButtonClick(object sender, DevExpress.XtraEditors.NavigatorButtonClickEventArgs e)
        {
            // Append/Remove butonlarının varsayılan davranışı yerine HareketEkle/HareketSil çalışır.
            if (e.Button == insUptNavigator.Navigator.Buttons.Append)
                HareketEkle();
            else if (e.Button == insUptNavigator.Navigator.Buttons.Remove)
                HareketSil();

            if (e.Button == insUptNavigator.Navigator.Buttons.Append || e.Button == insUptNavigator.Navigator.Buttons.Remove)
                e.Handled = true;
        }

        protected virtual void Tablo_CellValueChanged(object sender, CellValueChangedEventArgs e)
        {
            if (!_isLoaded) return;

            var entity = Tablo.GetRow<IBaseHareketEntity>();
            if (!entity.Insert) entity.Update = true;

            ButtonEnabledDurumu(true);
        }

        protected virtual void Tablo_MouseUp(object sender, MouseEventArgs e)
        {
            if (popupMenu == null) return;
            if (e.Button != MouseButtons.Right) return;

            btnKartDuzenle.Enabled = Tablo.RowCount > 0;
            btnHareketSil.Enabled = Tablo.RowCount > 0;
            btnIptalEt.Enabled = Tablo.RowCount > 0;
            btnIptalGeriAl.Enabled = Tablo.RowCount > 0;
            e.SagMenuGoster(popupMenu);
        }

        private void Tablo_GotFocus(object sender, EventArgs e)
        {
            OwnerForm.statusBarKisaYol.Visibility = BarItemVisibility.Always;
            OwnerForm.statusBarKisaYolAciklama.Visibility = BarItemVisibility.Always;

            OwnerForm.statusBarAciklama.Caption = ((IStatusBarKisayol)sender).StatusBarAciklama;
            OwnerForm.statusBarKisaYolAciklama.Caption = ((IStatusBarKisayol)sender).StatusBarKisayolAciklama;
            OwnerForm.statusBarKisaYol.Caption = ((IStatusBarKisayol)sender).StatusBarKisayol;
        }

        private void Tablo_LostFocus(object sender, EventArgs e)
        {
            OwnerForm.statusBarKisaYol.Visibility = BarItemVisibility.Never;
            OwnerForm.statusBarKisaYolAciklama.Visibility = BarItemVisibility.Never;
        }

        private void Tablo_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    if (Tablo.IsEditorFocused)
                        insUptNavigator.Navigator.Buttons.DoClick(insUptNavigator.Navigator.Buttons.CancelEdit);
                    else
                        OwnerForm.Close();
                    break;
                case Keys.Tab:
                case Keys.Left:
                case Keys.Right:
                case Keys.Up:
                case Keys.Down:
                    insUptNavigator.Navigator.Buttons.DoClick(insUptNavigator.Navigator.Buttons.EndEdit);
                    break;
                case Keys.Insert when e.Shift:
                    HareketEkle();
                    break;
                case Keys.Delete when e.Modifiers == Keys.Shift:
                    HareketSil();
                    break;
                case Keys.F3:
                    OpenEntity();
                    break;
                case Keys.T when e.Control:
                    IptalEt();
                    break;
                case Keys.R when e.Control:
                    IptalGeriAl();
                    break;
                case Keys.F6:
                    BelgeHareketleri();
                    break;
            }
        }

        protected virtual void Tablo_FocusedColumnChanged(object sender, FocusedColumnChangedEventArgs e)
        {
            if (OwnerForm == null) return;
            OwnerForm.statusBarKisaYol.Visibility = BarItemVisibility.Never;
            OwnerForm.statusBarKisaYolAciklama.Visibility = BarItemVisibility.Never;

            if (!e.FocusedColumn.OptionsColumn.AllowEdit)
                Tablo_GotFocus(sender, EventArgs.Empty);
            else if (((IStatusBarKisayol)e.FocusedColumn).StatusBarKisayol != null)
            {
                OwnerForm.statusBarKisaYol.Visibility = BarItemVisibility.Always;
                OwnerForm.statusBarKisaYolAciklama.Visibility = BarItemVisibility.Always;

                OwnerForm.statusBarAciklama.Caption = ((IStatusBarKisayol)e.FocusedColumn).StatusBarAciklama;
                OwnerForm.statusBarKisaYolAciklama.Caption = ((IStatusBarKisayol)e.FocusedColumn).StatusBarKisayolAciklama;
                OwnerForm.statusBarKisaYol.Caption = ((IStatusBarKisayol)e.FocusedColumn).StatusBarKisayol;
            }
            else if (((IStatusBarKisayol)e.FocusedColumn).StatusBarAciklama != null)
                OwnerForm.statusBarAciklama.Caption = ((IStatusBarKisayol)e.FocusedColumn).StatusBarAciklama;
        }

        private void Tablo_SablonChanged(object sender, EventArgs e)
        {
            _tabloSablonKayitEdilecek = true;
            SablonKaydet();
        }

        private void Tablo_DoubleClick(object sender, EventArgs e) => OpenEntity();

        protected virtual void Tablo_FocusedRowObjectChanged(object sender, FocusedRowObjectChangedEventArgs e)
        {
            SutunGizleGoster();
            RowCellAllowEdit();
        }

        protected virtual void Tablo_RowCountChanged(object sender, EventArgs e) { }
    }
}
