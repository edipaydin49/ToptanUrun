// =============================================================================
// DOSYA   : SiparisEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / SiparisForms
// AMAÇ    : Sipariş kartı düzenleme formu. Başlık alanlarının altında,
//           serbestçe satır eklenip silinebilen bir kalem alt tablosu
//           (siparisKalemleriTable, BaseTablo türevi) barındırır (Stok/
//           Miktar/Birim Fiyat/İndirim/KDV, satır ve genel toplamlar
//           otomatik hesaplanır).
//
//           Kayıt akışı Rol/Yetki matrisiyle aynı desende: TEK "Kaydet"
//           butonuyla hem başlık hem kalemler birlikte kaydedilir
//           (EntityInsert/EntityUpdate → siparisKalemleriTable.Kaydet()).
//           Ayrı "Onayla" butonu SiparisBll.Onayla() ile durumu günceller.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using DevExpress.XtraBars;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;
using ToptanSatisTakip.UI.Win.Forms.BaseForms;
using ToptanSatisTakip.UI.Win.Forms.CariForms;
using ToptanSatisTakip.UI.Win.Forms.IrsaliyeForms;
using ToptanSatisTakip.UI.Win.Forms.PlasiyerForms;
using ToptanSatisTakip.UI.Win.Forms.SatisFaturaForms;
using ToptanSatisTakip.UI.Win.Forms.SubeForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.GeneralForms;
using ToptanSatisTakip.UI.Win.Show;
using ToptanSatisTakip.UI.Win.UserControls.Controls;

namespace ToptanSatisTakip.UI.Win.Forms.SiparisForms
{
    public partial class SiparisEditForm : BaseEditForm
    {
        public SiparisEditForm()
        {
            InitializeComponent();
            bll = new SiparisBll(this);
            kartTuru = KartTuru.Siparis;
            dataLayoutControl = myDataLayoutControl1;
            Text = "Sipariş Kartı";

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
                    oldEntity = new Siparis();
                    id = BaseIslemTuru.IdOlustur((Siparis)oldEntity);
                    txtSiparisNo.Text = ((SiparisBll)bll).YeniKodVer();
                    txtCari.Id = null; txtCari.EditValue = null;
                    txtPlasiyer.Id = null; txtPlasiyer.EditValue = null;
                    txtSube.Id = AnaForm.KullaniciSubeId;
                    txtSube.EditValue = AnaForm.KullaniciSubeId.HasValue ? AnaForm.KullaniciSubeAdi : null;
                    txtSiparisTarihi.DateTime = DateTime.Now;
                    txtTeslimTarihi.EditValue = null;
                    txtAciklama.Text = string.Empty;
                    txtDurum.Text = SiparisDurumu.Beklemede.ToName();
                }
                else
                {
                    oldEntity = ((SiparisBll)bll).Single(FilterFunctions.Filter<Siparis>(id));
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    NesneyiKontrollereBagla();
                }
                break;
            }

