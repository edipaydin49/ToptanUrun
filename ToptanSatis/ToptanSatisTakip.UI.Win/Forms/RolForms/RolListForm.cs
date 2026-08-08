// =============================================================================
// DOSYA   : RolListForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / RolForms
// AMAÇ    : Kullanıcı rollerini listeleyen form.
//           RolBll varsayılan Single/List kullanır (basit kart, DTO yok) —
//           grid doğrudan Rol entity'sine bağlanır.
// GRID    : Id | Kod | Rol Adı | Açıklama
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;

namespace ToptanSatisTakip.UI.Win.Forms.RolForms
{
    public partial class RolListForm : BaseListForm
    {
        public RolListForm()
        {
            InitializeComponent();
            bll = new RolBll();
            Text = "Rol Listesi";
        }

        protected override void DegiskenleriDoldur()
        {
            Tablo = tablo;
            BaseKartTuru = KartTuru.Rol;
            formShow = new ShowEditForms<RolEditForm>();
            navigator = longNavigator.Navigator;
        }

        protected override void Listele()
        {
            grid.DataSource = ((RolBll)bll)
                .List(FilterFunctions.Filter<Rol>(aktifKartlariGoster));
            Tablo.ViewCaption = aktifKartlariGoster
                ? "Roller — Aktif"
                : "Roller — Pasif";
        }
    }
}
