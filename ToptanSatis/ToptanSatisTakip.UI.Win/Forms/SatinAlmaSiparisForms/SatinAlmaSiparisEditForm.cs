// =============================================================================
// DOSYA   : SatinAlmaSiparisEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / SatinAlmaSiparisForms
// AMAÇ    : Satın alma sipariş kartı düzenleme formu. Başlık alanlarının
//           altında, serbestçe satır eklenip silinebilen bir kalem alt
//           tablosu (satinAlmaSiparisKalemleriTable, BaseTablo türevi)
//           barındırır. Satış tarafındaki SiparisEditForm'dan farkı:
//           Plasiyer yok, indirim/KDV yok — tek toplam alanı GenelToplam.
//
//           Kayıt akışı SiparisEditForm ile aynı desende: TEK "Kaydet"
//           butonuyla hem başlık hem kalemler birlikte kaydedilir.
//           Ayrı "Onayla" butonu SatinAlmaSiparisBll.Onayla() ile durumu
//           günceller.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using DevExpress.XtraBars;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Forms.CariForms;
using ToptanSatisTakip.UI.Win.Forms.SatinAlmaFaturaForms;
using ToptanSatisTakip.UI.Win.Forms.SatinAlmaIrsaliyeForms;
using ToptanSatisTakip.UI.Win.Forms.SubeForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.GeneralForms;
using ToptanSatisTakip.UI.Win.Show;
using ToptanSatisTakip.UI.Win.UserControls.Controls;

namespace ToptanSatisTakip.UI.Win.Forms.SatinAlmaSiparisForms
{
    public partial class SatinAlmaSiparisEditForm : BaseEditForm
    {
        public SatinAlmaSiparisEditForm()
        {
            InitializeComponent();
            bll = new SatinAlmaSiparisBll(this);
            kartTuru = KartTuru.SatinAlmaSiparis;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Satın Alma Sipariş Kartı";

            // Şubeye kilitli (yönetici olmayan) kullanıcı sadece kendi
            // şubesi adına sipariş girebilir — bkz. KullaniciEditForm ile
            // aynı desen. Yönetici (AnaForm.KullaniciSubeId == null) serbest.
            txtSube.Properties.ReadOnly = AnaForm.KullaniciSubeId.HasValue;

            EventsLoad();
        }

        protected internal override void Yukle()
        {
            while (true)
            {
                if (BaseIslemTuru == IslemTuru.EntityInsert)
                {
                    oldEntity = new SatinAlmaSiparis();
                    id = BaseIslemTuru.IdOlustur((SatinAlmaSiparis)oldEntity);
                    txtSiparisNo.Text = ((SatinAlmaSiparisBll)bll).YeniKodVer();
                    txtCari.Id = null; txtCari.EditValue = null;
                    txtSube.Id = AnaForm.KullaniciSubeId;
                    txtSube.EditValue = AnaForm.KullaniciSubeId.HasValue ? AnaForm.KullaniciSubeAdi : null;
                    txtSiparisTarihi.DateTime = DateTime.Now;
                    txtTeslimTarihi.EditValue = null;
                    txtGenelToplam.Value = 0;
                    txtAciklama.Text = string.Empty;
                }
                else
                {
                    oldEntity = ((SatinAlmaSiparisBll)bll).Single(FilterFunctions.Filter<SatinAlmaSiparis>(id));
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    NesneyiKontrollereBagla();
                }
                break;
            }

            TabloYukle();
        }

        protected override void TabloYukle()
        {
            satinAlmaSiparisKalemleriTable.OwnerForm = this;
            satinAlmaSiparisKalemleriTable.Yukle();
        }

