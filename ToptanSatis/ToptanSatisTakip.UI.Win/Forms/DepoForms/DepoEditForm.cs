using System.Drawing;
using System.Globalization;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Forms.KonumSecForms;
using ToptanSatisTakip.UI.Win.Forms.SubeForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.Show;
using ToptanSatisTakip.UI.Win.UserControls.Controls;

namespace ToptanSatisTakip.UI.Win.Forms.DepoForms
{
    public partial class DepoEditForm : BaseEditForm
    {
        // Harita üzerinden seçilen konum — txtKonum sadece görüntü metnini
        // ("39.123456, 35.123456") tutar, gerçek değerler burada saklanır
        // (KonumEditForm PİLOT özelliği — bkz. o formun dosya başı yorumu).
        private double? _secilenEnlem;
        private double? _secilenBoylam;

        public DepoEditForm()
        {
            InitializeComponent();
            bll = new DepoBll(this);
            kartTuru = KartTuru.Depo;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Depo Kartı";
            EventsLoad();
        }

        protected internal override void Yukle()
        {
            while (true)
            {
                if (BaseIslemTuru == IslemTuru.EntityInsert)
                {
                    oldEntity = new Depo();
                    id = BaseIslemTuru.IdOlustur((Depo)oldEntity);
                    txtKod.Text = ((DepoBll)bll).YeniKodVer();
                    tglDurum.IsOn = true;
                    txtDepoAdi.Text = string.Empty;
                    txtAciklama.Text = string.Empty;
                    txtSubeAdi.Id = null;
                    txtSubeAdi.EditValue = null;
                    _secilenEnlem = null;
                    _secilenBoylam = null;
                    KonumGorseliGuncelle();
                }
                else
                {
                    oldEntity = ((DepoBll)bll).Single(FilterFunctions.Filter<Depo>(id));
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    NesneyiKontrollereBagla();
                }
                break;
            }
        }

        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;
            // DepoBll.Single() DepoS döndürür — Sube navigation property EF
            // projeksiyonunda hiç doldurulmaz (her zaman null), join edilen
            // isim SubeAdi alanındadır.
            var e = (DepoS)oldEntity;
            txtKod.Text = e.Kod;
            txtDepoAdi.Text = e.DepoAdi;
            txtAciklama.Text = e.Aciklama;
            txtSubeAdi.Id = e.SubeId;
            txtSubeAdi.EditValue = e.SubeAdi;
            tglDurum.IsOn = e.Durum;

            _secilenEnlem = e.Enlem;
            _secilenBoylam = e.Boylam;
            KonumGorseliGuncelle();
        }

        /// <summary>
        /// txtKonum'un metnini ve rengini _secilenEnlem/_secilenBoylam'a göre
        /// günceller — konum seçilmişse koyu renkle koordinat, seçilmemişse
        /// gri/italik "Konum seçilmedi" uyarısı gösterilir (kartı açan
        /// kullanıcı konum bilgisinin dolu/boş olduğunu tek bakışta ayırt
        /// edebilsin diye).
        /// </summary>
        private void KonumGorseliGuncelle()
        {
            if (_secilenEnlem.HasValue && _secilenBoylam.HasValue)
            {
                txtKonum.EditValue = string.Format(CultureInfo.InvariantCulture,
                    "📍 {0:0.000000}, {1:0.000000}", _secilenEnlem, _secilenBoylam);
                txtKonum.Properties.Appearance.ForeColor = Color.DarkGreen;
                txtKonum.Properties.Appearance.FontStyleDelta = FontStyle.Bold;
            }
            else
            {
                txtKonum.EditValue = "Konum seçilmedi";
                txtKonum.Properties.Appearance.ForeColor = Color.Gray;
                txtKonum.Properties.Appearance.FontStyleDelta = FontStyle.Italic;
            }
            txtKonum.Properties.Appearance.Options.UseForeColor = true;
            txtKonum.Properties.Appearance.Options.UseFont = true;
        }

        protected override void GuncelNesneOlustur()
        {
            currentEntity = new Depo
            {
                Id = id,
                Kod = txtKod.Text,
                DepoAdi = txtDepoAdi.Text,
                Aciklama = txtAciklama.Text,
                SubeId = txtSubeAdi.Id ?? 0,
                Durum = tglDurum.IsOn,
                Enlem = _secilenEnlem,
                Boylam = _secilenBoylam
            };
            ButonEnabledDurumu();
        }

        protected override void SecimYap(object sender)
        {
            if (!(sender is MyButtonEdit btn)) return;
            if (btn == txtSubeAdi)
            {
                var entity = ShowListForms<SubeListForm>
                    .ShowDialogListForm(KartTuru.Sube, txtSubeAdi.Id);
                if (entity == null) return;
                txtSubeAdi.Id = entity.Id;
                txtSubeAdi.EditValue = ((SubeL)entity).SubeAdi;
            }
            else if (btn == txtKonum)
            {
                // KonumEditForm PİLOT özelliği — bkz. o formun dosya başı yorumu
                // (WebView2 NuGet paketi kurulu olmalı, internet gerektirir).
                using (var frm = new KonumEditForm(_secilenEnlem, _secilenBoylam))
                {
                    if (frm.ShowDialog(this) != System.Windows.Forms.DialogResult.OK) return;

                    _secilenEnlem = frm.SecilenEnlem;
                    _secilenBoylam = frm.SecilenBoylam;
                    KonumGorseliGuncelle();
                    GuncelNesneOlustur();
                }
            }
        }

        protected override bool EntityInsert()
            => ((DepoBll)bll).Insert(currentEntity, x => x.Kod == currentEntity.Kod);

        protected override bool EntityUpdate()
            => ((DepoBll)bll).Update(oldEntity, currentEntity,
                x => x.Kod == currentEntity.Kod && x.Id != currentEntity.Id);

        // Designer: myDataLayoutControl1, txtKod, txtDepoAdi,
        // txtSube (MyButtonEdit), txtAciklama, tglDurum
    }
}