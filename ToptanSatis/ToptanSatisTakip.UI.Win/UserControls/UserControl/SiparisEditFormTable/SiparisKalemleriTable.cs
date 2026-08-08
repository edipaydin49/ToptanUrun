// =============================================================================
// DOSYA   : SiparisKalemleriTable.cs
// KATMAN  : ToptanSatisTakip.UI.Win / UserControls / UserControl / SiparisEditFormTable
// AMAÇ    : SiparisEditForm içine gömülen kalem alt tablosu (BaseTablo türevi).
//           "Hareket Ekle" boş yeni satır ekler VE hemen ardından Stok seçim
//           listesini otomatik açar (SelectRepositoryFunctions.SecimiTetikle);
//           kullanıcı ayrıca F4'e basmak zorunda kalmaz. Stok seçilince
//           Birim/Fiyat/KDV varsayılanları otomatik doldurulur; Miktar/
//           Fiyat/İndirim/KDV değişince satır toplamı yeniden hesaplanır ve
//           SiparisEditForm'daki başlık toplamları (AraToplam/İndirimTutari/
//           GenelToplam) güncellenir.
// =============================================================================

using DevExpress.XtraGrid.Views.Base;
using System.Collections.Generic;
using System.Linq;
using ToptanSatisTakip.Bll.General;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.UI.Win.Forms.SiparisForms;
using ToptanSatisTakip.UI.Win.Functions;
using ToptanSatisTakip.UI.Win.UserControls.UserControl.Base;
using System.Windows.Forms;

namespace ToptanSatisTakip.UI.Win.UserControls.UserControl.SiparisEditFormTable
{
    public partial class SiparisKalemleriTable : BaseTablo
    {
        private bool _hesaplaniyor;

        public SiparisKalemleriTable()
        {
            InitializeComponent();

            Bll = new SiparisKalemleriiBll();
            Tablo = tablo;
            EventsLoad();

            colStokAdi.Sec(tablo, insUptNavigator.Navigator, repositoryStok, colStokId, sadeceStoguOlanlar: true);
        }

        protected internal override void Listele()
        {
            tablo.GridControl.DataSource = ((SiparisKalemleriiBll)Bll)
                .List(x => x.SiparisId == OwnerForm.id)
                .ToBindingList<SiparisKalemleriS>();

            ((SiparisEditForm)OwnerForm).ToplamlariGuncelle();
        }

        protected override void HareketEkle()
        {
            var source = tablo.DataController.ListSource;
            var row = new SiparisKalemleriS
            {
                SiparisId = OwnerForm.id,
                KdvSekli = KdvSekli.Dahil,
                SatirNo = tablo.DataRowCount,
                Insert = true
            };
            source.Add(row);

            tablo.Focus();
            tablo.RefleshDataSource();
            tablo.FocusedRowHandle = tablo.DataRowCount - 1;
            tablo.FocusedColumn = colStokAdi;
            ButtonEnabledDurumu(true);

            // Boş satır eklendikten hemen sonra Stok seçim listesini doğrudan
            // aç — kullanıcının ayrıca F4'e basmasına/"..." tıklamasına gerek
            // kalmasın.
            SelectRepositoryFunctions.SecimiTetikle();
        }

        protected override void HareketSil()
        {
            if (Tablo.DataRowCount == 0) return;
            if (Messages.SilMesaj("Sipariş Kalemi") != DialogResult.Yes) return;

            Tablo.GetRow<SiparisKalemleriS>().Delete = true;
            Tablo.RefleshDataSource();
            ButtonEnabledDurumu(true);
            ((SiparisEditForm)OwnerForm).ToplamlariGuncelle();
        }

