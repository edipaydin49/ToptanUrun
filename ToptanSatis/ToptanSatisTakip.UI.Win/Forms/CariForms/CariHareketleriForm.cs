// =============================================================================
// DOSYA   : CariHareketleriForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / CariForms
// AMAÇ    : Seçili carinin hesap hareketlerini (fatura/tahsilat/iade) ve
//           özet bakiye/vade bilgilerini tek ekranda gösteren salt okunur
//           dialog. CariListForm'daki "Cari Hareketleri" butonundan açılır.
//           Veri kaynağı CariEkstreBll (Ekstre + BakiyeOzeti) — Raporlar
//           sekmesindeki Cari Hesap Ekstresi raporuyla aynı hesaplama
//           mantığını kullanır, ancak cari seçimini gerektirmeden (liste
//           üzerinden seçili cariyle) doğrudan açılır.
// =============================================================================

using System;
using System.Linq;
using DevExpress.XtraGrid.Views.Base;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.UI.Win.Forms.RaporForms;

namespace ToptanSatisTakip.UI.Win.Forms.CariForms
{
    public partial class CariHareketleriForm : DevExpress.XtraEditors.XtraForm
    {
        private readonly long _cariId;
        private DateTime _baslangic = DateTime.Today.AddYears(-1);
        private DateTime _bitis = DateTime.Today;

        public CariHareketleriForm(long cariId, string cariAdi)
        {
            InitializeComponent();
            Text = "Cari Hareketleri — " + cariAdi;
            lblCariAdi.Text = cariAdi;

            tablo.CustomColumnDisplayText += Tablo_CustomColumnDisplayText;

            _cariId = cariId;

            btnTarihAraligi.Click += (s, e) => TarihAraligiDegistir();
            btnKapat.Click += (s, e) => Close();

            Yukle();
        }

        /// <summary>Özet KPI'ları (Bakiye/Vadesi Geçen/Kullanılabilir Limit) ve hareket grid'ini yükler.</summary>
        private void Yukle()
        {
            using (var ekstreBll = new CariEkstreBll())
            {
                var ozet = ekstreBll.BakiyeOzeti(x => x.Id == _cariId).FirstOrDefault();
                if (ozet != null)
                    OzetGoster(ozet);

                grid.DataSource = ekstreBll.Ekstre(_cariId, _baslangic, _bitis).ToList();
            }

            lblTarihAraligi.Text = string.Format("Tarih Aralığı: {0:dd.MM.yyyy} - {1:dd.MM.yyyy}", _baslangic, _bitis);
        }

        /// <summary>KPI panellerini doldurur. Bakiye/Vadesi Geçen pozitifse kırmızı, değilse yeşil gösterilir.</summary>
        private void OzetGoster(CariBakiyeL ozet)
        {
            lblBakiyeDeger.Text = string.Format("{0:N2} ₺", ozet.Bakiye);
            lblBakiyeDeger.ForeColor = ozet.Bakiye > 0
                ? System.Drawing.Color.Firebrick
                : System.Drawing.Color.DarkGreen;

            var vadesiGecenToplam = ozet.Vadeli0_30 + ozet.Vadeli31_60 + ozet.Vadeli61_90 + ozet.Vadeli90Ustu;
            lblVadesiGecenDeger.Text = string.Format("{0:N2} ₺", vadesiGecenToplam);
            lblVadesiGecenDeger.ForeColor = vadesiGecenToplam > 0
                ? System.Drawing.Color.Firebrick
                : System.Drawing.Color.DarkGreen;

            lblLimitDeger.Text = ozet.KrediLimiti > 0
                ? string.Format("{0:N2} ₺", ozet.KullanilabilirLimit)
                : "Limitsiz";
        }

        private void TarihAraligiDegistir()
        {
            using (var form = new TarihAraligiSecForm(_baslangic, _bitis))
            {
                if (form.ShowDialog() != System.Windows.Forms.DialogResult.OK) return;

                _baslangic = form.Baslangic;
                _bitis = form.Bitis;
                Yukle();
            }
        }

        /// <summary>Belge türü kısa kodunu (SF/IA/TH/GI) Türkçe açıklamaya çevirir.</summary>
        private void Tablo_CustomColumnDisplayText(object sender, CustomColumnDisplayTextEventArgs e)
        {
            if (e.Column != colBelgeTuru || !(e.Value is string kod)) return;

            switch (kod)
            {
                case "SF": e.DisplayText = "Satış Faturası"; break;
                case "IA": e.DisplayText = "Satış İade Faturası"; break;
                case "TH": e.DisplayText = "Tahsilat Makbuzu"; break;
                case "GI": e.DisplayText = "Geri Ödeme"; break;
            }
        }
    }
}