        /// <summary>
        /// Kalem alt tablosundaki silinmemiş satırların toplamından
        /// başlıktaki salt-okunur GenelToplam alanını günceller.
        /// satinAlmaSiparisKalemleriTable.Tablo_CellValueChanged / HareketEkle
        /// / HareketSil / Listele içinden çağrılır.
        /// </summary>
        public void ToplamGuncelle()
        {
            txtGenelToplam.Value = satinAlmaSiparisKalemleriTable.GenelToplam();
        }

        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;
            var e = (SatinAlmaSiparisS)oldEntity;
            txtSiparisNo.Text = e.Kod;
            txtCari.Id = e.CariId;
            txtCari.EditValue = e.CariAdi;
            txtSube.Id = e.SubeId;
            txtSube.EditValue = e.SubeAdi;
            txtSiparisTarihi.DateTime = e.SiparisTarihi;
            txtTeslimTarihi.EditValue = e.TeslimTarihi;
            txtGenelToplam.Value = e.GenelToplam;
            txtAciklama.Text = e.Aciklama;
        }

        protected override void GuncelNesneOlustur()
        {
            currentEntity = new SatinAlmaSiparis
            {
                Id = id,
                Kod = txtSiparisNo.Text,
                SiparisTarihi = txtSiparisTarihi.DateTime,
                TeslimTarihi = txtTeslimTarihi.EditValue as DateTime?,
                CariId = txtCari.Id ?? 0,
                SubeId = txtSube.Id ?? 0,
                SiparisDurumu = (oldEntity as SatinAlmaSiparis)?.SiparisDurumu ?? SiparisDurumu.Beklemede,
                GenelToplam = txtGenelToplam.Value,
                Aciklama = txtAciklama.Text
            };
            ButonEnabledDurumu();
        }

        protected override void SecimYap(object sender)
        {
            if (!(sender is MyButtonEdit btn)) return;

            if (btn == txtCari)
            {
                // Not: Tedarikçi seçimi de diğer siparişlerde olduğu gibi
                // genel Cari listesinden yapılır (Musteri/Tedarikci ayrımı
                // CariBll.TedarikciListesi() ile raporlarda kullanılıyor,
                // seçim popup'ı satış Sipariş modülüyle aynı deseni izler).
                var entity = ShowListForms<CariListForm>.ShowDialogListForm(KartTuru.Cari, btn.Id);
                if (entity == null) return;
                btn.Id = entity.Id;
                btn.EditValue = ((CariL)entity).CariAdi;
            }
            else if (btn == txtSube)
            {
                if (AnaForm.KullaniciSubeId.HasValue) return;
                var entity = ShowListForms<SubeListForm>.ShowDialogListForm(KartTuru.Sube, btn.Id);
                if (entity == null) return;
                btn.Id = entity.Id;
                btn.EditValue = ((SubeL)entity).SubeAdi;
            }
        }

        // ── Kayıt ────────────────────────────────────────────────────────────

        private bool KalemlerGecerliMi()
        {
            if (satinAlmaSiparisKalemleriTable.Tablo.DataController.ListSource
                    .Cast<SatinAlmaSiparisKalemleriS>().Any(x => !x.Delete)) return true;
            Messages.UyariMesaji("En az bir satın alma sipariş kalemi giriniz.");
            return false;
        }

        protected override bool EntityInsert()
        {
            if (!KalemlerGecerliMi()) return false;
            return ((SatinAlmaSiparisBll)bll).Insert(currentEntity, x => x.Kod == currentEntity.Kod)
                && satinAlmaSiparisKalemleriTable.Kaydet();
        }

        /// <summary>
        /// Teslim/fatura süreci başlamış (Kısmi Sevk Edildi/Tamamlandı) veya
        /// iptal edilmiş siparişler artık düzenlenemez — İrsaliye/Fatura'ya
        /// zaten aktarılmış kalemlerle Sipariş arasında tutarsızlık oluşmasın
        /// diye. Beklemede ve Onaylandı durumları serbesttir. (bkz.
        /// SiparisEditForm.DuzenlemeKilitli — satış tarafındaki aynı desen.)
        /// </summary>
        private bool DuzenlemeKilitli()
        {
            var durum = (oldEntity as SatinAlmaSiparisS)?.SiparisDurumu;
            return durum == SiparisDurumu.KismiSevkEdildi
                || durum == SiparisDurumu.Tamamlandi
                || durum == SiparisDurumu.IptalEdildi;
        }

