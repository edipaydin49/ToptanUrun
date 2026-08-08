// =============================================================================
// DOSYA   : FileFunctions.cs
// KATMAN  : ToptanSatisTakip.UI.Yonetim / Functions
// AMAÇ    : Form ve grid şablon yönetimi ile dosya dışa aktarım fonksiyonları.
//
//           Form Şablon İşlemleri:
//             FormSablonKaydet  — Form konum ve boyutunu XML'e kaydeder
//             FormSablonYukle   — Kaydedilen konumu forma uygular
//
//           Tablo Şablon İşlemleri:
//             TabloSablonKaydet — Grid kolon genişliklerini ve sırasını XML'e kaydeder
//             TabloSablonYukle  — Kaydedilen grid düzenini geri yükler
//
//           Dışa Aktarım:
//             TabloDisariAktar  — Grid verilerini Excel, PDF, Word, CSV, Txt'e aktarır
//
//           Şablon dosyaları: [Uygulama klasörü]\Sablon Dosyalari\ altında saklanır.
//           Geçici dosyalar:  [Uygulama klasörü]\Temp\ altında oluşturulur.
// =============================================================================

using DevExpress.Export;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraPrinting;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using System.Xml;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Message;

namespace ToptanSatisTakip.UI.Yonetim.Functions
{
    /// <summary>
    /// Form ve grid şablon yönetimi ile dosya dışa aktarım yardımcı sınıfı.
    /// Tüm metodlar extension method veya static metot olarak tasarlanmıştır.
    /// </summary>
    public static class FileFunctions
    {
        #region Form Şablon İşlemleri

        /// <summary>
        /// Formun konum ve boyutunu XML şablon dosyasına kaydeder.
        /// BaseListForm ve BaseEditForm, LocationChanged/SizeChanged eventlerinde çağırır.
        /// Şablon dosyası: [StartupPath]\Sablon Dosyalari\{sablonAdi}_location.xml
        /// Maximized durumda Width ve Height -1 olarak kaydedilir.
        /// </summary>
        /// <param name="sablonAdi">Form sınıf adı — şablon dosya adı olarak kullanılır</param>
        public static void FormSablonKaydet(
            this string sablonAdi,
            int left, int top, int width, int height,
            FormWindowState windowState)
        {
            try
            {
                var klasor = Application.StartupPath + @"\Sablon Dosyalari";
                if (!Directory.Exists(klasor))
                    Directory.CreateDirectory(klasor);

                // XML dosyasını girintili (okunabilir) formatla oluştur
                var settings = new XmlWriterSettings { Indent = true };
                var dosyaYolu = $@"{klasor}\{sablonAdi}_location.xml";

                var writer = XmlWriter.Create(dosyaYolu, settings);
                writer.WriteStartDocument();
                writer.WriteStartElement("Tablo");

                // Form konumu
                writer.WriteStartElement("Location");
                writer.WriteAttributeString("Left", left.ToString());
                writer.WriteAttributeString("Top", top.ToString());
                writer.WriteEndElement();

                // Form boyutu — maximized ise -1 yaz
                writer.WriteStartElement("FormSize");
                if (windowState == FormWindowState.Maximized)
                {
                    writer.WriteAttributeString("Width", "-1");
                    writer.WriteAttributeString("Height", "-1");
                }
                else
                {
                    writer.WriteAttributeString("Width", width.ToString());
                    writer.WriteAttributeString("Height", height.ToString());
                }
                writer.WriteEndElement();

                writer.WriteEndElement();
                writer.WriteEndDocument();
                writer.Flush();
                writer.Close();
            }
            catch (Exception ex)
            {
                Messages.HataMesaji(ex.Message);
            }
        }

