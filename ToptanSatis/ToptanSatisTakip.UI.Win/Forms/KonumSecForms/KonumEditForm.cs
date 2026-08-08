// =============================================================================
// DOSYA   : KonumEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / KonumSecForms
// AMAÇ    : Harita üzerinden (İl/İlçe/Mahalle/Sokak arayarak veya doğrudan
//           tıklayarak) Enlem/Boylam seçtiren PİLOT bir yardımcı dialog.
//           BaseEditForm'dan türer — Designer (KonumEditForm.Designer.cs)
//           DevExpress form tasarımcısıyla oluşturuldu; ribbon'un standart
//           Kaydet/Çıkış butonları burada "konumu onayla / vazgeç" anlamında
//           yeniden kullanılıyor.
//
// ÖNEMLİ (BaseEditForm entegrasyonu): Bu form GERÇEK bir entity kaydetmiyor —
// bll/oldEntity/currentEntity normal EditForm'lardaki gibi kullanılmıyor.
//   - oldEntity/currentEntity, sadece BaseEditForm'un dahili
//     ButonEnabledDurumu() → VeriDegisimYeriGetir() çağrısının (currentEntity
//     null ise NullReferenceException fırlatır) PATLAMAMASI için boş bir
//     BaseEntity ile dolduruluyor — gerçek bir veri taşımıyor.
//   - EntityInsert() override edilerek gerçek DB kaydı yerine "konum seçildi
//     mi" kontrolü + SecilenEnlem/SecilenBoylam ataması + DialogResult.OK
//     yapılıyor. Bu sayede btnKaydet → Kaydet() → (Evet/Hayır/İptal onayı) →
//     EntityInsert() akışı sorunsuz çalışıyor, base'in varsayılan
//     ((IBaseGenelBll)bll).Insert(...) çağrısına hiç ulaşılmıyor (bll zaten
//     null).
//   - btnCikis ayrıca ele alınmıyor — base.Button_ItemClick() zaten Close()
//     çağırıyor, DialogResult atanmadığından ShowDialog() Cancel döner.
//   - btnYeni/btnGeriAl/btnSil HideItems ile gizleniyor; btnSil yine de bir
//     kısayolla (Ctrl+Del) tetiklenirse diye EntityDelete() de no-op yapıldı.
//
// BAĞIMLILIK (ÖNEMLİ — ÇALIŞTIRMADAN ÖNCE OKUYUN):
//   1. Bu form Microsoft.Web.WebView2.WinForms.WebView2 kontrolünü kullanır.
//      NuGet paketi elle kurulmalı: Visual Studio'da Package Manager
//      Console'da (Default Project: ToptanSatisTakip.UI.Win)
//        Install-Package Microsoft.Web.WebView2
//      çalıştırılmadan proje DERLENMEZ.
//   2. Çalıştığı makinede "WebView2 Runtime" kurulu olmalı.
//   3. İNTERNET BAĞLANTISI GEREKTİRİR — harita karoları (OpenStreetMap) ve
//      adres arama (Nominatim) internetten çekiliyor.
//   4. Ribbon'daki "Haritada Bul" butonunun ikonu (geopointmap_32x32),
//      Designer.cs'in bu haliyle Visual Studio'da DevExpress görsel
//      tasarımcısıyla eklendiğinden Properties/Resources.resx içinde zaten
//      mevcut olmalı — bu depo kopyasında doğrulanamadı, derleme hatası
//      alırsanız (Resources sınıfında geopointmap_32x32 bulunamadı) ikonu
//      Görsel Kütüphane'den tekrar seçmeniz gerekebilir.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraBars;
using Microsoft.Web.WebView2.Core;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities.Base;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Forms.IlceForms;
using ToptanSatisTakip.UI.Win.Forms.IlForms;
using ToptanSatisTakip.UI.Win.Show;
using ToptanSatisTakip.UI.Win.UserControls.Controls;

namespace ToptanSatisTakip.UI.Win.Forms.KonumSecForms
{
    public partial class KonumEditForm : BaseEditForm
    {
        /// <summary>Kullanıcının "Kaydet" ile onayladığı enlem — vazgeçilirse null kalır.</summary>
        public double? SecilenEnlem { get; private set; }

