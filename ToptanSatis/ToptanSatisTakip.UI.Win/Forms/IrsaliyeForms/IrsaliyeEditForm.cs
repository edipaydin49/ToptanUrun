// =============================================================================
// DOSYA   : IrsaliyeEditForm.cs
// KATMAN  : ToptanSatisTakip.UI.Win / Forms / IrsaliyeForms
// AMAÇ    : İrsaliye kartı düzenleme formu. Başlık alanlarının altında,
//           serbestçe satır eklenip silinebilen bir sevk kalemi alt tablosu
//           (irsaliyeKalemleriTable, BaseTablo türevi) barındırır.
//           İrsaliye'de fiyat/KDV toplamı yoktur — salt sevkiyat belgesidir.
//           Başlık ve kalemler TEK Kaydet butonuyla birlikte kaydedilir.
//           btnFaturayaCevir: kaydedilmiş bir satış irsaliyesini, henüz
//           faturalandırılmadıysa, tek seferde bir Satış Faturasına çevirir.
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
using ToptanSatisTakip.UI.Win.Forms.SatisFaturaForms;
using ToptanSatisTakip.UI.Win.Forms.SubeForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.GeneralForms;
using ToptanSatisTakip.UI.Win.Show;
using ToptanSatisTakip.UI.Win.UserControls.Controls;

namespace ToptanSatisTakip.UI.Win.Forms.IrsaliyeForms
{
    public partial class IrsaliyeEditForm : BaseEditForm
    {
        public IrsaliyeEditForm() : this(false) { }

        /// <summary>
        /// donusturmedenGeldi = true ise (Sipariş → İrsaliye dönüştürme akışı)
        /// Kaydet/GeriAl, hiçbir alan değiştirilmeden de aktif açılır — bkz.
        /// BaseEditForm.KaydetBaslangictaAktif.
        /// </summary>
        public IrsaliyeEditForm(bool donusturmedenGeldi)
        {
            InitializeComponent();
            bll = new IrsaliyeBll(this);
            kartTuru = KartTuru.Irsaliye;
            dataLayoutControl = myDataLayoutControl1;
            Text = "İrsaliye Kartı";
            KaydetBaslangictaAktif = donusturmedenGeldi;
            txtSube.Properties.ReadOnly = AnaForm.KullaniciSubeId.HasValue;

            cmbIrsaliyeTuru.Properties.Items.Clear();
            foreach (var item in EnumFunctions.GetEnumList<IrsaliyeTuru>())
                cmbIrsaliyeTuru.Properties.Items.Add(item.Value);

            EventsLoad();
        }

        protected internal override void Yukle()
        {
            while (true)
            {
                if (BaseIslemTuru == IslemTuru.EntityInsert)
                {
                    oldEntity = new Irsaliye();
                    id = BaseIslemTuru.IdOlustur((Irsaliye)oldEntity);
                    txtIrsaliyeNo.Text = ((IrsaliyeBll)bll).YeniKodVer();
                    cmbIrsaliyeTuru.EditValue = IrsaliyeTuru.SatisIrsaliyesi.ToName();
                    txtCari.Id = null; txtCari.EditValue = null;
                    txtSube.Id = AnaForm.KullaniciSubeId;
                    txtSube.EditValue = AnaForm.KullaniciSubeId.HasValue ? AnaForm.KullaniciSubeAdi : null;
                    txtIrsaliyeTarihi.DateTime = DateTime.Now;
                    txtTeslimAdresi.Text = string.Empty;
                    txtAciklama.Text = string.Empty;
                    txtFaturaDurumu.Text = "Faturalanmadı";
                }
                else
                {
                    oldEntity = ((IrsaliyeBll)bll).Single(FilterFunctions.Filter<Irsaliye>(id));
                    if (oldEntity == null) { BaseIslemTuru = IslemTuru.EntityInsert; continue; }
                    NesneyiKontrollereBagla();
                }
                break;
            }

            TabloYukle();
        }

        protected override void TabloYukle()
        {
            irsaliyeKalemleriTable.OwnerForm = this;
            irsaliyeKalemleriTable.Yukle();
        }