        /// <summary>
        /// Kaydedilen form konum ve boyutunu forma uygular.
        /// BaseListForm ve BaseEditForm, Form_Load eventinde çağırır.
        /// Şablon dosyası yoksa formu dokunmadan bırakır.
        /// </summary>
        /// <param name="sablonAdi">Form sınıf adı — okunacak şablon dosya adı</param>
        /// <param name="frm">Konum uygulanacak form</param>
        public static void FormSablonYukle(this string sablonAdi, XtraForm frm)
        {
            var liste = new List<string>();

            try
            {
                var dosyaYolu = $@"{Application.StartupPath}\Sablon Dosyalari\{sablonAdi}_location.xml";

                if (!File.Exists(dosyaYolu)) return;

                var reader = XmlReader.Create(dosyaYolu);

                while (reader.Read())
                {
                    if (reader.NodeType == XmlNodeType.Element && reader.Name == "Location")
                    {
                        // Left ve Top değerlerini oku
                        liste.Add(reader.GetAttribute(0)); // Left
                        liste.Add(reader.GetAttribute(1)); // Top
                    }
                    else if (reader.NodeType == XmlNodeType.Element && reader.Name == "FormSize")
                    {
                        // Width ve Height değerlerini oku
                        liste.Add(reader.GetAttribute(0)); // Width
                        liste.Add(reader.GetAttribute(1)); // Height
                    }
                }

                reader.Close();
                reader.Dispose();
            }
            catch (Exception ex)
            {
                Messages.HataMesaji(ex.Message);
            }

            if (liste.Count <= 0) return;

            // Konum uygula
            frm.Location = new System.Drawing.Point(
                int.Parse(liste[0]),
                int.Parse(liste[1]));

            // Boyut uygula — -1 ise maksimize et
            if (liste[2] == "-1" && liste[3] == "-1")
                frm.WindowState = FormWindowState.Maximized;
            else
                frm.Size = new System.Drawing.Size(
                    int.Parse(liste[2]),
                    int.Parse(liste[3]));
        }

        #endregion

        #region Tablo Şablon İşlemleri

        /// <summary>
        /// Grid kolon genişliklerini, sırasını ve görünürlüğünü XML'e kaydeder.
        /// BaseListForm'da kullanıcı kolon düzenini değiştirince otomatik çağrılır.
        /// Kaydetmeden önce filtreleri temizler — filtreli halde kaydedilmesini önler.
        /// Şablon dosyası: [StartupPath]\Sablon Dosyalari\{sablonAdi}.xml
        /// </summary>
        /// <param name="tablo">Düzeni kaydedilecek GridView</param>
        /// <param name="sablonAdi">Şablon dosya adı (form sınıf adı kullanılır)</param>
        public static void TabloSablonKaydet(this GridView tablo, string sablonAdi)
        {
            try
            {
                // Filtreli halde kayıt istemiyoruz — önce temizle
                tablo.ClearColumnsFilter();

                var klasor = Application.StartupPath + @"\Sablon Dosyalari";
                if (!Directory.Exists(klasor))
                    Directory.CreateDirectory(klasor);

                // DevExpress grid düzenini XML olarak kaydet
                tablo.SaveLayoutToXml($@"{klasor}\{sablonAdi}.xml");
            }
            catch (Exception ex)
            {
                Messages.HataMesaji(ex.Message);
            }
        }

        /// <summary>
        /// Daha önce kaydedilen grid düzenini yükler.
        /// BaseListForm'da form yüklenirken çağrılır.
        /// Şablon dosyası yoksa grid varsayılan düzeninde kalır.
        /// </summary>
        /// <param name="tablo">Düzeni yüklenecek GridView</param>
        /// <param name="sablonAdi">Okunacak şablon dosya adı</param>
        public static void TabloSablonYukle(this GridView tablo, string sablonAdi)
        {
            try
            {
                var dosyaYolu = $@"{Application.StartupPath}\Sablon Dosyalari\{sablonAdi}.xml";

                if (!File.Exists(dosyaYolu)) return;

                // DevExpress grid düzenini XML'den geri yükle
                tablo.RestoreLayoutFromXml(dosyaYolu);
            }
            catch (Exception ex)
            {
                Messages.HataMesaji(ex.Message);
            }
        }

        #endregion

        #region Dışa Aktarım

