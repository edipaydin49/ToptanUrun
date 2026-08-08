// =============================================================================
// DOSYA   : YonetimPaneliForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / YonetimPaneliForms
// AMAÇ    : AnaForm ribbon'undan açılan, DashboardForm'dan (Ana Sayfa) daha
//           kapsamlı, Şube ve tarih aralığı bazlı filtrelenebilir yönetim
//           özet ekranı. 6 KPI kutusu + 4 grafik içerir. DashboardForm'a
//           dokunulmaz — bu ayrı, ek bir ekrandır.
// NOT     : "Son 30 Gün Trend" grafiği seçili aralığın tamamını günlük
//           noktalarla çizer — "Bu Yıl" seçiminde nokta sayısı artar
//           (haftalık/aylık gruplama bilinçli olarak eklenmedi, kapsam
//           dışı bırakıldı).
// =============================================================================

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.UI.Win.UserControls;

namespace ToptanSatisTakip.UI.Win.Forms.YonetimPaneliForms
{
    public partial class YonetimPaneliForm : XtraForm
    {
        private const string TumSubeler = "Tüm Şubeler";
        private const string OzelAralik = "Özel Aralık";

        private readonly BasitCubukGrafik grafikSatisTrend;
        private readonly BasitPastaGrafik grafikSubeDagilimi;
        private readonly BasitCubukGrafik grafikTopUrun;
        private readonly BasitCubukGrafik grafikVadesiGecenCari;

        public YonetimPaneliForm()
        {
            InitializeComponent();
            Text = "Yönetim Paneli";

            cmbSube.Properties.Items.Add(TumSubeler);
            foreach (var sube in new SubeBll().List(x => x.Durum).Cast<SubeL>().OrderBy(x => x.SubeAdi))
                cmbSube.Properties.Items.Add(sube.SubeAdi);
            cmbSube.EditValue = TumSubeler;

            cmbTarihAralik.Properties.Items.AddRange(new object[]
            {
                "Bugün", "Bu Hafta", "Bu Ay", "Son 30 Gün", "Son 90 Gün", "Bu Yıl", OzelAralik
            });
            cmbTarihAralik.EditValue = "Bu Ay";

            txtOzelBaslangic.EditValue = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            txtOzelBitis.EditValue = DateTime.Today;

            grafikSatisTrend = YeniBarChart("Seçili Dönem — Günlük Satış Trendi", 430);
            grafikSubeDagilimi = YeniPieChart("Şube Bazlı Satış Dağılımı", 710);
            grafikTopUrun = YeniBarChart("En Çok Satan 10 Ürün", 990);
            grafikVadesiGecenCari = YeniBarChart("Vadesi Geçen Alacak — İlk 10 Cari", 1270);

            cmbSube.EditValueChanged += (s, e) => Yenile();
            cmbTarihAralik.EditValueChanged += (s, e) =>
            {
                var ozelSecili = cmbTarihAralik.EditValue?.ToString() == OzelAralik;
                lblOzelBaslangic.Visible = ozelSecili;
                txtOzelBaslangic.Visible = ozelSecili;
                lblOzelBitis.Visible = ozelSecili;
                txtOzelBitis.Visible = ozelSecili;
                Yenile();
            };
            txtOzelBaslangic.EditValueChanged += (s, e) => Yenile();
            txtOzelBitis.EditValueChanged += (s, e) => Yenile();
            btnYenile.Click += (s, e) => Yenile();
            Load += (s, e) => Yenile();
        }

        private BasitCubukGrafik YeniBarChart(string baslik, int y)
        {
            var grafik = new BasitCubukGrafik
            {
                Baslik = baslik,
                Location = new Point(20, y),
                Size = new Size(840, 260)
            };
            pnlScroll.Controls.Add(grafik);
            return grafik;
        }

        private BasitPastaGrafik YeniPieChart(string baslik, int y)
        {
            var grafik = new BasitPastaGrafik
            {
                Baslik = baslik,
                Location = new Point(20, y),
                Size = new Size(840, 260)
            };
            pnlScroll.Controls.Add(grafik);
            return grafik;
        }

        private void Yenile()
        {
            var subeAdi = cmbSube.EditValue?.ToString();
            long? subeId = null;
            if (!string.IsNullOrEmpty(subeAdi) && subeAdi != TumSubeler)
            {
                var sube = new SubeBll().List(x => x.Durum).Cast<SubeL>()
                    .FirstOrDefault(x => x.SubeAdi == subeAdi);
                subeId = sube?.Id;
            }

            var (baslangic, bitis) = TarihAraligiHesapla();
            var bugun = DateTime.Today;

            // KPI 1: Toplam Satış + Grafik A: Satış Trendi
            var faturalar = new SatisFaturaBll()
                .List(x => x.FaturaTuru == FaturaTuru.SatisFaturasi
                        && !x.Iptal
                        && x.FaturaTarihi >= baslangic && x.FaturaTarihi <= bitis
                        && (subeId == null || x.SubeId == subeId.Value))
                .Cast<SatisFaturaL>()
                .ToList();
            lblToplamSatisDeger.Text = faturalar.Sum(x => x.GenelToplam).ToString("c2");

            var gunlukToplam = faturalar
                .GroupBy(x => x.FaturaTarihi.Date)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.GenelToplam));
            var trendVerisi = new List<(string, decimal)>();
            for (var gun = baslangic.Date; gun <= bitis.Date; gun = gun.AddDays(1))
            {
                var toplam = gunlukToplam.TryGetValue(gun, out var t) ? t : 0;
                trendVerisi.Add((gun.ToString("dd.MM"), toplam));
            }
            grafikSatisTrend.VeriYukle(trendVerisi);