        protected override void Tablo_CellValueChanged(object sender, CellValueChangedEventArgs e)
        {
            base.Tablo_CellValueChanged(sender, e);

            if (_hesaplaniyor) return;
            var satir = tablo.GetRow<SiparisKalemleriS>();
            if (satir == null) return;

            _hesaplaniyor = true;
            try
            {
                if (e.Column == colStokId && satir.StokId > 0)
                {
                    var stok = new StokBll().Single(FilterFunctions.Filter<Stok>(satir.StokId)) as StokS;
                    if (stok != null)
                    {
                        // Stok miktarı tükenmiş ürün siparişe eklenemez.
                        if (stok.StokMiktari <= 0)
                        {
                            Messages.UyariMesaji($"'{stok.StokAdi}' için stok miktarı tükenmiş — sipariş verilemez.");
                            tablo.SetRowCellValue(tablo.FocusedRowHandle, colStokId, null);
                            tablo.SetRowCellValue(tablo.FocusedRowHandle, colStokAdi, null);
                            return;
                        }

                        var cariId = ((SiparisEditForm)OwnerForm).SeciliCariId;
                        var fiyat = new FiyatListesiKalemleriBll().FiyatBul(cariId, satir.StokId, satir.Miktar)
                            ?? stok.SatisFiyati;

                        satir.BirimId = stok.BirimId;
                        satir.BirimFiyat = fiyat;
                        satir.KdvSekli = stok.KdvSekli;
                        satir.KdvOrani = stok.KdvOrani;
                        tablo.SetRowCellValue(tablo.FocusedRowHandle, colBirimAdi, stok.BirimAdi);
                        tablo.SetRowCellValue(tablo.FocusedRowHandle, colBirimFiyat, fiyat);
                        tablo.SetRowCellValue(tablo.FocusedRowHandle, colKdvOrani, stok.KdvOrani);
                    }
                }
                else if (e.Column == colMiktar && satir.StokId > 0)
                {
                    // Girilen miktar mevcut stok miktarını aşamaz.
                    var stok = new StokBll().Single(FilterFunctions.Filter<Stok>(satir.StokId)) as StokS;
                    if (stok != null && satir.Miktar > stok.StokMiktari)
                    {
                        Messages.UyariMesaji(
                            $"Girilen miktar ({satir.Miktar}), mevcut stok miktarını ({stok.StokMiktari}) aşıyor. "
                            + "Miktar stok miktarına düşürüldü.");
                        satir.Miktar = stok.StokMiktari;
                        tablo.SetRowCellValue(tablo.FocusedRowHandle, colMiktar, stok.StokMiktari);
                    }

                    // Kademeli fiyat listesi: miktar değiştikçe MinMiktar
                    // eşiğine göre uygun tier'a geçiş yapılmalı.
                    var cariId = ((SiparisEditForm)OwnerForm).SeciliCariId;
                    var fiyat = new FiyatListesiKalemleriBll().FiyatBul(cariId, satir.StokId, satir.Miktar);
                    if (fiyat.HasValue)
                    {
                        satir.BirimFiyat = fiyat.Value;
                        tablo.SetRowCellValue(tablo.FocusedRowHandle, colBirimFiyat, fiyat.Value);
                    }
                }

                SatirHesapla(satir);
                tablo.SetRowCellValue(tablo.FocusedRowHandle, colSatirToplami, satir.SatirToplami);
            }
            finally
            {
                _hesaplaniyor = false;
            }

            ((SiparisEditForm)OwnerForm).ToplamlariGuncelle();
        }

        /// <summary>
        /// Satır net tutarını ve KDV'li satır toplamını hesaplar.
        /// KdvSekli.Dahil ise fiyata KDV zaten dahildir; Haric ise KDV eklenir.
        /// </summary>
        private static void SatirHesapla(SiparisKalemleriS satir)
        {
            var net = satir.Miktar * satir.BirimFiyat * (1 - satir.IndirimOrani / 100m);
            satir.IndirimTutari = satir.Miktar * satir.BirimFiyat * satir.IndirimOrani / 100m;
            satir.SatirToplami = satir.KdvSekli == KdvSekli.Haric
                ? net * (1 + satir.KdvOrani / 100m)
                : net;
        }

        /// <summary>
        /// Kâr marjı erken uyarısı: satır fiyatı (BirimFiyat), Stok.AlisFiyati
        /// (güncel maliyet) altında ise kaydetmeden önce kullanıcıya sorar.
        /// AlisFiyati girilmemiş (0) stok kartları karşılaştırma dışı bırakılır
        /// — aksi halde her yeni ürün için gereksiz uyarı çıkar. Maliyetin
        /// altında satır yoksa (veya kullanıcı "Evet" derse) true döner.
        /// </summary>
        public bool KarMarjiUyarisiOnaylandiMi()
        {
            var satirlar = tablo.DataController.ListSource
                .Cast<SiparisKalemleriS>()
                .Where(x => !x.Delete && x.StokId > 0)
                .ToList();
            if (satirlar.Count == 0) return true;

            var stokBll = new StokBll();
            var altindaSatilanlar = new List<string>();

            foreach (var satir in satirlar)
            {
                var stok = stokBll.Single(FilterFunctions.Filter<Stok>(satir.StokId)) as StokS;
                if (stok == null || stok.AlisFiyati <= 0) continue;
                if (satir.BirimFiyat < stok.AlisFiyati)
                    altindaSatilanlar.Add(string.Format("{0} (Maliyet: {1:n2}, Satış: {2:n2})",
                        stok.StokAdi, stok.AlisFiyati, satir.BirimFiyat));
            }

            if (altindaSatilanlar.Count == 0) return true;

            return Messages.KarMarjiAltindaSatisMesaj(string.Join("\n", altindaSatilanlar)) == DialogResult.Yes;
        }

        /// <summary>Silinmemiş kalemlerin toplamı — SiparisEditForm.ToplamlariGuncelle() tarafından okunur.</summary>
        public decimal AraToplam()
            => tablo.DataController.ListSource.Cast<SiparisKalemleriS>().Where(x => !x.Delete).Sum(x => x.Miktar * x.BirimFiyat);

        public decimal IndirimTutariToplam()
            => tablo.DataController.ListSource.Cast<SiparisKalemleriS>().Where(x => !x.Delete).Sum(x => x.IndirimTutari);

        public decimal GenelToplam()
            => tablo.DataController.ListSource.Cast<SiparisKalemleriS>().Where(x => !x.Delete).Sum(x => x.SatirToplami);
    }
}