        /// <summary>
        /// Grid verilerini çeşitli dosya formatlarına aktarır.
        /// Desteklenen formatlar: Excel (XLSX), Excel Formatlı, CSV, Word (RTF), PDF, Txt.
        /// Aktarılan dosya geçici klasörde oluşturulur ve otomatik açılır.
        /// Kullanım: tablo.TabloDisariAktar(DosyaTuru.ExcelStandart, "Excel", "Stok Listesi");
        /// </summary>
        /// <param name="tablo">Dışa aktarılacak GridView</param>
        /// <param name="dosyaTuru">Çıktı dosya formatı</param>
        /// <param name="dosyaFormati">Kullanıcıya gösterilecek format adı (onay mesajında)</param>
        /// <param name="excelSayfaAdi">Excel sayfası adı (sadece Excel formatları için)</param>
        public static void TabloDisariAktar(
            this GridView tablo,
            DosyaTuru dosyaTuru,
            string dosyaFormati,
            string excelSayfaAdi = null)
        {
            if (Messages.TabloExportMesaji(dosyaFormati) != DialogResult.Yes) return;

            // Geçici klasör oluştur
            var tempKlasor = Application.StartupPath + @"\Temp";
            if (!Directory.Exists(tempKlasor))
                Directory.CreateDirectory(tempKlasor);

            // Benzersiz dosya adı
            var dosyaAdi = Guid.NewGuid().ToString();
            var dosyaYolu = $@"{tempKlasor}\{dosyaAdi}";

            switch (dosyaTuru)
            {
                case DosyaTuru.ExcelStandart:
                    {
                        // Standart Excel — hücre formatları korunmaz, veri olarak aktarılır
                        var opt = new XlsxExportOptionsEx
                        {
                            ExportType = ExportType.Default,
                            SheetName = excelSayfaAdi,
                            TextExportMode = TextExportMode.Text
                        };
                        dosyaYolu += ".xlsx";
                        tablo.ExportToXlsx(dosyaYolu, opt);
                        break;
                    }

                case DosyaTuru.ExcelFormatli:
                    {
                        // Formatlı Excel — grid görünümü (renkler, yazı tipleri) korunur
                        var opt = new XlsxExportOptionsEx
                        {
                            ExportType = ExportType.WYSIWYG,
                            SheetName = excelSayfaAdi,
                            TextExportMode = TextExportMode.Text
                        };
                        dosyaYolu += ".xlsx";
                        tablo.ExportToXlsx(dosyaYolu, opt);
                        break;
                    }

                case DosyaTuru.ExcelFormatsiz:
                    {
                        // CSV — virgülle ayrılmış, format yok
                        var opt = new CsvExportOptionsEx
                        {
                            ExportType = ExportType.WYSIWYG,
                            TextExportMode = TextExportMode.Text
                        };
                        dosyaYolu += ".csv";
                        tablo.ExportToCsv(dosyaYolu, opt);
                        break;
                    }

                case DosyaTuru.WordDosyasi:
                    {
                        // RTF formatında Word belgesi
                        dosyaYolu += ".rtf";
                        tablo.ExportToRtf(dosyaYolu);
                        break;
                    }

                case DosyaTuru.PdfDosyasi:
                    {
                        // PDF belgesi
                        dosyaYolu += ".pdf";
                        tablo.ExportToPdf(dosyaYolu);
                        break;
                    }

                case DosyaTuru.TxtDosyasi:
                    {
                        // Düz metin dosyası
                        var opt = new TextExportOptions
                        {
                            TextExportMode = TextExportMode.Text
                        };
                        dosyaYolu += ".txt";
                        tablo.ExportToText(dosyaYolu, opt);
                        break;
                    }
            }

            // Oluşturulan dosyayı kontrol et ve aç
            if (!File.Exists(dosyaYolu))
            {
                Messages.HataMesaji("Tablo Verileri Dosyaya Aktarılamadı.");
                return;
            }

            // Varsayılan uygulamada aç (Excel, Adobe Reader vb.)
            Process.Start(dosyaYolu);
        }

        #endregion
    }
}