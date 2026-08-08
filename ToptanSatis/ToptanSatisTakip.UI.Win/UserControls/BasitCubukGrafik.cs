// =============================================================================
// DOSYA   : BasitGrafikler.cs
// KATMAN  : ToptanSatisTakip.UI.Win / UserControls
// AMAÇ    : DashboardForm ve YonetimPaneliForm'daki özet grafikler için
//           düz GDI+ ile çizilen çubuk ve pasta grafik kontrolleri.
//           DevExpress Chart Suite (DevExpress.XtraCharts) opsiyonel bir
//           bileşendir ve her DevExpress WinForms kurulumunda bulunmayabilir;
//           bu kontroller o bağımlılık olmadan, yalnızca System.Windows.Forms
//           ve System.Drawing ile çalışır.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace ToptanSatisTakip.UI.Win.UserControls
{
    /// <summary>Basit dikey çubuk grafik. Etiket/değer çiftlerini alır.</summary>
    public class BasitCubukGrafik : Panel
    {
        public string Baslik { get; set; } = "";
        public Color CubukRengi { get; set; } = Color.SteelBlue;

        private List<(string Etiket, decimal Deger)> _veri = new List<(string, decimal)>();

        public BasitCubukGrafik()
        {
            DoubleBuffered = true;
            BackColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;
        }

        public void VeriYukle(IEnumerable<(string Etiket, decimal Deger)> veri)
        {
            _veri = veri?.ToList() ?? new List<(string, decimal)>();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            const int baslikYuksekligi = 28;
            const int altBosluk = 24;
            const int solBosluk = 8;
            const int sagBosluk = 8;

            using (var baslikFont = new Font(Font.FontFamily, 10, FontStyle.Bold))
            using (var baslikBrush = new SolidBrush(Color.DimGray))
            {
                g.DrawString(Baslik, baslikFont, baslikBrush, solBosluk, 6);
            }

            if (_veri.Count == 0) return;

            var cizimAlani = new Rectangle(
                solBosluk,
                baslikYuksekligi,
                ClientSize.Width - solBosluk - sagBosluk,
                ClientSize.Height - baslikYuksekligi - altBosluk);

            if (cizimAlani.Width <= 0 || cizimAlani.Height <= 0) return;

            var maksDeger = Math.Max(_veri.Max(x => x.Deger), 1);
            var cubukSayisi = _veri.Count;
            var cubukGenisligi = (float)cizimAlani.Width / cubukSayisi;
            // Çok sayıda çubukta her etiketi göstermek sıkışıklığa yol açar.
            var etiketAraligi = Math.Max(1, cubukSayisi / 15);

            using (var cubukBrush = new SolidBrush(CubukRengi))
            using (var etiketFont = new Font(Font.FontFamily, 6.5f))
            using (var etiketBrush = new SolidBrush(Color.Gray))
            {
                for (var i = 0; i < cubukSayisi; i++)
                {
                    var (etiket, deger) = _veri[i];
                    var cubukYuksekligi = (float)(deger / maksDeger) * (cizimAlani.Height - 4);

                    var x = cizimAlani.Left + i * cubukGenisligi;
                    var y = cizimAlani.Bottom - cubukYuksekligi;

                    var cubukRect = new RectangleF(x + 1, y, Math.Max(cubukGenisligi - 2, 1), cubukYuksekligi);
                    g.FillRectangle(cubukBrush, cubukRect);

                    if (i % etiketAraligi == 0 || i == cubukSayisi - 1)
                    {
                        var kisaEtiket = etiket.Length > 12 ? etiket.Substring(0, 11) + "…" : etiket;
                        var etiketBoyutu = g.MeasureString(kisaEtiket, etiketFont);
                        g.DrawString(kisaEtiket, etiketFont, etiketBrush,
                            x + cubukGenisligi / 2 - etiketBoyutu.Width / 2,
                            cizimAlani.Bottom + 2);
                    }
                }
            }

            using (var eksenKalemi = new Pen(Color.LightGray))
            {
                g.DrawLine(eksenKalemi, cizimAlani.Left, cizimAlani.Bottom, cizimAlani.Right, cizimAlani.Bottom);
            }
        }
    }

    /// <summary>Basit pasta grafik + sağda renk lejantı. Etiket/değer çiftlerini alır.</summary>
    public class BasitPastaGrafik : Panel
    {
        public string Baslik { get; set; } = "";

        private static readonly Color[] Palet =
        {
            Color.SteelBlue, Color.IndianRed, Color.MediumSeaGreen, Color.Goldenrod,
            Color.MediumPurple, Color.LightSeaGreen, Color.Chocolate, Color.SlateGray,
            Color.DarkCyan, Color.Crimson
        };

        private List<(string Etiket, decimal Deger)> _veri = new List<(string, decimal)>();

        public BasitPastaGrafik()
        {
            DoubleBuffered = true;
            BackColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;
        }

        public void VeriYukle(IEnumerable<(string Etiket, decimal Deger)> veri)
        {
            _veri = veri?.ToList() ?? new List<(string, decimal)>();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            const int baslikYuksekligi = 28;

            using (var baslikFont = new Font(Font.FontFamily, 10, FontStyle.Bold))
            using (var baslikBrush = new SolidBrush(Color.DimGray))
            {
                g.DrawString(Baslik, baslikFont, baslikBrush, 8, 6);
            }

            var toplam = _veri.Sum(x => x.Deger);
            if (_veri.Count == 0 || toplam <= 0) return;

            const int lejantGenisligi = 180;
            var pastaAlani = new Rectangle(
                12,
                baslikYuksekligi + 8,
                ClientSize.Width - lejantGenisligi - 24,
                ClientSize.Height - baslikYuksekligi - 20);

            var cap = Math.Min(pastaAlani.Width, pastaAlani.Height);
            if (cap <= 0) return;

            var pastaRect = new Rectangle(
                pastaAlani.Left,
                pastaAlani.Top + (pastaAlani.Height - cap) / 2,
                cap, cap);

            var lejantX = pastaAlani.Right + 20;
            var lejantY = baslikYuksekligi + 8;

            using (var etiketFont = new Font(Font.FontFamily, 7.5f))
            using (var etiketBrush = new SolidBrush(Color.Black))
            {
                float aci = -90f;
                for (var i = 0; i < _veri.Count; i++)
                {
                    var (etiket, deger) = _veri[i];
                    var oran = (float)(deger / toplam);
                    var dilimAcisi = oran * 360f;
                    var renk = Palet[i % Palet.Length];

                    using (var dilimBrush = new SolidBrush(renk))
                    {
                        g.FillPie(dilimBrush, pastaRect, aci, dilimAcisi);
                    }
                    aci += dilimAcisi;

                    if (lejantY < ClientSize.Height - 16)
                    {
                        using (var lejantBrush = new SolidBrush(renk))
                        {
                            g.FillRectangle(lejantBrush, lejantX, lejantY, 10, 10);
                        }
                        var kisaEtiket = etiket.Length > 18 ? etiket.Substring(0, 17) + "…" : etiket;
                        g.DrawString($"{kisaEtiket} (%{oran * 100:0.#})", etiketFont, etiketBrush, lejantX + 14, lejantY - 2);
                        lejantY += 16;
                    }
                }
            }

            using (var cerceveKalemi = new Pen(Color.LightGray))
            {
                g.DrawEllipse(cerceveKalemi, pastaRect);
            }
        }
    }
}
