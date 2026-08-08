// =============================================================================
// DOSYA   : RolEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / RolForms
// AMAÇ    : Rol kartı düzenleme formu. Kod/Rol Adı/Açıklama/Durum alanlarının
//           altında, KartTuru enum'undaki her değer için bir satır içeren
//           bir yetki matrisi alt tablosu (rolYetkileriTable, BaseTablo türevi)
//           barındırır (Görebilir/Ekleyebilir/Değiştirebilir/Silebilir).
//
//           Rol kartı ve yetki matrisi TEK Kaydet butonuyla birlikte kaydedilir
//           (EntityInsert/EntityUpdate → rolYetkileriTable.Kaydet() zinciri).
//           Yetkiler, rol kartı ilk kez kaydedilmeden (Id DB'ye henüz
//           yazılmamışken) da düzenlenebilir — satırlar Insert modunda
//           bekletilir, kart kaydıyla birlikte tek seferde yazılır.
// =============================================================================

using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Functions;

namespace ToptanSatisTakip.UI.Win.Forms.RolForms
{
    public partial class RolEditForm : BaseEditForm
    {
        public RolEditForm()
        {
            InitializeComponent();
            bll = new RolBll(this);
            kartTuru = KartTuru.Rol;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Rol Kartı";

            EventsLoad();
        }

        protected internal override void Yukle()
        {
            while (true)
            {
                if (BaseIslemTuru == IslemTuru.EntityInsert)
                {
                    oldEntity = new Rol();
                    id = BaseIslemTuru.IdOlustur((Rol)oldEntity);
                    txtKod.Text = ((RolBll)bll).YeniKodVer();
                    txtRolAdi.Text = string.Empty;
                    txtAciklama.Text = string.Empty;
                    tglDurum.IsOn = true;
                }
                else
                {
                    oldEntity = ((RolBll)bll).Single(FilterFunctions.Filter<Rol>(id));
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    NesneyiKontrollereBagla();
                }
                break;
            }

            TabloYukle();
        }

        protected override void TabloYukle()
        {
            rolYetkileriTable.OwnerForm = this;
            rolYetkileriTable.Yukle();
        }

        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;
            var e = (Rol)oldEntity;
            txtKod.Text = e.Kod;
            txtRolAdi.Text = e.RolAdi;
            txtAciklama.Text = e.Aciklama;
            tglDurum.IsOn = e.Durum;
        }

        protected override void GuncelNesneOlustur()
        {
            currentEntity = new Rol
            {
                Id = id,
                Kod = txtKod.Text,
                RolAdi = txtRolAdi.Text,
                Aciklama = txtAciklama.Text,
                Durum = tglDurum.IsOn
            };
            ButonEnabledDurumu();
        }

        protected override bool EntityInsert()
            => ((RolBll)bll).Insert(currentEntity, x => x.Kod == currentEntity.Kod) && rolYetkileriTable.Kaydet();

        protected override bool EntityUpdate()
            => ((RolBll)bll).Update(oldEntity, currentEntity,
                x => x.Kod == currentEntity.Kod && x.Id != currentEntity.Id) && rolYetkileriTable.Kaydet();

        protected internal override void ButonEnabledDurumu()
        {
            if (!isLoaded) return;

            GeneralFunctions.ButtonEnabledDurumu(
                btnYeni, btnKaydet, btnGeriAl, btnSil, oldEntity, currentEntity, rolYetkileriTable.TableValueChanged);
        }

        // Designer: myDataLayoutControl1, txtKod, txtRolAdi, txtAciklama, tglDurum,
        // rolYetkileriTable (yetki matrisi alt tablosu, BaseTablo türevi)
    }
}