        /// <summary>Kullanıcının "Kaydet" ile onayladığı boylam — vazgeçilirse null kalır.</summary>
        public double? SecilenBoylam { get; private set; }

        private double? _haritadanGelenEnlem;
        private double? _haritadanGelenBoylam;
        private bool _webViewHazir;

        /// <summary>
        /// mevcutEnlem/mevcutBoylam doluysa harita o konumda açılır (kart
        /// güncellemede önceden seçilmiş konumu göstermek için).
        /// </summary>
        public KonumEditForm(double? mevcutEnlem, double? mevcutBoylam)
        {
            InitializeComponent();
            dataLayoutControl = myDataLayoutControl1;
            Text = "Konum Seç";

            // bkz. dosya başı yorumu — gerçek bir entity yok, VeriDegisimYeriGetir()
            // içindeki currentEntity.GetType() çağrısının null'da patlamaması için
            // boş (ama non-null) bir BaseEntity ile dolduruluyor.
            oldEntity = currentEntity = new BaseEntity();
            BaseIslemTuru = IslemTuru.EntityInsert;

            HideItems = new BarItem[] { btnYeni, btnGeriAl, btnSil };

            _haritadanGelenEnlem = mevcutEnlem;
            _haritadanGelenBoylam = mevcutBoylam;

            Load += KonumEditForm_Load;

            EventsLoad();
        }

        protected override void Button_ItemClick(object sender, ItemClickEventArgs e)
        {
            base.Button_ItemClick(sender, e); // btnKaydet → Kaydet() → EntityInsert(); btnCikis → Close()
            if (e.Item == btnHaritadaBul) BtnHaritadaBulTiklandi();
        }