        protected override bool EntityUpdate()
        {
            if (!KalemlerGecerliMi()) return false;

            if (DuzenlemeKilitli())
            {
                Messages.UyariMesaji("Bu satın alma siparişi teslim/fatura edilmiş veya iptal edilmiş — artık düzenlenemez.");
                return false;
            }

            return ((SatinAlmaSiparisBll)bll).Update(oldEntity, currentEntity,
                    x => x.Kod == currentEntity.Kod && x.Id != currentEntity.Id)
                && satinAlmaSiparisKalemleriTable.Kaydet();
        }

        protected internal override void ButonEnabledDurumu()
        {
            if (!isLoaded) return;

            GeneralFunctions.ButtonEnabledDurumu(
                btnYeni, btnKaydet, btnGeriAl, btnSil, oldEntity, currentEntity, satinAlmaSiparisKalemleriTable.TableValueChanged);

            var kilitli = DuzenlemeKilitli();
            if (kilitli)
            {
                btnKaydet.Enabled = false;
                btnGeriAl.Enabled = false;
                btnSil.Enabled = false;
            }
            satinAlmaSiparisKalemleriTable.Enabled = !kilitli;
        }

        // ── Onayla ───────────────────────────────────────────────────────────

        private void OnaylaTiklandi()
        {
            if (BaseIslemTuru == IslemTuru.EntityInsert)
            {
                Messages.UyariMesaji("Onaylamadan önce siparişi kaydediniz.");
                return;
            }

            if (!((SatinAlmaSiparisBll)bll).Onayla(id, AnaForm.KullaniciId)) return;

            // bkz. SiparisEditForm.OnaylaTiklandi — refreshYapilacak set
            // edilmezse arkadaki liste ekranı formu kapatana kadar durumun
            // değiştiğinden haberdar olmuyordu.
            refreshYapilacak = true;

            Messages.BilgiMesaji("Satın alma siparişi onaylandı.");
            Yukle();
        }

        // ── İrsaliyeye / Faturaya Çevir ─────────────────────────────────────────
        //
        // Onaylanmış siparişin kalan (henüz teslim/fatura edilmemiş) miktarlarını
        // tek seferde bir Satın Alma İrsaliyesi veya Faturasına kopyalar ve
        // SatinAlmaSiparisKalemleri.TeslimEdilen alanını günceller. bkz.
        // SiparisEditForm — satış tarafındaki aynı desen (KDV/indirim yokluğu
        // dışında birebir).

        private bool DonusturmeUygunMu()
        {
            if (BaseIslemTuru == IslemTuru.EntityInsert)
            {
                Messages.UyariMesaji("Dönüştürmeden önce siparişi kaydediniz.");
                return false;
            }

            switch (((SatinAlmaSiparisS)oldEntity).SiparisDurumu)
            {
                case SiparisDurumu.Beklemede:
                    Messages.UyariMesaji("Dönüştürmeden önce siparişi onaylayınız.");
                    return false;
                case SiparisDurumu.Tamamlandi:
                    Messages.UyariMesaji("Bu sipariş tamamen teslim/fatura edilmiştir.");
                    return false;
                case SiparisDurumu.IptalEdildi:
                    Messages.UyariMesaji("İptal edilmiş sipariş dönüştürülemez.");
                    return false;
                default:
                    return true;
            }
        }

