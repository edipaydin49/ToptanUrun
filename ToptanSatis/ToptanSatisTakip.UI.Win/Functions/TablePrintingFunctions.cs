// =============================================================================
// DOSYA   : TablePrintingFunctions.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Functions
// AMAÇ    : Grid tablosunu yazıcıya gönderme veya önizleme işlemleri.
//           Rapor başlık alanında şube adı, tarih, sayfa numarası,
//           ve özel parametreler (P1, P2) gösterilir.
//
//           Desteklenen dokum sekilleri:
//             TabloBaskiOnizleme → RaporOnizleme formunda önizle
//             TabloYazdir        → Seçilen yazıcıya direkt gönder
//
//           Yazdırma yönü (Dikey / Yatay / Otomatik) desteklenir.
//           Otomatik modda kolon genişlikleri toplamına göre karar verilir.
//
//           KULLANIM: BaseListForm'daki Yazdır ribbon butonu.
//             TablePrintingFunctions.Yazdir(Tablo, "Cari Listesi", AnaForm.SubeAdi,
//               kayitSekli: aktifKartlariGoster ? "Aktif" : "Pasif");
// =============================================================================

using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraPrinting;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.RaporForms;

namespace ToptanSatisTakip.UI.Win.Functions
{
    /// <summary>
    /// Grid yazdırma ve önizleme işlemleri için statik yardımcı sınıf.
    /// Rapor başlığı, sayfa numarası, tarih ve özel parametreler desteklenir.
    /// </summary>
    public class TablePrintingFunctions
    {
        #region Değişkenler

        private static GridView _tablo;
        private static string _subeAdi;
        private static string _kayitSekli;
        private static string _kayitDurumu;
        private static string _iptalDurumu;
        private static string _p1Baslik;
        private static string _p1Value;
        private static string _p2Baslik;
        private static string _p2Value;
        private static PrintableComponentLink _link;
        private static PrintingSystem _ps;
        private static DokumParametleri _dp;

        #endregion

        #region Public API

        /// <summary>
        /// Grid tablosunu yazdırma veya önizleme için hazırlar.
        /// TabloDokumParametreleri formu açılarak kullanıcı yazdırma seçeneklerini belirler.
        /// </summary>
        /// <param name="tablo">Yazdırılacak GridView</param>
        /// <param name="raporBaslik">Rapor başlık metni (örn: "Cari Listesi")</param>
        /// <param name="subeAdi">Rapor başlığında gösterilecek şube adı</param>
        /// <param name="kayitSekli">Kayıt şekli (Aktif/Pasif/Tümü — null ise gösterilmez)</param>
        /// <param name="kayitDurum">Kayıt durumu bilgisi (null ise gösterilmez)</param>
        /// <param name="iptalDurumu">İptal durumu (null ise gösterilmez)</param>
        /// <param name="p1Baslik">Özel parametre 1 başlığı (null ise gösterilmez)</param>
        /// <param name="p1Value">Özel parametre 1 değeri</param>
        /// <param name="p2Baslik">Özel parametre 2 başlığı (null ise gösterilmez)</param>
        /// <param name="p2Value">Özel parametre 2 değeri</param>
        public static void Yazdir(
            GridView tablo,
            string raporBaslik,
            string subeAdi,
            string kayitSekli = null,
            string kayitDurum = null,
            string iptalDurumu = null,
            string p1Baslik = null,
            string p1Value = null,
            string p2Baslik = null,
            string p2Value = null)
        {
            ParametreleriAyarla(tablo, raporBaslik, subeAdi, kayitSekli, kayitDurum,
                iptalDurumu, p1Baslik, p1Value, p2Baslik, p2Value);

            // Kullanıcıdan yazdırma parametrelerini al
            using (var frm = new TabloDokumParametreleri(raporBaslik))
            {
                if (frm.ShowDialog() != DialogResult.OK) return;
                _dp = frm.Sonuc;
            }

            RaporDokumu();
        }