        /// <summary>
        /// Gerçek bir entity kaydetmek yerine: konum seçilmiş mi kontrol eder,
        /// seçilmişse SecilenEnlem/SecilenBoylam'ı doldurur ve DialogResult.OK
        /// atar — base.Kaydet() bu true dönünce formu otomatik kapatır
        /// (kayitSonrasiFormuKapat varsayılan true).
        /// </summary>
        protected override bool EntityInsert()
        {
            if (!_haritadanGelenEnlem.HasValue || !_haritadanGelenBoylam.HasValue)
            {
                MessageBox.Show("Lütfen haritadan bir konum seçiniz (tıklayarak işaretleyin).",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            SecilenEnlem = _haritadanGelenEnlem;
            SecilenBoylam = _haritadanGelenBoylam;
            DialogResult = DialogResult.OK;
            return true;
        }

        /// <summary>Bu form silinebilir bir kayıt tutmuyor — btnSil gizli olsa da kısayolla tetiklenirse diye no-op.</summary>
        protected override void EntityDelete() { }

        // ── Harita yükleme ───────────────────────────────────────────────────────

        private async void KonumEditForm_Load(object sender, EventArgs e)
        {
            try
            {
                await webView.EnsureCoreWebView2Async();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Harita bileşeni başlatılamadı. WebView2 Runtime kurulu olmayabilir " +
                    "veya internet bağlantısı yok olabilir.\n\nDetay: " + ex.Message,
                    "Harita Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            webView.CoreWebView2.WebMessageReceived += WebView_WebMessageReceived;
            webView.CoreWebView2.NavigateToString(HaritaHtmlOlustur());
            webView.CoreWebView2.NavigationCompleted += async (s, args) =>
            {
                _webViewHazir = true;
                if (_haritadanGelenEnlem.HasValue && _haritadanGelenBoylam.HasValue)
                {
                    await KonumaGit(_haritadanGelenEnlem.Value, _haritadanGelenBoylam.Value, 15);
                }
            };
        }

        /// <summary>
        /// Leaflet.js (OpenStreetMap karoları) ile basit, tıklanabilir bir
        /// harita HTML'i üretir. Marker'a tıklanınca/sürüklenince seçilen
        /// enlem/boylam window.chrome.webview.postMessage ile .NET tarafına
        /// (WebView_WebMessageReceived) gönderilir.
        /// </summary>
        private static string HaritaHtmlOlustur()
        {
            return @"<!DOCTYPE html>
<html><head><meta charset='utf-8' />
<link rel='stylesheet' href='https://unpkg.com/leaflet@1.9.4/dist/leaflet.css' />
<script src='https://unpkg.com/leaflet@1.9.4/dist/leaflet.js'></script>
<style>html,body,#map{height:100%;margin:0;padding:0;}</style>
</head><body>
<div id='map'></div>
<script>
var map = L.map('map');
// Konum henüz seçilmediğinde (marker yok) Türkiye'yi bütünüyle kapsayan
// geniş açılı bir başlangıç görünümü — sabit bir zoom yerine sınır
// kutusuna oturtularak (fitBounds) her ekran boyutunda tutarlı görünür.
map.fitBounds([[35.8, 25.5], [42.2, 44.8]]);
L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
  maxZoom: 19,
  attribution: '&copy; OpenStreetMap katkida bulunanlar'
}).addTo(map);

var marker = null;

function mesajGonder(lat, lng) {
  window.chrome.webview.postMessage(JSON.stringify({ lat: lat, lng: lng }));
}

function markerKoy(lat, lng) {
  if (marker) map.removeLayer(marker);
  marker = L.marker([lat, lng], { draggable: true }).addTo(map);
  marker.on('dragend', function() {
    var p = marker.getLatLng();
    mesajGonder(p.lat, p.lng);
  });
  mesajGonder(lat, lng);
}

map.on('click', function(e) {
  markerKoy(e.latlng.lat, e.latlng.lng);
});

function konumaGit(lat, lng, zoom) {
  map.setView([lat, lng], zoom || 15);
  markerKoy(lat, lng);
}
</script>
</body></html>";
        }

        /// <summary>
        /// window.chrome.webview.postMessage'ın gönderdiği {"lat":39.1,"lng":35.2}
        /// biçimindeki basit JSON'u ayrıştırır. Tam bir JSON serileştiriciye
        /// (JavaScriptSerializer/System.Web.Extensions) gerek duymadan, sadece
        /// bu sabit iki alanlı formatı hedefleyen bir regex kullanılıyor —
        /// System.Web.Extensions bazı ortamlarda çözülemiyor (bkz. önceki
        /// derleme hatası düzeltmesi), bu yüzden dış bağımlılık kaldırıldı.
        /// </summary>
        private static readonly Regex LatLngMesajRegex = new Regex(
            @"""lat""\s*:\s*(?<lat>-?\d+(\.\d+)?).*?""lng""\s*:\s*(?<lng>-?\d+(\.\d+)?)",
            RegexOptions.Singleline);

        private void WebView_WebMessageReceived(object sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            try
            {
                var json = e.TryGetWebMessageAsString();
                var eslesme = LatLngMesajRegex.Match(json);
                if (!eslesme.Success) return;

                _haritadanGelenEnlem = double.Parse(eslesme.Groups["lat"].Value, CultureInfo.InvariantCulture);
                _haritadanGelenBoylam = double.Parse(eslesme.Groups["lng"].Value, CultureInfo.InvariantCulture);

                Text = string.Format(CultureInfo.InvariantCulture,
                    "Konum Seç — Seçili: {0:0.000000}, {1:0.000000}",
                    _haritadanGelenEnlem.Value, _haritadanGelenBoylam.Value);
            }
            catch
            {
                // Harita tarafından beklenmeyen bir mesaj gelirse sessizce yok say —
                // kullanıcının seçim akışını bir JS hatası yüzünden kesmeye değmez.
            }
        }

        private async Task KonumaGit(double enlem, double boylam, int zoom)
        {
            if (!_webViewHazir) return;
            var script = string.Format(
                CultureInfo.InvariantCulture,
                "konumaGit({0}, {1}, {2});", enlem, boylam, zoom);
            await webView.CoreWebView2.ExecuteScriptAsync(script);
        }

        // ── İl / İlçe seçimi (BaseEditForm.SecimYap dispatch — MyButtonEdit'e ────
        //    tıklanınca BindControlEvents zaten otomatik çağırıyor) ──────────────

        protected override void SecimYap(object sender)
        {
            if (!(sender is MyButtonEdit btn)) return;

            if (btn == txtIl)
            {
                var entity = ShowListForms<IlListForm>.ShowDialogListForm(KartTuru.Il, txtIl.Id);
                if (entity == null) return;
                var il = entity as IlL;
                if (il == null) return;

                txtIl.Id = il.Id;
                txtIl.EditValue = il.IlAdi;
                txtIlce.Id = null;
                txtIlce.EditValue = null;
            }
            else if (btn == txtIlce)
            {
                if (txtIl.Id == null)
                {
                    MessageBox.Show("İlçe seçimi için önce İl seçiniz.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var entity = ShowListForms<IlceListForm>
                    .ShowDialogListForm(KartTuru.Ilce, txtIlce.Id, txtIl.Id.Value);
                if (entity == null) return;
                var ilce = entity as IlceL;
                if (ilce == null) return;

                txtIlce.Id = ilce.Id;
                txtIlce.EditValue = ilce.IlceAdi;
            }
        }

        // ── Adres arama (Nominatim/OpenStreetMap geocoding) ─────────────────────

        private async void BtnHaritadaBulTiklandi()
        {
            var adresParcalari = new List<string>();
            if (!string.IsNullOrWhiteSpace(txtSokak.Text)) adresParcalari.Add(txtSokak.Text.Trim());
            if (!string.IsNullOrWhiteSpace(txtMahalle.Text)) adresParcalari.Add(txtMahalle.Text.Trim());
            if (txtIlce.EditValue != null) adresParcalari.Add(txtIlce.EditValue.ToString());
            if (txtIl.EditValue != null) adresParcalari.Add(txtIl.EditValue.ToString());
            adresParcalari.Add("Türkiye");

            if (adresParcalari.Count <= 1)
            {
                MessageBox.Show("Arama için en az İl seçiniz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var adres = string.Join(", ", adresParcalari);
            Cursor = Cursors.WaitCursor;
            try
            {
                var sonuc = await AdresiKonumaCevir(adres);
                if (sonuc == null)
                {
                    MessageBox.Show("Bu adres için konum bulunamadı. Sokak/Mahalle olmadan " +
                        "sadece İl/İlçe ile tekrar deneyebilir ya da haritada doğrudan " +
                        "işaretleyebilirsiniz.", "Bulunamadı",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                await KonumaGit(sonuc.Item1, sonuc.Item2, 15);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Adres aranırken hata oluştu (internet bağlantınızı kontrol edin): "
                    + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        /// <summary>
        /// Nominatim'in döndürdüğü [{"lat":"39.1","lon":"35.2",...}] biçimindeki
        /// dizinin İLK elemanındaki lat/lon alanlarını yakalar (lat/lon burada
        /// tırnaklı string olarak gelir, sayı olarak değil — Nominatim'in
        /// gerçek yanıt formatı budur).
        /// </summary>
        private static readonly Regex NominatimSonucRegex = new Regex(
            @"""lat""\s*:\s*""(?<lat>-?\d+(\.\d+)?)"".*?""lon""\s*:\s*""(?<lon>-?\d+(\.\d+)?)""",
            RegexOptions.Singleline);

        /// <summary>
        /// Nominatim (OpenStreetMap) ücretsiz geocoding API'siyle adresi
        /// enlem/boylama çevirir. Kullanım politikası gereği tanımlayıcı bir
        /// User-Agent gönderilir. Sonuç yoksa null döner.
        /// </summary>
        private static async Task<Tuple<double, double>> AdresiKonumaCevir(string adres)
        {
            using (var http = new HttpClient())
            {
                http.DefaultRequestHeaders.UserAgent.ParseAdd("ToptanSatisTakip-KonumSecimi/1.0");
                var url = "https://nominatim.openstreetmap.org/search?format=json&limit=1&q="
                    + Uri.EscapeDataString(adres);

                var json = await http.GetStringAsync(url);
                var eslesme = NominatimSonucRegex.Match(json);
                if (!eslesme.Success) return null;

                var lat = double.Parse(eslesme.Groups["lat"].Value, CultureInfo.InvariantCulture);
                var lon = double.Parse(eslesme.Groups["lon"].Value, CultureInfo.InvariantCulture);
                return Tuple.Create(lat, lon);
            }
        }
    }
}
