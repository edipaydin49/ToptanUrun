// =============================================================================
// DOSYA   : RolYetkiKartlariListForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / RolForms
// AMAÇ    : RolYetkileriTable içindeki "Hareket Ekle" popup'ı — henüz rol
//           matrisine eklenmemiş KartTuru değerlerini listeler, çoklu seçim
//           destekler. Veritabanına bağlı gerçek bir kart değil; KartTuru
//           enum'ının RolYetki nesnesine sarılmış anlık (in-memory) listesi.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;

namespace ToptanSatisTakip.UI.Win.Forms.RolForms
{
    public partial class RolYetkiKartlariListForm : BaseListForm
    {
        public RolYetkiKartlariListForm()
        {
            InitializeComponent();
            Text = "Yetki Kartları";
            HideItems = new DevExpress.XtraBars.BarItem[]
            {
                btnYeni, btnSil, btnDuzelt, btnKolonlar,
                barInsert, barInsertAciklama,
                barDelete, barDeleteAciklama,
                barDuzelt, barDuzeltAciklama
            };
            tablo.CustomColumnDisplayText += Tablo_CustomColumnDisplayText;
        }

        /// <summary>Kart Türü kolonunda enum adı yerine Türkçe açıklamayı gösterir.</summary>
        private void Tablo_CustomColumnDisplayText(object sender, DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventArgs e)
        {
            if (e.Column == colKartTuru && e.Value is KartTuru kartTuru)
                e.DisplayText = kartTuru.ToName();
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.Yetki;
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            var liste = new List<RolYetki>();
            foreach (KartTuru kartTuru in Enum.GetValues(typeof(KartTuru)))
            {
                liste.Add(new RolYetki { KartTuru = kartTuru });
            }
            var list = liste
                .Where(x => !ListeDisiTutulacakKayitlar.Contains((long)x.KartTuru))
                .OrderBy(x => x.KartTuru.ToName())
                .ToList();
            Tablo.GridControl.DataSource = list;
            if (!multiSelect) return;
            if (list.Any()) EklenebilecekEntityVar = true;
            else Messages.KartBulunamadiMesaji("Kart");
        }
    }
}