        /// <summary>
        /// Grid tablosunu, yazdırma parametreleri dialogunu atlayarak varsayılan
        /// ayarlarla doğrudan önizleme penceresinde açar. BaseListForm'daki
        /// Baskı Önizleme ribbon butonu tarafından kullanılır.
        /// </summary>
        public static void Onizle(
            GridView tablo,
            string raporBaslik,
            string subeAdi,
            string kayitSekli = null,
            string kayitDurum = null,
            string iptalDurumu = null,
            string p1Baslik = null,
            string p1Value = null,
            string p2Baslik = null,
            string p2Value = null)
        {
            ParametreleriAyarla(tablo, raporBaslik, subeAdi, kayitSekli, kayitDurum,
                iptalDurumu, p1Baslik, p1Value, p2Baslik, p2Value);

            _dp = new DokumParametleri
            {
                RaporBaslik = raporBaslik,
                BaslikEkle = EvetHayir.Evet,
                RaporuKagidaSigdir = RaporuKagidaSigdirmaTuru.SutunlariDaraltarakSigdir,
                YazdirmaYonu = YazdirmaYonu.Otomatik,
                YatayCizgileriGoster = EvetHayir.Evet,
                DikeyCizgileriGoster = EvetHayir.Evet,
                SutunBasliklariniGoster = EvetHayir.Evet,
                DokumSekli = DokumSekli.TabloBaskiOnizleme
            };

            RaporDokumu();
        }

        /// <summary>Yazdır/Önizle ortak başlangıç alanlarını ayarlar.</summary>
        private static void ParametreleriAyarla(
            GridView tablo, string raporBaslik, string subeAdi, string kayitSekli,
            string kayitDurum, string iptalDurumu, string p1Baslik, string p1Value,
            string p2Baslik, string p2Value)
        {
            _link = new PrintableComponentLink();
            _ps = new PrintingSystem();
            _tablo = tablo;
            _subeAdi = subeAdi;
            _kayitSekli = kayitSekli;
            _kayitDurumu = kayitDurum;
            _iptalDurumu = iptalDurumu;
            _p1Baslik = p1Baslik;
            _p1Value = p1Value;
            _p2Baslik = p2Baslik;
            _p2Value = p2Value;
        }

        #endregion

        #region Yazdırma İşlemleri

        /// <summary>
        /// Raporu hazırlayıp seçilen dokum şekline göre önizleme veya yazdırma yapar.
        /// </summary>
        private static void RaporDokumu()
        {
            BaslikEkle();
            RaporuKagidaSigdir();

            // Grid yazdırma seçenekleri
            _tablo.OptionsPrint.PrintHorzLines = _dp.YatayCizgileriGoster == EvetHayir.Evet;
            _tablo.OptionsPrint.PrintVertLines = _dp.DikeyCizgileriGoster == EvetHayir.Evet;
            _tablo.OptionsPrint.PrintHeader = _dp.SutunBasliklariniGoster == EvetHayir.Evet;
            _tablo.OptionsView.ShowViewCaption = false;

            // Yazdırma bileşeni
            _link.Component = _tablo.GridControl;
            _link.PaperKind = PaperKind.Letter;
            _link.Margins = new Margins(59, 59, 115, 48);

            _link.CreateMarginalHeaderArea += Link_CreateMarginalHeaderArea;
            _link.CreateDocument(_ps);

            switch (_dp.DokumSekli)
            {
                case DokumSekli.TabloBaskiOnizleme:
                    _link.ShowPreviewDialog();
                    break;

                case DokumSekli.TabloYazdir:
                    for (int i = 0; i < _dp.YazdirilacakAdet; i++)
                        _link.Print(_dp.YaziciAdi);
                    break;
            }

            _tablo.OptionsView.ShowViewCaption = true;
        }

