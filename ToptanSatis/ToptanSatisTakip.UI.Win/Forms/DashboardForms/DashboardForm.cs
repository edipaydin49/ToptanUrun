// =============================================================================
// DOSYA   : DashboardForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / DashboardForms
// AMAÇ    : AnaForm ribbon'undan açılan özet ekranı. Bugünkü/aylık satış
//           toplamı, kritik stok sayısı, vadesi geçen alacak toplamı ve
//           bekleyen sipariş sayısını tek bakışta gösterir; altında son 30
//           günün günlük satış toplamını gösteren bir çubuk grafik bulunur
//           (BasitCubukGrafik — DevExpress.XtraCharts Chart Suite'e bağımlı
//           değildir, bu bileşenin kurulu olmadığı DevExpress kurulumlarında
//           da derlenebilmesi için düz GDI+ ile çizilir). Salt okunur —
//           "Yenile" butonuyla değerler yeniden hesaplanır.
// =============================================================================

using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.UI.Win.UserControls;

namespace ToptanSatisTakip.UI.Win.Forms.DashboardForms
{
    public partial class DashboardForm : XtraForm
    {
        private readonly BasitCubukGrafik grafikSatisTrend;

        public DashboardForm()
        {
            InitializeComponent();
            Text = "Ana Sayfa — Özet";

            grafikSatisTrend = new BasitCubukGrafik
            {
                Baslik = "Son 30 Gün — Günlük Satış Trendi",
                Location = new Point(20, 300),
                Size = new Size(840, 260),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };
            Controls.Add(grafikSatisTrend);

            btnYenile.Click += (s, e) => Yenile();
            Load += (s, e) => Yenile();
        }

        private void Yenile()
        {
            var bugun = DateTime.Today;
            var ayBaslangic = new DateTime(bugun.Year, bugun.Month, 1);

            var faturalar = new SatisFaturaBll()
                .List(x => x.FaturaTuru == FaturaTuru.SatisFaturasi
                        && !x.Iptal
                        && x.FaturaTarihi >= ayBaslangic)
                .Cast<SatisFaturaL>()
                .ToList();

            lblBugunkuSatisDeger.Text = faturalar
                .Where(x => x.FaturaTarihi.Date == bugun)
                .Sum(x => x.GenelToplam)
                .ToString("c2");

            lblAylikSatisDeger.Text = faturalar
                .Sum(x => x.GenelToplam)
                .ToString("c2");

            var kritikStokSayisi = new StokHareketleriBll()
                .StokDurumRaporu()
                .Count(x => x.MevcutMiktar <= 0);
            lblKritikStokDeger.Text = kritikStokSayisi.ToString();

            var vadesiGecenToplam = new OdemeBilgileriBll()
                .List(x => x.Vade < bugun)
                .Cast<OdemeBilgileriL>()
                .Where(x => x.Kalan > 0)
                .Sum(x => x.Kalan);
            lblVadesiGecenDeger.Text = vadesiGecenToplam.ToString("c2");

            var bekleyenSiparisSayisi = new SiparisBll()
                .List(x => x.SiparisDurumu == SiparisDurumu.Beklemede)
                .Count();
            lblBekleyenSiparisDeger.Text = bekleyenSiparisSayisi.ToString();

            TrendGrafiginiYenile(bugun);
        }

        /// <summary>
        /// Son 30 günün her günü için (satış olmasa bile 0 olarak) günlük
        /// satış toplamını hesaplayıp grafikSatisTrend'e yazar.
        /// </summary>
        private void TrendGrafiginiYenile(DateTime bugun)
        {
            var trendBaslangic = bugun.AddDays(-29);

            var trendFaturalar = new SatisFaturaBll()
                .List(x => x.FaturaTuru == FaturaTuru.SatisFaturasi
                        && !x.Iptal
                        && x.FaturaTarihi >= trendBaslangic)
                .Cast<SatisFaturaL>()
                .ToList();

            var gunlukToplam = trendFaturalar
                .GroupBy(x => x.FaturaTarihi.Date)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.GenelToplam));

            var veri = new System.Collections.Generic.List<(string, decimal)>();
            for (var gun = trendBaslangic; gun <= bugun; gun = gun.AddDays(1))
            {
                var toplam = gunlukToplam.TryGetValue(gun, out var t) ? t : 0;
                veri.Add((gun.ToString("dd.MM"), toplam));
            }
            grafikSatisTrend.VeriYukle(veri);
        }
    }
}
