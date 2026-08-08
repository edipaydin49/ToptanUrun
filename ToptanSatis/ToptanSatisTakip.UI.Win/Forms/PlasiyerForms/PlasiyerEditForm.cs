using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Forms.BolgeForms;
using ToptanSatisTakip.UI.Win.Forms.OzelKodForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;
using ToptanSatisTakip.UI.Win.UserControls.Controls;

namespace ToptanSatisTakip.UI.Win.Forms.PlasiyerForms
{
    public partial class PlasiyerEditForm : BaseEditForm
    {
        public PlasiyerEditForm()
        {
            InitializeComponent();
            bll = new PlasiyerBll(this);
            kartTuru = KartTuru.Plasiyer;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Plasiyer Kartı";
            EventsLoad();
        }

        protected internal override void Yukle()
        {
            while (true)
            {
                if (BaseIslemTuru == IslemTuru.EntityInsert)
                {
                    oldEntity = new Plasiyer();
                    id = BaseIslemTuru.IdOlustur((Plasiyer)oldEntity);
                    txtKod.Text = ((PlasiyerBll)bll).YeniKodVer();
                    tglDurum.IsOn = true;
                    txtAdi.Text = string.Empty;
                    txtSoyadi.Text = string.Empty;
                    txtTelefon.Text = string.Empty;
                    txtEPosta.Text = string.Empty;
                    txtBolge.Text = string.Empty;
                    txtOzelKod1.Id = null; txtOzelKod1.EditValue = null;
                    txtOzelKod2.Id = null; txtOzelKod2.EditValue = null;
                    txtAciklama.Text = string.Empty;
                }
                else
                {
                    oldEntity = ((PlasiyerBll)bll)
                        .Single(FilterFunctions.Filter<Plasiyer>(id));
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    NesneyiKontrollereBagla();
                }
                break;
            }
        }

        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;
            // PlasiyerBll.Single() PlasiyerS döndürür — OzelKod1/OzelKod2
            // navigation property'leri EF projeksiyonunda hiç doldurulmaz
            // (her zaman null), join edilen isimler OzelKod1Adi/OzelKod2Adi'dadır.
            var e = (PlasiyerS)oldEntity;
            txtKod.Text = e.Kod;
            txtAdi.Text = e.Adi;
            txtSoyadi.Text = e.Soyadi;
            txtTelefon.Text = e.Telefon;
            txtEPosta.Text = e.Email;
            txtBolge.Text = e.Bolge;
            txtOzelKod1.Id = e.OzelKod1Id;
            txtOzelKod1.EditValue = e.OzelKod1Adi;
            txtOzelKod2.Id = e.OzelKod2Id;
            txtOzelKod2.EditValue = e.OzelKod2Adi;
            txtAciklama.Text = e.Aciklama;
            tglDurum.IsOn = e.Durum;
        }

        protected override void GuncelNesneOlustur()
        {
            currentEntity = new Plasiyer
            {
                Id = id,
                Kod = txtKod.Text,
                Adi = txtAdi.Text,
                Soyadi = txtSoyadi.Text,
                Telefon = txtTelefon.Text,
                Email = txtEPosta.Text,
                Bolge = txtBolge.Text,
                OzelKod1Id = txtOzelKod1.Id,
                OzelKod2Id = txtOzelKod2.Id,
                Aciklama = txtAciklama.Text,
                Durum = tglDurum.IsOn
            };
            ButonEnabledDurumu();
        }

        protected override void SecimYap(object sender)
        {
            if (!(sender is MyButtonEdit btn)) return;
            if (btn == txtOzelKod1 || btn == txtOzelKod2)
            {
                var entity = ShowListForms<OzelKodListForm>
                    .ShowDialogListForm(KartTuru.OzelKod, btn.Id, KartTuru.Plasiyer);
                if (entity == null) return;
                btn.Id = entity.Id;
                btn.EditValue = ((OzelKodL)entity).OzelKodAdi;
            }
            else if (btn == txtBolge)
            {
                // Plasiyer.Bolge serbest metin alanıdır (FK değil) — seçilen
                // bölgenin adı doğrudan metin olarak kopyalanır. txtBolge
                // Designer'da MyButtonEdit (F4/buton ile seçim) olarak
                // tanımlanmıştı ama bu dal hiç yazılmamıştı; bu yüzden
                // butona/F4'e basınca hiçbir şey olmuyordu ("seçim yapılamıyor").
                var entity = ShowListForms<BolgeListForm>
                    .ShowDialogListForm(KartTuru.Bolge, null);
                if (entity == null) return;
                var b = entity as BolgeL;
                if (b == null) return;
                txtBolge.EditValue = b.BolgeAdi;
                // txtBolge'nin Id alanı yok (Bolge serbest metin) — bu yüzden
                // IdChanged event'i tetiklenmiyor. Kaydet butonunun aktif
                // olması için GuncelNesneOlustur() burada elle çağrılıyor
                // (diğer MyButtonEdit alanlarında .Id ataması bunu otomatik
                // tetikler, bkz. BaseEditForm.Control_IdChanged).
                GuncelNesneOlustur();
            }
        }

        protected override bool EntityInsert()
            => ((PlasiyerBll)bll).Insert(currentEntity, x => x.Kod == currentEntity.Kod);

        protected override bool EntityUpdate()
            => ((PlasiyerBll)bll).Update(oldEntity, currentEntity,
                x => x.Kod == currentEntity.Kod && x.Id != currentEntity.Id);

        // Designer: myDataLayoutControl1, txtKod, txtAdi, txtSoyadi,
        // txtTelefon (MyTelefonNoTextEdit), txtEPosta (EmailTextEdit),
        // txtBolge, txtOzelKod1, txtOzelKod2 (MyButtonEdit),
        // txtAciklama, tglDurum
    }
}