        /// <summary>
        /// Sayfa kenar başlık alanını oluşturur.
        /// Şube, tarih, sayfa numarası ve özel parametreler yazılır.
        /// </summary>
        private static void Link_CreateMarginalHeaderArea(object sender, CreateAreaEventArgs e)
        {
            if (_dp.BaslikEkle == EvetHayir.Hayir) return;

            var boldFont = new Font("Tahoma", 7, FontStyle.Bold);
            var regularFont = new Font("Tahoma", 7, FontStyle.Regular);

            // Sayfa numarası (sağ üst)
            var sayfaBrick = new PageInfoBrick(BorderSide.None, 0,
                Color.Transparent, Color.Transparent, Color.Black)
            {
                Font = regularFont,
                PageInfo = PageInfo.NumberOfTotal,
                Format = "Sayfa : {0} / {1}",
                Alignment = BrickAlignment.Far,
                AutoWidth = true
            };
            _ps.Graph.DrawBrick(sayfaBrick, new System.Drawing.RectangleF(200, 25, 40, 15));

            // Tarih (sol)
            var tarihBrick = new PageInfoBrick(BorderSide.None, 0,
                Color.Transparent, Color.Transparent, Color.Black)
            {
                Font = regularFont,
                PageInfo = PageInfo.DateTime,
                Format = "Tarih : {0:dd.MM.yyyy}",
                Alignment = BrickAlignment.Far,
                AutoWidth = true
            };
            _ps.Graph.DrawBrick(tarihBrick, new System.Drawing.RectangleF(0, 40, 50, 15));

            // Şube başlık
            _ps.Graph.DrawBrick(
                new TextBrick(BorderSide.None, 0, Color.Transparent, Color.Transparent, Color.Black)
                { Font = boldFont, Text = "Şube :" },
                new System.Drawing.RectangleF(0, 25, 40, 15));

            // Şube değer
            _ps.Graph.DrawBrick(
                new TextBrick(BorderSide.None, 0, Color.Transparent, Color.Transparent, Color.Black)
                { Font = regularFont, Text = $": {_subeAdi}" },
                new System.Drawing.RectangleF(55, 25, 500, 15));

            // Kayıt şekli (varsa)
            if (_kayitSekli != null)
            {
                _ps.Graph.DrawBrick(
                    new TextBrick(BorderSide.None, 0, Color.Transparent, Color.Transparent, Color.Black)
                    { Font = boldFont, Text = "Kayıt Şekli :" },
                    new System.Drawing.RectangleF(0, 55, 55, 15));

                _ps.Graph.DrawBrick(
                    new TextBrick(BorderSide.None, 0, Color.Transparent, Color.Transparent, Color.Black)
                    { Font = regularFont, Text = $": {_kayitSekli}" },
                    new System.Drawing.RectangleF(55, 55, 250, 15));
            }

            // Kayıt durumu (varsa)
            if (_kayitDurumu != null)
            {
                _ps.Graph.DrawBrick(
                    new TextBrick(BorderSide.None, 0, Color.Transparent, Color.Transparent, Color.Black)
                    { Font = boldFont, Text = "Kayıt Durumu :" },
                    new System.Drawing.RectangleF(250, 40, 70, 15));

                _ps.Graph.DrawBrick(
                    new TextBrick(BorderSide.None, 0, Color.Transparent, Color.Transparent, Color.Black)
                    { Font = regularFont, Text = $": {_kayitDurumu}" },
                    new System.Drawing.RectangleF(340, 40, 150, 15));
            }

            // İptal durumu (varsa)
            if (_iptalDurumu != null)
            {
                _ps.Graph.DrawBrick(
                    new TextBrick(BorderSide.None, 0, Color.Transparent, Color.Transparent, Color.Black)
                    { Font = boldFont, Text = "İptal Durumu :" },
                    new System.Drawing.RectangleF(250, 55, 70, 15));

                _ps.Graph.DrawBrick(
                    new TextBrick(BorderSide.None, 0, Color.Transparent, Color.Transparent, Color.Black)
                    { Font = regularFont, Text = $": {_iptalDurumu}" },
                    new System.Drawing.RectangleF(340, 55, 150, 15));
            }

            // Özel parametre 1 (varsa)
            if (_p1Baslik != null)
            {
                _ps.Graph.DrawBrick(
                    new TextBrick(BorderSide.None, 0, Color.Transparent, Color.Transparent, Color.Black)
                    { Font = boldFont, Text = _p1Baslik },
                    new System.Drawing.RectangleF(500, 40, 67, 15));

                _ps.Graph.DrawBrick(
                    new TextBrick(BorderSide.None, 0, Color.Transparent, Color.Transparent, Color.Black)
                    { Font = regularFont, Text = $": {_p1Value}" },
                    new System.Drawing.RectangleF(567, 40, 150, 15));
            }

            // Özel parametre 2 (varsa)
            if (_p2Baslik != null)
            {
                _ps.Graph.DrawBrick(
                    new TextBrick(BorderSide.None, 0, Color.Transparent, Color.Transparent, Color.Black)
                    { Font = boldFont, Text = _p2Baslik },
                    new System.Drawing.RectangleF(250, 55, 90, 15));

                _ps.Graph.DrawBrick(
                    new TextBrick(BorderSide.None, 0, Color.Transparent, Color.Transparent, Color.Black)
                    { Font = regularFont, Text = $": {_p2Value}" },
                    new System.Drawing.RectangleF(340, 55, 150, 15));
            }
        }