        /// <summary>
        /// Dönüştürülen kalemlerin TeslimEdilen alanını Miktar'a tamamlar ve
        /// tüm kalemler tamamlandıysa Siparişi Tamamlandı, aksi halde Kısmi
        /// Sevk Edildi durumuna geçirir.
        /// </summary>
        private void TeslimEdilenGuncelle(
            SatinAlmaSiparisKalemleriBll kalemBll, List<SatinAlmaSiparisKalemleriS> donusturulenler)
        {
            var guncellenecek = donusturulenler.Select(k =>
            {
                k.TeslimEdilen += k.KalanMiktar;
                return (BaseHareketEntity)k;
            }).ToList();
            kalemBll.Update(guncellenecek);

            var tumKalemler = kalemBll.List(x => x.SatinAlmaSiparisId == id)
                .Cast<SatinAlmaSiparisKalemleriS>().ToList();
            var yeniDurum = tumKalemler.All(x => x.TeslimEdilen >= x.Miktar)
                ? SiparisDurumu.Tamamlandi
                : SiparisDurumu.KismiSevkEdildi;

            using (var siparisBll = new SatinAlmaSiparisBll())
                siparisBll.DurumGuncelle(id, yeniDurum);
        }

        private void IrsaliyeyeCevirTiklandi()
        {
            if (!DonusturmeUygunMu()) return;

            long yeniIrsaliyeId;
            using (var kalemBll = new SatinAlmaSiparisKalemleriBll())
            {
                var kalemler = kalemBll.List(x => x.SatinAlmaSiparisId == id)
                    .Cast<SatinAlmaSiparisKalemleriS>().Where(x => x.KalanMiktar > 0).ToList();

                if (!kalemler.Any())
                {
                    Messages.UyariMesaji("Teslim alınacak kalan miktarı olan kalem bulunamadı.");
                    return;
                }

                var siparis = (SatinAlmaSiparisS)oldEntity;
                var irsaliye = new SatinAlmaIrsaliye
                {
                    IrsaliyeTarihi = DateTime.Now,
                    CariId = siparis.CariId,
                    SatinAlmaSiparisId = id,
                    SubeId = siparis.SubeId,
                    Aciklama = $"{siparis.Kod} nolu satın alma siparişinden oluşturuldu."
                };
                irsaliye.Id = IslemTuru.EntityInsert.IdOlustur(irsaliye);

                using (var irsBll = new SatinAlmaIrsaliyeBll())
                {
                    irsaliye.Kod = irsBll.YeniKodVer();
                    if (!irsBll.Insert(irsaliye, x => x.Kod == irsaliye.Kod))
                    {
                        Messages.HataMesaji("Satın alma irsaliyesi oluşturulamadı.");
                        return;
                    }
                }

                var yeniKalemler = kalemler.Select(k => (BaseHareketEntity)new SatinAlmaIrsaliyeKalemleri
                {
                    SatinAlmaIrsaliyeId = irsaliye.Id,
                    StokId = k.StokId,
                    BirimId = k.BirimId,
                    Miktar = k.KalanMiktar,
                    BirimFiyat = k.BirimFiyat
                }).ToList();

                using (var irsKalemBll = new SatinAlmaIrsaliyeKalemleriBll())
                {
                    if (!irsKalemBll.Insert(yeniKalemler))
                    {
                        Messages.HataMesaji("Satın alma irsaliyesi kalemleri oluşturulamadı.");
                        return;
                    }
                }

                TeslimEdilenGuncelle(kalemBll, kalemler);
                yeniIrsaliyeId = irsaliye.Id;
            }

            Messages.BilgiMesaji("Satın alma irsaliyesi oluşturuldu.");
            refreshYapilacak = true;
            ShowEditForms<SatinAlmaIrsaliyeEditForm>.ShowDialogEditForms(yeniIrsaliyeId, true);
            Close();
        }