            // KPI 2 + KPI 6: Bekleyen Sipariş Tutarı / Sayısı
            var bekleyenSiparisler = new SiparisBll()
                .List(x => x.SiparisDurumu == SiparisDurumu.Beklemede
                        && (subeId == null || x.SubeId == subeId.Value))
                .Cast<SiparisL>()
                .ToList();
            lblBekleyenSiparisTutariDeger.Text = bekleyenSiparisler.Sum(x => x.GenelToplam).ToString("c2");
            lblBekleyenSiparisSayisiDeger.Text = bekleyenSiparisler.Count.ToString();

            // KPI 3: Kritik Stok Sayısı
            var kritikStokSayisi = new StokHareketleriBll()
                .StokDurumRaporu(subeId)
                .Count(x => x.MevcutMiktar <= 0);
            lblKritikStokDeger.Text = kritikStokSayisi.ToString();

            // KPI 4 + Grafik D: Vadesi Geçen Alacak
            var vadesiGecenler = new OdemeBilgileriBll()
                .List(x => x.Vade < bugun && (subeId == null || x.Fatura.SubeId == subeId.Value))
                .Cast<OdemeBilgileriL>()
                .Where(x => x.Kalan > 0)
                .ToList();
            lblVadesiGecenDeger.Text = vadesiGecenler.Sum(x => x.Kalan).ToString("c2");

            grafikVadesiGecenCari.VeriYukle(vadesiGecenler
                .GroupBy(x => x.CariAdi)
                .Select(g => (g.Key, g.Sum(x => x.Kalan)))
                .OrderByDescending(x => x.Item2)
                .Take(10));

            // KPI 5: Kasa Hareket Bakiyesi (seçili dönem)
            var kasalar = new KasaBll()
                .List(x => x.Durum && (subeId == null || x.SubeId == subeId.Value))
                .Cast<KasaL>()
                .ToList();
            var kasaBakiyeToplam = kasalar
                .Sum(x => new KasaHareketleriBll().BakiyeHesapla(x.Id, baslangic, bitis));
            lblKasaBakiyeDeger.Text = kasaBakiyeToplam.ToString("c2");

            // Grafik B + C: SatisRaporu bazlı Şube dağılımı / En çok satan ürün
            var raporSatirlari = new SatisFaturaKalemleriiBll()
                .SatisRaporu(baslangic, bitis)
                .Where(x => x.FaturaTuru == FaturaTuru.SatisFaturasi && !x.Iptal)
                .ToList();

            grafikSubeDagilimi.Visible = subeId == null;
            if (subeId == null)
            {
                grafikSubeDagilimi.VeriYukle(raporSatirlari
                    .GroupBy(x => x.SubeAdi)
                    .Select(g => (g.Key, g.Sum(x => x.SatirToplami)))
                    .OrderByDescending(x => x.Item2));
            }

            var filtreliSatirlar = subeId == null
                ? raporSatirlari
                : raporSatirlari.Where(x => x.SubeAdi == subeAdi).ToList();

            grafikTopUrun.VeriYukle(filtreliSatirlar
                .GroupBy(x => x.StokAdi)
                .Select(g => (g.Key, g.Sum(x => x.SatirToplami)))
                .OrderByDescending(x => x.Item2)
                .Take(10));
        }

        private (DateTime baslangic, DateTime bitis) TarihAraligiHesapla()
        {
            var secim = cmbTarihAralik.EditValue?.ToString();
            var bugun = DateTime.Today;
            switch (secim)
            {
                case "Bugün":
                    return (bugun, bugun);
                case "Bu Hafta":
                    var farkGun = bugun.DayOfWeek == DayOfWeek.Sunday ? 6 : (int)bugun.DayOfWeek - 1;
                    return (bugun.AddDays(-farkGun), bugun);
                case "Son 30 Gün":
                    return (bugun.AddDays(-29), bugun);
                case "Son 90 Gün":
                    return (bugun.AddDays(-89), bugun);
                case "Bu Yıl":
                    return (new DateTime(bugun.Year, 1, 1), bugun);
                case OzelAralik:
                    var ozelBaslangic = txtOzelBaslangic.EditValue as DateTime? ?? bugun;
                    var ozelBitis = txtOzelBitis.EditValue as DateTime? ?? bugun;
                    return ozelBaslangic <= ozelBitis ? (ozelBaslangic, ozelBitis) : (ozelBitis, ozelBaslangic);
                case "Bu Ay":
                default:
                    return (new DateTime(bugun.Year, bugun.Month, 1), bugun);
            }
        }
    }
}