        /// <summary>
        /// Kağıda sığdırma moduna göre grid ve yazdırma sistemi ayarlarını yapar.
        /// </summary>
        private static void RaporuKagidaSigdir()
        {
            YazdirmaYonuAyarla();

            switch (_dp.RaporuKagidaSigdir)
            {
                case RaporuKagidaSigdirmaTuru.SutunlariDaraltarakSigdir:
                    _tablo.OptionsPrint.AutoWidth = true;
                    break;

                case RaporuKagidaSigdirmaTuru.YaziBoyutunuKuculterekSigdir:
                    _tablo.OptionsPrint.AutoWidth = false;
                    _ps.Document.AutoFitToPagesWidth = 1;
                    break;

                default:
                    _tablo.OptionsPrint.AutoWidth = false;
                    _ps.Document.ScaleFactor = 1.0f;
                    break;
            }
        }

        /// <summary>
        /// Yazdırma yönünü (Dikey/Yatay/Otomatik) ayarlar.
        /// Otomatik modda kolon genişlikleri toplamı 703px'i geçiyorsa Yatay seçilir.
        /// </summary>
        private static void YazdirmaYonuAyarla()
        {
            switch (_dp.YazdirmaYonu)
            {
                case YazdirmaYonu.Dikey:
                    _link.Landscape = false;
                    break;

                case YazdirmaYonu.Yatay:
                    _link.Landscape = true;
                    break;

                case YazdirmaYonu.Otomatik:
                    _link.Landscape = OtomatikYazdirmaYonu();
                    break;
            }
        }

        /// <summary>
        /// Görünür kolon genişlikleri toplamına göre yatay/dikey karar verir.
        /// 703px üzeri → Yatay, altı → Dikey.
        /// </summary>
        private static bool OtomatikYazdirmaYonu()
        {
            const int sayfaGenisligi = 703;
            var toplamGenislik = 0;

            for (int i = 0; i < _tablo.Columns.Count; i++)
                if (_tablo.Columns[i].Visible)
                    toplamGenislik += _tablo.Columns[i].Width;

            return toplamGenislik > sayfaGenisligi;
        }

        /// <summary>
        /// Sayfa başlığını ekler veya kaldırır.
        /// _dp.BaslikEkle = Hayır ise başlık eklenmez.
        /// </summary>
        private static void BaslikEkle()
        {
            if (_dp.BaslikEkle != EvetHayir.Hayir) return;

            var headerArea = new PageHeaderArea();
            headerArea.Content.AddRange(new[] { "", _dp.RaporBaslik, "" });
            headerArea.Font = new Font("Arial Narrow", 10f, FontStyle.Bold);
            headerArea.LineAlignment = BrickAlignment.Far;
            _link.PageHeaderFooter = new PageHeaderFooter(headerArea, null);
        }

        #endregion
    }
}