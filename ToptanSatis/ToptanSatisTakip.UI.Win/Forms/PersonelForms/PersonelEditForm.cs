using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Forms.DepartmanForms;
using ToptanSatisTakip.UI.Win.Forms.SubeForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;
using ToptanSatisTakip.UI.Win.UserControls.Controls;

namespace ToptanSatisTakip.UI.Win.Forms.PersonelForms
{
    public partial class PersonelEditForm : BaseEditForm
    {
        public PersonelEditForm()
        {
            InitializeComponent();
            bll = new PersonelBll(this);
            kartTuru = KartTuru.Personel;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Personel Kartı";
            EventsLoad();
        }

        protected internal override void Yukle()
        {
            while (true)
            {
                if (BaseIslemTuru == IslemTuru.EntityInsert)
                {
                    oldEntity = new Personel();
                    id = BaseIslemTuru.IdOlustur((Personel)oldEntity);
                    txtKod.Text = ((PersonelBll)bll).YeniKodVer();
                    tglDurum.IsOn = true;
                    txtAdi.Text = string.Empty;
                    txtSoyadi.Text = string.Empty;
                    txtTcKimlikNo.Text = string.Empty;
                    txtTelefon.Text = string.Empty;
                    txtEmail.Text = string.Empty;
                    txtSube.Id = null; txtSube.EditValue = null;
                    txtDepartman.Id = null; txtDepartman.EditValue = null;
                    txtGorevi.Text = string.Empty;
                    txtIseGirisTarihi.DateTime = System.DateTime.Today;
                    txtIstenCikisTarihi.EditValue = null;
                    txtMaas.Value = 0;
                    txtAciklama.Text = string.Empty;
                }
                else
                {
                    oldEntity = ((PersonelBll)bll).Single(FilterFunctions.Filter<Personel>(id));
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    NesneyiKontrollereBagla();
                }
                break;
            }
        }

        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;
            // PersonelBll.Single() PersonelS döndürür — Sube/Departman navigation
            // property'leri EF projeksiyonunda hiç doldurulmaz (her zaman null),
            // join edilen isimler SubeAdi/DepartmanAdi alanlarındadır.
            var e = (PersonelS)oldEntity;
            txtKod.Text = e.Kod;
            txtAdi.Text = e.Adi;
            txtSoyadi.Text = e.Soyadi;
            txtTcKimlikNo.Text = e.TcKimlikNo;
            txtTelefon.Text = e.Telefon;
            txtEmail.Text = e.Email;
            txtSube.Id = e.SubeId;
            txtSube.EditValue = e.SubeAdi;
            txtDepartman.Id = e.DepartmanId;
            txtDepartman.EditValue = e.DepartmanAdi;
            txtGorevi.Text = e.Gorevi;
            txtIseGirisTarihi.DateTime = e.IseGirisTarihi;
            txtIstenCikisTarihi.EditValue = e.IstenCikisTarihi;
            txtMaas.Value = e.Maas;
            txtAciklama.Text = e.Aciklama;
            tglDurum.IsOn = e.Durum;
        }

        protected override void GuncelNesneOlustur()
        {
            currentEntity = new Personel
            {
                Id = id,
                Kod = txtKod.Text,
                Adi = txtAdi.Text,
                Soyadi = txtSoyadi.Text,
                TcKimlikNo = txtTcKimlikNo.Text,
                Telefon = txtTelefon.Text,
                Email = txtEmail.Text,
                SubeId = txtSube.Id ?? 0,
                DepartmanId = txtDepartman.Id ?? 0,
                Gorevi = txtGorevi.Text,
                IseGirisTarihi = txtIseGirisTarihi.DateTime,
                IstenCikisTarihi = txtIstenCikisTarihi.EditValue == null
                    ? (System.DateTime?)null
                    : txtIstenCikisTarihi.DateTime,
                Maas = txtMaas.Value,
                Aciklama = txtAciklama.Text,
                Durum = tglDurum.IsOn
            };
            ButonEnabledDurumu();
        }

        protected override void SecimYap(object sender)
        {
            if (!(sender is MyButtonEdit btn)) return;

            if (btn == txtSube)
            {
                var entity = ShowListForms<SubeListForm>
                    .ShowDialogListForm(KartTuru.Sube, txtSube.Id);
                if (entity == null) return;
                txtSube.Id = entity.Id;
                txtSube.EditValue = ((SubeL)entity).SubeAdi;
            }
            else if (btn == txtDepartman)
            {
                var entity = ShowListForms<DepartmanListForm>
                    .ShowDialogListForm(KartTuru.Departman, txtDepartman.Id);
                if (entity == null) return;
                txtDepartman.Id = entity.Id;
                txtDepartman.EditValue = ((Departman)entity).DepartmanAdi;
            }
        }

        protected override bool EntityInsert()
            => ((PersonelBll)bll).Insert(currentEntity, x => x.Kod == currentEntity.Kod);

        protected override bool EntityUpdate()
            => ((PersonelBll)bll).Update(oldEntity, currentEntity,
                x => x.Kod == currentEntity.Kod && x.Id != currentEntity.Id);

        // Designer kontrolleri: myDataLayoutControl1, txtKod, txtAdi, txtSoyadi,
        // txtTcKimlikNo, txtTelefon (MyTelefonNoTextEdit), txtEmail (EmailTextEdit),
        // txtSube/txtDepartman (MyButtonEdit), txtGorevi,
        // txtIseGirisTarihi/txtIstenCikisTarihi (MyDateEdit), txtMaas (MyParaEdit),
        // txtAciklama, tglDurum
    }
}