        private void FaturayaCevirTiklandi()
        {
            if (!DonusturmeUygunMu()) return;

            long yeniFaturaId;
            using (var kalemBll = new SatinAlmaSiparisKalemleriBll())
            {
                var kalemler = kalemBll.List(x => x.SatinAlmaSiparisId == id)
                    .Cast<SatinAlmaSiparisKalemleriS>().Where(x => x.KalanMiktar > 0).ToList();

                if (!kalemler.Any())
                {
                    Messages.UyariMesaji("Faturalanacak kalan miktarı olan kalem bulunamadı.");
                    return;
                }

                var siparis = (SatinAlmaSiparisS)oldEntity;
                var fatura = new SatinAlmaFatura
                {
                    FaturaTarihi = DateTime.Now,
                    CariId = siparis.CariId,
                    SatinAlmaSiparisId = id,
                    SubeId = siparis.SubeId,
                    KdvSekli = KdvSekli.Haric,
                    Aciklama = $"{siparis.Kod} nolu satın alma siparişinden oluşturuldu."
                };
                fatura.Id = IslemTuru.EntityInsert.IdOlustur(fatura);

                // SatinAlmaSiparisKalemleri KDV bilgisi taşımaz (bkz. dosya
                // başı notu) — güncel KDV oranı Stok kartından okunur.
                var yeniKalemler = new List<BaseHareketEntity>();
                decimal genelToplam = 0, kdvToplam = 0;

                foreach (var k in kalemler)
                {
                    var stok = new StokBll().Single(x => x.Id == k.StokId) as StokS;
                    var kdvOrani = stok?.KdvOrani ?? 0;

                    var netTutar = k.KalanMiktar * k.BirimFiyat;
                    var kdvTutari = netTutar * kdvOrani / 100m;
                    var satirToplami = netTutar + kdvTutari;

                    genelToplam += satirToplami;
                    kdvToplam += kdvTutari;

                    yeniKalemler.Add(new SatinAlmaFaturaKalemleri
                    {
                        SatinAlmaFaturaId = fatura.Id,
                        StokId = k.StokId,
                        BirimId = k.BirimId,
                        Miktar = k.KalanMiktar,
                        BirimFiyat = k.BirimFiyat,
                        KdvOrani = kdvOrani,
                        KdvTutari = kdvTutari,
                        SatirToplami = satirToplami
                    });
                }

                fatura.GenelToplam = genelToplam;
                fatura.KdvTutari = kdvToplam;

                using (var faturaBll = new SatinAlmaFaturaBll())
                {
                    fatura.Kod = faturaBll.YeniKodVer();
                    if (!faturaBll.Insert(fatura, AnaForm.KullaniciId))
                    {
                        Messages.HataMesaji("Satın alma faturası oluşturulamadı.");
                        return;
                    }
                }

                using (var faturaKalemBll = new SatinAlmaFaturaKalemleriBll())
                {
                    if (!faturaKalemBll.Insert(yeniKalemler))
                    {
                        Messages.HataMesaji("Satın alma fatura kalemleri oluşturulamadı.");
                        return;
                    }
                }

                TeslimEdilenGuncelle(kalemBll, kalemler);
                yeniFaturaId = fatura.Id;
            }

            Messages.BilgiMesaji("Satın alma faturası oluşturuldu.");
            refreshYapilacak = true;
            ShowEditForms<SatinAlmaFaturaEditForm>.ShowDialogEditForms(yeniFaturaId, true);
            Close();
        }

        protected override void Button_ItemClick(object sender, ItemClickEventArgs e)
        {
            base.Button_ItemClick(sender, e);
            if (e.Item == btnOnayla) OnaylaTiklandi();
            else if (e.Item == btnIrsaliyeyeCevir) IrsaliyeyeCevirTiklandi();
            else if (e.Item == btnFaturayaCevir) FaturayaCevirTiklandi();
        }

        // Designer: myDataLayoutControl1 (başlık alanları),
        // satinAlmaSiparisKalemleriTable (kalem alt tablosu, BaseTablo türevi),
        // btnOnayla, btnIrsaliyeyeCevir, btnFaturayaCevir
    }
}