            TabloYukle();
        }

        protected override void TabloYukle()
        {
            siparisKalemleriTable.OwnerForm = this;
            siparisKalemleriTable.Yukle();
        }

        /// <summary>
        /// Kalem alt tablosundaki silinmemiş satırların toplamından başlıktaki
        /// salt-okunur AraToplam/İndirim Tutarı/Genel Toplam alanlarını günceller.
        /// siparisKalemleriTable.Tablo_CellValueChanged / HareketEkle / HareketSil
        /// / Listele içinden çağrılır.
        /// </summary>
        public void ToplamlariGuncelle()
        {
            txtAraToplam.Value = siparisKalemleriTable.AraToplam();
            txtIndirimTutari.Value = siparisKalemleriTable.IndirimTutariToplam();
            txtGenelToplam.Value = siparisKalemleriTable.GenelToplam();
        }

        /// <summary>
        /// Başlıkta seçili Cari'nin Id'si — siparisKalemleriTable, kalem
        /// satırına stok seçilince cariye özel Fiyat Listesi'ni bu Id ile arar.
        /// </summary>
        public long? SeciliCariId => txtCari.Id;

        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;
            var e = (SiparisS)oldEntity;
            txtSiparisNo.Text = e.Kod;
            txtCari.Id = e.CariId;
            txtCari.EditValue = e.CariAdi;
            txtPlasiyer.Id = e.PlasiyerId;
            txtPlasiyer.EditValue = e.PlasiyerAdi;
            txtSube.Id = e.SubeId;
            txtSube.EditValue = e.SubeAdi;
            txtSiparisTarihi.DateTime = e.SiparisTarihi;
            txtTeslimTarihi.EditValue = e.TeslimTarihi;
            txtAciklama.Text = e.Aciklama;
            txtDurum.Text = e.SiparisDurumu.ToName();
        }

        protected override void GuncelNesneOlustur()
        {
            currentEntity = new Siparis
            {
                Id = id,
                Kod = txtSiparisNo.Text,
                SiparisTarihi = txtSiparisTarihi.DateTime,
                TeslimTarihi = txtTeslimTarihi.EditValue as DateTime?,
                CariId = txtCari.Id ?? 0,
                PlasiyerId = txtPlasiyer.Id,
                SubeId = txtSube.Id ?? 0,
                SiparisDurumu = (oldEntity as Siparis)?.SiparisDurumu ?? SiparisDurumu.Beklemede,
                AraToplam = txtAraToplam.Value,
                IndirimTutari = txtIndirimTutari.Value,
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
                var entity = ShowListForms<CariListForm>.ShowDialogListForm(KartTuru.Cari, btn.Id);
                if (entity == null) return;
                btn.Id = entity.Id;
                btn.EditValue = ((CariL)entity).CariAdi;
            }
            else if (btn == txtPlasiyer)
            {
                var entity = ShowListForms<PlasiyerListForm>.ShowDialogListForm(KartTuru.Plasiyer, btn.Id);
                if (entity == null) return;
                btn.Id = entity.Id;
                var p = (PlasiyerL)entity;
                btn.EditValue = p.Adi + " " + p.Soyadi;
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
            if (siparisKalemleriTable.Tablo.DataController.ListSource
                    .Cast<SiparisKalemleriS>().Any(x => !x.Delete)) return true;
            Messages.UyariMesaji("En az bir sipariş kalemi giriniz.");
            return false;
        }

        protected override bool EntityInsert()
        {
            if (!KalemlerGecerliMi()) return false;
            if (!siparisKalemleriTable.KarMarjiUyarisiOnaylandiMi()) return false;
            return ((SiparisBll)bll).Insert(currentEntity, x => x.Kod == currentEntity.Kod)
                && siparisKalemleriTable.Kaydet();
        }

        /// <summary>
        /// Sevkiyat/fatura süreci başlamış (Kısmi Sevk Edildi/Tamamlandı) veya
        /// iptal edilmiş siparişler artık düzenlenemez — İrsaliye/Fatura'ya
        /// zaten aktarılmış kalemlerle Sipariş arasında tutarsızlık oluşmasın
        /// diye. Beklemede ve Onaylandı durumları serbesttir.
        /// </summary>
        private bool DuzenlemeKilitli()
        {
            var durum = (oldEntity as SiparisS)?.SiparisDurumu;
            return durum == SiparisDurumu.KismiSevkEdildi
                || durum == SiparisDurumu.Tamamlandi
                || durum == SiparisDurumu.IptalEdildi;
        }

        protected override bool EntityUpdate()
        {
            if (!KalemlerGecerliMi()) return false;

            if (DuzenlemeKilitli())
            {
                Messages.UyariMesaji("Bu sipariş sevk/fatura edilmiş veya iptal edilmiş — artık düzenlenemez.");
                return false;
            }

            if (!siparisKalemleriTable.KarMarjiUyarisiOnaylandiMi()) return false;

            return ((SiparisBll)bll).Update(oldEntity, currentEntity,
                    x => x.Kod == currentEntity.Kod && x.Id != currentEntity.Id)
                && siparisKalemleriTable.Kaydet();
        }

        protected internal override void ButonEnabledDurumu()
        {
            if (!isLoaded) return;

            GeneralFunctions.ButtonEnabledDurumu(
                btnYeni, btnKaydet, btnGeriAl, btnSil, oldEntity, currentEntity, siparisKalemleriTable.TableValueChanged);

            var kilitli = DuzenlemeKilitli();
            if (kilitli)
            {
                btnKaydet.Enabled = false;
                btnGeriAl.Enabled = false;
                btnSil.Enabled = false;
            }
            siparisKalemleriTable.Enabled = !kilitli;
        }

        // ── Onayla ───────────────────────────────────────────────────────────

        private void OnaylaTiklandi()
        {
            if (BaseIslemTuru == IslemTuru.EntityInsert)
            {
                Messages.UyariMesaji("Onaylamadan önce siparişi kaydediniz.");
                return;
            }

            if (!((SiparisBll)bll).Onayla(id, AnaForm.KullaniciId)) return;

            // DİKKAT: Onayla() sadece bu edit formunu Yukle() ile yeniliyordu —
            // refreshYapilacak=true HİÇ set edilmiyordu (bu alan normalde sadece
            // Kaydet()/EntityDelete() içinde set edilir). Sonuç: sipariş DB'de
            // gerçekten "Onaylandı" oluyordu ama arkadaki SiparisListForm grid'i
            // formu kapatana kadar HİÇ haberdar olmuyordu — kullanıcıya "durum
            // hâlâ Beklemede görünüyor" gibi görünüyordu (aslında liste bayattı).
            refreshYapilacak = true;

            Messages.BilgiMesaji("Sipariş onaylandı.");
            Yukle();
        }

        // ── İrsaliyeye / Faturaya Çevir ─────────────────────────────────────────
        //
        // Onaylanmış siparişin kalan (henüz sevk/fatura edilmemiş) miktarlarını
        // tek seferde bir İrsaliye veya Satış Faturasına kopyalar ve
        // SiparisKalemleri.SevkEdilen alanını günceller. Kısmi miktar seçimi
        // (bazı satırları/miktarları hariç tutma) bu ilk sürümde desteklenmiyor —
        // her çağrı, o anki kalan miktarın TAMAMINI dönüştürür. İrsaliyeden
        // Faturaya çevirme (ayrı bir akış) kapsam dışıdır.

        /// <summary>
        /// Cari'nin kayıtlı Adres bilgisini döndürür — İrsaliye/Fatura'ya
        /// dönüştürürken teslimat/fatura adresi otomatik doldurulur.
        /// </summary>
        private static string CariAdresGetir(long cariId)
        {
            return (new CariBll().Single(x => x.Id == cariId) as CariS)?.Adres;
        }

        private bool DonusturmeUygunMu()
        {
            if (BaseIslemTuru == IslemTuru.EntityInsert)
            {
                Messages.UyariMesaji("Dönüştürmeden önce siparişi kaydediniz.");
                return false;
            }

            switch (((SiparisS)oldEntity).SiparisDurumu)
            {
                case SiparisDurumu.Beklemede:
                    Messages.UyariMesaji("Dönüştürmeden önce siparişi onaylayınız.");
                    return false;
                case SiparisDurumu.Tamamlandi:
                    Messages.UyariMesaji("Bu sipariş tamamen sevk/fatura edilmiştir.");
                    return false;
                case SiparisDurumu.IptalEdildi:
                    Messages.UyariMesaji("İptal edilmiş sipariş dönüştürülemez.");
                    return false;
                default:
                    return true;
            }
        }

        /// <summary>
        /// Dönüştürülen kalemlerin SevkEdilen alanını Miktar'a tamamlar ve
        /// tüm kalemler tamamlandıysa Siparişi Tamamlandı, aksi halde Kısmi
        /// Sevk Edildi durumuna geçirir.
        /// </summary>
        private void SevkEdilenGuncelle(SiparisKalemleriiBll kalemBll, List<SiparisKalemleriS> donusturulenler)
        {
            var guncellenecek = donusturulenler.Select(k =>
            {
                k.SevkEdilen += k.KalanMiktar;
                return (BaseHareketEntity)k;
            }).ToList();
            kalemBll.Update(guncellenecek);

            var tumKalemler = kalemBll.List(x => x.SiparisId == id).Cast<SiparisKalemleriS>().ToList();
            var yeniDurum = tumKalemler.All(x => x.SevkEdilen >= x.Miktar)
                ? SiparisDurumu.Tamamlandi
                : SiparisDurumu.KismiSevkEdildi;

            using (var siparisBll = new SiparisBll())
                siparisBll.DurumGuncelle(id, yeniDurum);
        }

        private void IrsaliyeyeCevirTiklandi()
        {
            if (!DonusturmeUygunMu()) return;

            long yeniIrsaliyeId;
            using (var kalemBll = new SiparisKalemleriiBll())
            {
                var kalemler = kalemBll.List(x => x.SiparisId == id)
                    .Cast<SiparisKalemleriS>().Where(x => x.KalanMiktar > 0).ToList();

                if (!kalemler.Any())
                {
                    Messages.UyariMesaji("Sevk edilecek kalan miktarı olan kalem bulunamadı.");
                    return;
                }

                var siparis = (SiparisS)oldEntity;
                var irsaliye = new Irsaliye
                {
                    IrsaliyeTuru = IrsaliyeTuru.SatisIrsaliyesi,
                    IrsaliyeTarihi = DateTime.Now,
                    CariId = siparis.CariId,
                    SiparisId = id,
                    SubeId = siparis.SubeId,
                    // Teslimat adresi — Cari kartındaki kayıtlı adresten otomatik.
                    TeslimAdresi = CariAdresGetir(siparis.CariId),
                    Aciklama = $"{siparis.Kod} nolu siparişten oluşturuldu."
                };
                irsaliye.Id = IslemTuru.EntityInsert.IdOlustur(irsaliye);

                using (var irsBll = new IrsaliyeBll())
                {
                    irsaliye.Kod = irsBll.YeniKodVer();
                    if (!irsBll.Insert(irsaliye, x => x.Kod == irsaliye.Kod))
                    {
                        Messages.HataMesaji("İrsaliye oluşturulamadı.");
                        return;
                    }
                }

                var yeniKalemler = kalemler.Select((k, i) => (BaseHareketEntity)new IrsaliyeKalemleri
                {
                    IrsaliyeId = irsaliye.Id,
                    StokId = k.StokId,
                    BirimId = k.BirimId,
                    SatirNo = i + 1,
                    Miktar = k.KalanMiktar,
                    BirimFiyat = k.BirimFiyat,
                    Aciklama = k.Aciklama
                }).ToList();

                using (var irsKalemBll = new IrsaliyeKalemleriiBll())
                {
                    if (!irsKalemBll.Insert(yeniKalemler))
                    {
                        Messages.HataMesaji("İrsaliye kalemleri oluşturulamadı.");
                        return;
                    }
                }

                SevkEdilenGuncelle(kalemBll, kalemler);
                yeniIrsaliyeId = irsaliye.Id;
            }

            Messages.BilgiMesaji("İrsaliye oluşturuldu.");
            refreshYapilacak = true;
            ShowEditForms<IrsaliyeEditForm>.ShowDialogEditForms(yeniIrsaliyeId, true);

            // Sipariş formunu kapat — SiparisListForm.ShowEditFormDefault()
            // refreshYapilacak=true + bu Id ile grid'i yeniler ve dönüştürülen
            // (artık Kısmi Sevk Edildi/Tamamlandı durumundaki) satırı seçili
            // getirir. Formu açık bırakıp Yukle() ile içeride yenilemek,
            // liste ekranının hiç haberdar olmamasına (kapanmadığı için) yol
            // açıyordu.
            Close();
        }

        private void FaturayaCevirTiklandi()
        {
            if (!DonusturmeUygunMu()) return;

            long yeniFaturaId;
            using (var kalemBll = new SiparisKalemleriiBll())
            {
                var kalemler = kalemBll.List(x => x.SiparisId == id)
                    .Cast<SiparisKalemleriS>().Where(x => x.KalanMiktar > 0).ToList();

                if (!kalemler.Any())
                {
                    Messages.UyariMesaji("Faturalanacak kalan miktarı olan kalem bulunamadı.");
                    return;
                }

                var siparis = (SiparisS)oldEntity;
                var fatura = new SatisFatura
                {
                    FaturaTuru = FaturaTuru.SatisFaturasi,
                    FaturaTarihi = DateTime.Now,
                    CariId = siparis.CariId,
                    SiparisId = id,
                    PlasiyerId = siparis.PlasiyerId,
                    SubeId = siparis.SubeId,
                    KdvSekli = KdvSekli.Haric,
                    // Fatura adresi — Cari kartındaki kayıtlı adresten otomatik.
                    FaturaAdres = CariAdresGetir(siparis.CariId),
                    Aciklama = $"{siparis.Kod} nolu siparişten oluşturuldu."
                };
                fatura.Id = IslemTuru.EntityInsert.IdOlustur(fatura);

                // Satır KDV hesabı SatisFaturaKalemleriTable.SatirHesapla() ile birebir
                // aynı formülü kullanır — bkz. o sınıftaki açıklama.
                var yeniKalemler = new List<BaseHareketEntity>();
                decimal araToplam = 0, indirimToplam = 0, kdvHaricToplam = 0, kdvToplam = 0, genelToplam = 0;

                foreach (var k in kalemler)
                {
                    var brutTutar = k.KalanMiktar * k.BirimFiyat;
                    var net = brutTutar * (1 - k.IndirimOrani / 100m);
                    var indirimTutari = brutTutar * k.IndirimOrani / 100m;

                    decimal kdvHaricTutar, kdvTutari, satirToplami;
                    if (k.KdvSekli == KdvSekli.Haric)
                    {
                        kdvHaricTutar = net;
                        kdvTutari = net * k.KdvOrani / 100m;
                        satirToplami = kdvHaricTutar + kdvTutari;
                    }
                    else
                    {
                        satirToplami = net;
                        kdvHaricTutar = net / (1 + k.KdvOrani / 100m);
                        kdvTutari = net - kdvHaricTutar;
                    }

                    araToplam += brutTutar;
                    indirimToplam += indirimTutari;
                    kdvHaricToplam += kdvHaricTutar;
                    kdvToplam += kdvTutari;
                    genelToplam += satirToplami;

                    yeniKalemler.Add(new SatisFaturaKalemleri
                    {
                        FaturaId = fatura.Id,
                        StokId = k.StokId,
                        BirimId = k.BirimId,
                        Miktar = k.KalanMiktar,
                        BirimFiyat = k.BirimFiyat,
                        IndirimOrani = k.IndirimOrani,
                        IndirimTutari = indirimTutari,
                        KdvHaricTutar = kdvHaricTutar,
                        KdvTutari = kdvTutari,
                        SatirToplami = satirToplami,
                        KdvSekli = k.KdvSekli,
                        KdvOrani = k.KdvOrani
                    });
                }

                fatura.AraToplam = araToplam;
                fatura.IndirimTutari = indirimToplam;
                fatura.KdvHaricTutar = kdvHaricToplam;
                fatura.KdvTutari = kdvToplam;
                fatura.GenelToplam = genelToplam;

                using (var faturaBll = new SatisFaturaBll())
                {
                    fatura.Kod = faturaBll.YeniKodVer();
                    if (!faturaBll.Insert(fatura, AnaForm.KullaniciId))
                    {
                        Messages.HataMesaji("Fatura oluşturulamadı.");
                        return;
                    }
                }

                using (var faturaKalemBll = new SatisFaturaKalemleriiBll())
                {
                    if (!faturaKalemBll.Insert(yeniKalemler))
                    {
                        Messages.HataMesaji("Fatura kalemleri oluşturulamadı.");
                        return;
                    }
                }

                SevkEdilenGuncelle(kalemBll, kalemler);
                yeniFaturaId = fatura.Id;
            }

            Messages.BilgiMesaji("Fatura oluşturuldu.");
            refreshYapilacak = true;
            ShowEditForms<SatisFaturaEditForm>.ShowDialogEditForms(yeniFaturaId, true);

            // Sipariş formunu kapat — SiparisListForm.ShowEditFormDefault()
            // refreshYapilacak=true + bu Id ile grid'i yeniler ve dönüştürülen
            // (artık Kısmi Sevk Edildi/Tamamlandı durumundaki) satırı seçili
            // getirir.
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
        // siparisKalemleriTable (kalem alt tablosu, BaseTablo türevi),
        // btnOnayla, btnIrsaliyeyeCevir, btnFaturayaCevir
    }
}