        protected override void NesneyiKontrollereBagla()
        {
            if (oldEntity == null) return;
            var e = (IrsaliyeS)oldEntity;
            txtIrsaliyeNo.Text = e.Kod;
            cmbIrsaliyeTuru.EditValue = e.IrsaliyeTuru.ToName();
            txtCari.Id = e.CariId;
            txtCari.EditValue = e.CariAdi;
            txtSube.Id = e.SubeId;
            txtSube.EditValue = e.SubeAdi;
            txtIrsaliyeTarihi.DateTime = e.IrsaliyeTarihi;
            txtTeslimAdresi.Text = e.TeslimAdresi;
            txtAciklama.Text = e.Aciklama;
            txtFaturaDurumu.Text = e.FaturaId != null
                ? $"Faturalandı ({e.FaturaKodu})"
                : "Faturalanmadı";
        }

        protected override void GuncelNesneOlustur()
        {
            var irsaliyeTuruStr = cmbIrsaliyeTuru.EditValue?.ToString() ?? string.Empty;

            currentEntity = new Irsaliye
            {
                Id = id,
                Kod = txtIrsaliyeNo.Text,
                IrsaliyeTuru = irsaliyeTuruStr.GetEnum<IrsaliyeTuru>(),
                IrsaliyeTarihi = txtIrsaliyeTarihi.DateTime,
                CariId = txtCari.Id ?? 0,
                SiparisId = (oldEntity as Irsaliye)?.SiparisId,
                FaturaId = (oldEntity as Irsaliye)?.FaturaId,
                SubeId = txtSube.Id ?? 0,
                TeslimAdresi = txtTeslimAdresi.Text,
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
            else if (btn == txtSube)
            {
                if (AnaForm.KullaniciSubeId.HasValue) return;
                var entity = ShowListForms<SubeListForm>.ShowDialogListForm(KartTuru.Sube, btn.Id);
                if (entity == null) return;
                btn.Id = entity.Id;
                btn.EditValue = ((SubeL)entity).SubeAdi;
            }
        }

        private bool KalemlerGecerliMi()
        {
            if (irsaliyeKalemleriTable.Tablo.DataController.ListSource
                    .Cast<IrsaliyeKalemleriS>().Any(x => !x.Delete)) return true;
            Messages.UyariMesaji("En az bir irsaliye kalemi giriniz.");
            return false;
        }

        protected override bool EntityInsert()
        {
            if (!KalemlerGecerliMi()) return false;
            return ((IrsaliyeBll)bll).Insert(currentEntity, x => x.Kod == currentEntity.Kod)
                && irsaliyeKalemleriTable.Kaydet();
        }

        /// <summary>
        /// Bir kez faturaya dönüştürülmüş irsaliye artık düzenlenemez — o
        /// faturanın kalemleri, dönüştürme anındaki miktar/tutarların bir
        /// kopyası olarak zaten kaydedildi. İrsaliye kalemleri sonradan
        /// değiştirilirse, fatura ile irsaliye arasında (ve stok telafi
        /// hesabında) tutarsızlık oluşur.
        /// </summary>
        private bool DuzenlemeKilitli()
        {
            return (oldEntity as IrsaliyeS)?.FaturaId != null;
        }

        protected override bool EntityUpdate()
        {
            if (!KalemlerGecerliMi()) return false;

            if (DuzenlemeKilitli())
            {
                Messages.UyariMesaji("Bu irsaliye zaten bir faturaya dönüştürülmüş — artık düzenlenemez.");
                return false;
            }

            return ((IrsaliyeBll)bll).Update(oldEntity, currentEntity,
                    x => x.Kod == currentEntity.Kod && x.Id != currentEntity.Id)
                && irsaliyeKalemleriTable.Kaydet();
        }

        protected internal override void ButonEnabledDurumu()
        {
            if (!isLoaded) return;

            GeneralFunctions.ButtonEnabledDurumu(
                btnYeni, btnKaydet, btnGeriAl, btnSil, oldEntity, currentEntity, irsaliyeKalemleriTable.TableValueChanged);

            ZorlaKaydetAktifUygula();

            var kilitli = DuzenlemeKilitli();
            if (kilitli)
            {
                btnKaydet.Enabled = false;
                btnGeriAl.Enabled = false;
                btnSil.Enabled = false;
            }
            irsaliyeKalemleriTable.Enabled = !kilitli;
        }

        // ── Faturaya Çevir ───────────────────────────────────────────────────
        //
        // Sipariş ekranındaki "İrsaliyeye Çevir" / "Faturaya Çevir" ikilisi
        // AYNI sipariş kalemi havuzundan (KalanMiktar) besleniyor — biri
        // kullanıldığında diğeri için kalan miktar 0'a düşüyor. Yani "Sipariş
        // → İrsaliye → Fatura" zinciri o ekrandan KURULAMIYORDU: irsaliye
        // oluşturulduktan sonra faturayı YİNE Sipariş kartından denemek,
        // "Faturalanacak kalan miktarı olan kalem bulunamadı" hatasını verir
        // (kalemler zaten irsaliyeye aktarıldığı için gerçekten kalan yok).
        // Doğru akış, faturayı BU irsaliyeden türetmektir — o özellik hiç
        // yoktu, burada ekleniyor. Irsaliye.FaturaId alanı zaten bunun için
        // vardı (bkz. IrsaliyeBll.FaturasizIrsaliyeler) ama kullanan bir UI
        // hiç yazılmamıştı.

        private static string CariAdresGetir(long cariId)
        {
            return (new CariBll().Single(x => x.Id == cariId) as CariS)?.Adres;
        }

        /// <summary>
        /// İrsaliye'nin kendisinde Plasiyer alanı YOK (bkz. Irsaliye.cs) — bu
        /// bilgi sadece bağlı olduğu Sipariş'te tutulur. Faturaya çevirirken
        /// kaybolmaması için, varsa kaynak siparişten okunur.
        /// </summary>
        private static long? PlasiyerIdGetir(long? siparisId)
        {
            if (siparisId == null) return null;
            using (var siparisBll = new SiparisBll())
                return (siparisBll.Single(x => x.Id == siparisId.Value) as SiparisS)?.PlasiyerId;
        }

        private bool DonusturmeUygunMu()
        {
            if (BaseIslemTuru == IslemTuru.EntityInsert)
            {
                Messages.UyariMesaji("Dönüştürmeden önce irsaliyeyi kaydediniz.");
                return false;
            }

            var e = (IrsaliyeS)oldEntity;
            if (e.IrsaliyeTuru != IrsaliyeTuru.SatisIrsaliyesi)
            {
                Messages.UyariMesaji("Yalnızca satış irsaliyeleri faturaya dönüştürülebilir.");
                return false;
            }
            if (e.FaturaId != null)
            {
                Messages.UyariMesaji("Bu irsaliye zaten bir faturaya dönüştürülmüş.");
                return false;
            }
            return true;
        }

        private void FaturayaCevirTiklandi()
        {
            if (!DonusturmeUygunMu()) return;

            var irsaliye = (IrsaliyeS)oldEntity;

            List<IrsaliyeKalemleriS> kalemler;
            using (var kalemBll = new IrsaliyeKalemleriiBll())
                kalemler = kalemBll.List(x => x.IrsaliyeId == id).Cast<IrsaliyeKalemleriS>().ToList();

            if (!kalemler.Any())
            {
                Messages.UyariMesaji("Faturalanacak kalem bulunamadı.");
                return;
            }

            // İrsaliye kalemlerinde KDV/İndirim bilgisi tutulmaz (bkz.
            // IrsaliyeKalemleri.cs dosya başı açıklaması — salt sevkiyat
            // belgesi) — her satırın KDV Şekli/Oranı, o an Stok kartındaki
            // güncel değerden okunur.
            var stokIdler = kalemler.Select(k => k.StokId).Distinct().ToList();
            Dictionary<long, StokL> stoklar;
            using (var stokBllOku = new StokBll())
                stoklar = stokBllOku.List(x => stokIdler.Contains(x.Id)).Cast<StokL>().ToDictionary(x => x.Id);

            var fatura = new SatisFatura
            {
                FaturaTuru = FaturaTuru.SatisFaturasi,
                FaturaTarihi = DateTime.Now,
                CariId = irsaliye.CariId,
                SiparisId = irsaliye.SiparisId,
                PlasiyerId = PlasiyerIdGetir(irsaliye.SiparisId),
                SubeId = irsaliye.SubeId,
                KdvSekli = KdvSekli.Haric,
                FaturaAdres = CariAdresGetir(irsaliye.CariId),
                Aciklama = $"{irsaliye.Kod} nolu irsaliyeden oluşturuldu."
            };
            fatura.Id = IslemTuru.EntityInsert.IdOlustur(fatura);

            var yeniKalemler = new List<BaseHareketEntity>();
            decimal araToplam = 0, kdvHaricToplam = 0, kdvToplam = 0, genelToplam = 0;

            foreach (var k in kalemler)
            {
                if (!stoklar.TryGetValue(k.StokId, out var stok)) continue;

                var brutTutar = k.Miktar * k.BirimFiyat;
                decimal kdvHaricTutar, kdvTutari, satirToplami;
                if (stok.KdvSekli == KdvSekli.Haric)
                {
                    kdvHaricTutar = brutTutar;
                    kdvTutari = brutTutar * stok.KdvOrani / 100m;
                    satirToplami = kdvHaricTutar + kdvTutari;
                }
                else
                {
                    satirToplami = brutTutar;
                    kdvHaricTutar = brutTutar / (1 + stok.KdvOrani / 100m);
                    kdvTutari = brutTutar - kdvHaricTutar;
                }

                araToplam += brutTutar;
                kdvHaricToplam += kdvHaricTutar;
                kdvToplam += kdvTutari;
                genelToplam += satirToplami;

                yeniKalemler.Add(new SatisFaturaKalemleri
                {
                    FaturaId = fatura.Id,
                    StokId = k.StokId,
                    BirimId = k.BirimId,
                    Miktar = k.Miktar,
                    BirimFiyat = k.BirimFiyat,
                    IndirimOrani = 0,
                    IndirimTutari = 0,
                    KdvHaricTutar = kdvHaricTutar,
                    KdvTutari = kdvTutari,
                    SatirToplami = satirToplami,
                    KdvSekli = stok.KdvSekli,
                    KdvOrani = stok.KdvOrani
                });
            }

            fatura.AraToplam = araToplam;
            fatura.IndirimTutari = 0;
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

            // ÖNEMLİ: SatisFaturaKalemleriiBll.Insert() kendi başına da
            // Stok.StokMiktari'nı düşürür (her fatura, bağımsız bir sevkiyat
            // sayılır) — ama bu malzeme ZATEN bu irsaliye kaydedilirken
            // (IrsaliyeKalemleriiBll.Insert() içinde) stoktan düşürülmüştü.
            // Telafi edilmezse aynı sevkiyat için stok İKİ KEZ düşer.
            using (var stokBllTelafi = new StokBll())
            {
                foreach (var k in kalemler)
                {
                    var birimCarpani = StokBll.BirimCarpaniGetir(k.BirimId);
                    stokBllTelafi.StokMiktariGuncelle(k.StokId, k.Miktar * birimCarpani);
                }
            }

            using (var irsBll = new IrsaliyeBll())
                irsBll.FaturaBaglantisiGuncelle(id, fatura.Id);

            Messages.BilgiMesaji("Fatura oluşturuldu.");
            refreshYapilacak = true;
            ShowEditForms<SatisFaturaEditForm>.ShowDialogEditForms(fatura.Id, true);

            // İrsaliye formunu kapat — SiparisEditForm'daki aynı desende
            // olduğu gibi, IrsaliyeListForm.ShowEditFormDefault() grid'i
            // yeniler ve artık FaturaId dolu olan satırı seçili getirir.
            Close();
        }

        protected override void Button_ItemClick(object sender, ItemClickEventArgs e)
        {
            base.Button_ItemClick(sender, e);
            if (e.Item == btnFaturayaCevir) FaturayaCevirTiklandi();
        }

        // Designer: myDataLayoutControl1 (başlık alanları),
        // irsaliyeKalemleriTable (sevk kalemi alt tablosu, BaseTablo türevi),
        // btnFaturayaCevir
    }
}
