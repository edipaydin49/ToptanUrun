// =============================================================================
// DOSYA   : CekSenetHareketleriForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / CekSenetPortfoyForms
// AMAÇ    : Seçilen çek/senet belgesinin tüm MakbuzHareketleri geçmişini
//           (Portföyde → Tahsile Gönderme → Tahsil Etme vb. durum geçişleri)
//           gösteren salt okunur dialog. CekSenetPortfoyListForm'daki
//           "Hareketler" butonundan açılır.
// =============================================================================

using DevExpress.XtraGrid.Views.Base;
using System.Linq;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.Model.DTO;

namespace ToptanSatisTakip.UI.Win.Forms.CekSenetPortfoyForms
{
    public partial class CekSenetHareketleriForm : DevExpress.XtraEditors.XtraForm
    {
        public CekSenetHareketleriForm(int odemeBilgileriId, string belgeBilgisi)
        {
            InitializeComponent();
            Text = "Hareketler — " + belgeBilgisi;

            tablo.CustomColumnDisplayText += Tablo_CustomColumnDisplayText;

            grid.DataSource = new MakbuzHareketleriBll()
                .List(x => x.OdemeBilgileriId == odemeBilgileriId)
                .Cast<MakbuzHareketleriL>()
                .OrderByDescending(x => x.Id)
                .ToList();

            btnKapat.Click += (s, e) => Close();
        }

        /// <summary>Belge durumu enum değerini Türkçe açıklamayla gösterir.</summary>
        private void Tablo_CustomColumnDisplayText(object sender, CustomColumnDisplayTextEventArgs e)
        {
            if (e.Column == colBelgeDurumu && e.Value is BelgeDurumu belgeDurumu)
                e.DisplayText = belgeDurumu.ToName();
        }
    }
}
