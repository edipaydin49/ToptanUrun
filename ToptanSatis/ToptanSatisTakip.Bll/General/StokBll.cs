// =============================================================================
// DOSYA   : StokBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Stok kartı iş mantığı.
//           Tayt ve pijama ürünlerinin stok kartlarını yönetir.
//           Paketleme bilgileri (PaketAdedi, CuvaldakiPaketAdedi) bu kartta tutulur.
//           Satış fiyatı, alış fiyatı ve KDV oranı buradan gelir.
//           Stok hareketleri StokHareketleriBll üzerinden takip edilir.
// BAĞIMLI : UrunGrubu, UrunKategorisi, Marka, Birim, OzelKod entity'lerine bağlıdır.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Windows.Forms;
using ToptanSatisTakip.Bll.Base;
using ToptanSatisTakip.Bll.Interfaces;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Bll.General
{
    /// <summary>
    /// Stok kartı iş mantığı sınıfı.
    /// Toptan satışta tayt ve pijama ürünlerinin tanımlandığı ana karttır.
    /// Tayt: Standart / S-M-L-XL beden, minimum 50'li paket
    /// Pijama: S-M-L-XL karışık beden, 12'li paket, ~45 paket/çuval
    /// </summary>
    public class StokBll : BaseGenelBll<Stok>, IBaseGenelBll, IBaseCommonBll
    {
        // Parametre almayan constructor — API katmanı için
        public StokBll() : base(KartTuru.Stok) { }

        // Control alan constructor — WinForms validation için
        public StokBll(Control ctrl) : base(ctrl, KartTuru.Stok) { }

        /// <summary>
        /// Tek stok kaydını düzenleme formuna uygun StokS DTO ile döndürür.
        /// Ürün grubu, kategori, marka, birim ve özel kod adları join ile doldurulur.
        /// </summary>
        public override BaseEntity Single(Expression<Func<Stok, bool>> filter)
        {
            var entity = BaseSingle(filter, x => new StokS
            {
                Id = x.Id,
                Kod = x.Kod,
                StokAdi = x.StokAdi,
                UrunGrubuId = x.UrunGrubuId,
                UrunGrubuAdi = x.UrunGrubu.UrunGrubuAdi,
                UrunKategorisiId = x.UrunKategorisiId,
                // Kategori yoksa boş string döner
                UrunKategorisiAdi = x.UrunKategorisi != null
                    ? x.UrunKategorisi.KategoriAdi : null,
                MarkaId = x.MarkaId,
                MarkaAdi = x.Marka != null ? x.Marka.MarkaAdi : null,
                BirimId = x.BirimId,
                BirimAdi = x.Birim.BirimAdi,
                IkincilBirimId = x.IkincilBirimId,
                // İkincil birim (çuval → paket dönüşümü için) yoksa boş
                IkincilBirimAdi = x.IkincilBirim != null
                    ? x.IkincilBirim.BirimAdi : null,
                UrunTuru = x.UrunTuru,
                PaketlemeTuru = x.PaketlemeTuru,
                // Paketteki adet: Tayt=50, Pijama=12
                PaketAdedi = x.PaketAdedi,
                // Çuvaldaki paket adedi: Pijama ~45
                CuvaldakiPaketAdedi = x.CuvaldakiPaketAdedi,
                AlisFiyati = x.AlisFiyati,
                SatisFiyati = x.SatisFiyati,
                KdvSekli = x.KdvSekli,
                KdvOrani = x.KdvOrani,
                Barkod = x.Barkod,
                // Kritik stok seviyesi — Azalan Malzemeler Raporu için
                KritikStokMiktari = x.KritikStokMiktari,
                StokMiktari = x.StokMiktari,
                VaryantId = x.VaryantId,
                VaryantAdi = x.Varyant != null ? x.Varyant.VaryantAdi : null,
                OzelKod1Id = x.OzelKod1Id,
                OzelKod1Adi = x.OzelKod1 != null ? x.OzelKod1.OzelKodAdi : null,
                OzelKod2Id = x.OzelKod2Id,
                OzelKod2Adi = x.OzelKod2 != null ? x.OzelKod2.OzelKodAdi : null,
                Aciklama = x.Aciklama,
                Durum = x.Durum
            });

            // Mevcut miktar — artık Stok.StokMiktari (kalıcı, Birim.Carpan ile
            // otomatik güncellenen) kolonundan doğrudan gelir. Eski davranış
            // (StokHareketleriBll.MevcutMiktarHesapla ile hareketlerden SUM)
            // birim çevrimini hesaba katmıyordu — bkz. Stok.cs StokMiktari
            // alanının doc yorumu.
            if (entity != null)
                entity.MevcutMiktar = entity.StokMiktari;

            return entity;
        }

        /// <summary>
        /// Stok listesini grid görünümüne uygun StokL DTO ile döndürür.
        /// Stok kodu ve adına göre sıralıdır. Mevcut Miktar, StokHareketleriBll
        /// ile TEK ek sorguda (satır başına değil) toplu hesaplanıp doldurulur.
        /// </summary>
        public override IEnumerable<BaseEntity> List(Expression<Func<Stok, bool>> filter)
        {
            var list = BaseList(filter, x => new StokL
            {
                Id = x.Id,
                Kod = x.Kod,
                StokAdi = x.StokAdi,
                UrunGrubuAdi = x.UrunGrubu.UrunGrubuAdi,
                UrunKategorisiAdi = x.UrunKategorisi != null
                    ? x.UrunKategorisi.KategoriAdi : null,
                MarkaAdi = x.Marka != null ? x.Marka.MarkaAdi : null,
                BirimAdi = x.Birim.BirimAdi,
                VaryantAdi = x.Varyant != null ? x.Varyant.VaryantAdi : null,
                UrunTuru = x.UrunTuru,
                PaketlemeTuru = x.PaketlemeTuru,
                PaketAdedi = x.PaketAdedi,
                CuvaldakiPaketAdedi = x.CuvaldakiPaketAdedi,
                AlisFiyati = x.AlisFiyati,
                SatisFiyati = x.SatisFiyati,
                KdvSekli = x.KdvSekli,
                KdvOrani = x.KdvOrani,
                Barkod = x.Barkod,
                OzelKod1Adi = x.OzelKod1 != null ? x.OzelKod1.OzelKodAdi : null,
                OzelKod2Adi = x.OzelKod2 != null ? x.OzelKod2.OzelKodAdi : null,
                Aciklama = x.Aciklama,
                // Kritik stok + durum — grid kolonları ve rapor filtresi için
                KritikStokMiktari = x.KritikStokMiktari,
                Durum = x.Durum,
                // Mevcut miktar — artık Stok.StokMiktari kolonundan doğrudan
                // (StokHareketleriBll üzerinden ek bir toplu sorguya gerek kalmadan).
                MevcutMiktar = x.StokMiktari
            }).OrderBy(x => x.Kod).ToList();

            return list;
        }

        /// <summary>
        /// Barkod ile stok kartını bulur.
        /// Barkod okuyucu ile hızlı ürün seçimi için kullanılır.
        /// </summary>
        /// <param name="barkod">Okunulan barkod değeri</param>
        public BaseEntity BarkodIleBul(string barkod)
        {
            return Single(x => x.Barkod == barkod && x.Durum);
        }

        /// <summary>
        /// Kritik stok seviyesinin (KritikStokMiktari) altına düşen aktif
        /// stokları, son 30 gün tüketim hızı ve önerilen sipariş miktarıyla
        /// birlikte döndürür — Sipariş Önerisi (reorder point) ekranı içindir.
        /// KritikStokMiktari = 0 olan kartlar takip dışıdır (bkz. Stok.cs).
        /// </summary>
        public IEnumerable<StokSiparisOnerisiL> SiparisOnerileri()
        {
            var tuketimHizlari = new StokHareketleriBll().TuketimHiziGetir();

            var kritikStoklar = BaseList(
                x => x.Durum && x.KritikStokMiktari > 0 && x.StokMiktari <= x.KritikStokMiktari,
                x => new
                {
                    x.Id,
                    x.Kod,
                    x.StokAdi,
                    x.BirimId,
                    BirimAdi = x.Birim.BirimAdi,
                    x.StokMiktari,
                    x.KritikStokMiktari,
                    x.AlisFiyati
                }).ToList();

            return kritikStoklar.Select(s =>
            {
                var tuketim = tuketimHizlari.TryGetValue(s.Id, out var t) ? t : 0;
                var hedefSeviye = s.KritikStokMiktari * 2;
                var oneri = Math.Max(hedefSeviye - s.StokMiktari, s.KritikStokMiktari);

                return new StokSiparisOnerisiL
                {
                    Id = s.Id,
                    Kod = s.Kod,
                    StokAdi = s.StokAdi,
                    BirimId = s.BirimId,
                    BirimAdi = s.BirimAdi,
                    MevcutMiktar = s.StokMiktari,
                    KritikStokMiktari = s.KritikStokMiktari,
                    Son30GunTuketim = tuketim,
                    OnerilenSiparisMiktari = Math.Ceiling(oneri),
                    AlisFiyati = s.AlisFiyati
                };
            }).OrderBy(x => x.StokAdi).ToList();
        }

        /// <summary>
        /// Ürün grubuna göre stok listesi döndürür.
        /// Fatura/sipariş formunda grup seçilince bu metot çağrılır.
        /// </summary>
        public IEnumerable<BaseEntity> GrubaGoreListele(long urunGrubuId)
        {
            return List(x => x.Durum && x.UrunGrubuId == urunGrubuId);
        }

        /// <summary>
        /// Ürün türüne göre stok listesi döndürür.
        /// Örn: sadece taytları veya sadece pijamaları listeler.
        /// </summary>
        public IEnumerable<BaseEntity> UrunTuruneGoreListele(UrunTuru urunTuru)
        {
            return List(x => x.Durum && x.UrunTuru == urunTuru);
        }

        /// <summary>
        /// Stok.StokMiktari'nı verilen fark kadar değiştirir — pozitif fark
        /// artış, negatif fark düşüm anlamına gelir. Fark, ÇAĞIRAN tarafça
        /// zaten Birim.Carpan ile çarpılmış (temel birim/Adet cinsine
        /// normalize edilmiş) olmalıdır — bkz. BirimCarpaniGetir().
        /// Satış faturası/irsaliye/satın alma/stok hareketi kaydı eklenirken
        /// veya silinirken çağrılır (SatisFaturaKalemleriiBll,
        /// IrsaliyeKalemleriiBll, SatinAlmaFaturaKalemleriBll,
        /// SatinAlmaIrsaliyeKalemleriBll, StokHareketleriBll).
        /// </summary>
        public void StokMiktariGuncelle(long stokId, decimal fark)
        {
            if (fark == 0) return;

            // EF6, SaveChanges() sırasında VARSAYILAN OLARAK entity'nin TÜM
            // [Required] alanlarını doğrular — bu sadece Id+StokMiktari dolu,
            // Kod/StokAdi boş bir "yarım" Stok nesnesiyle çağrıldığında
            // "Kod alanı gereklidir" / "StokAdi alanı gereklidir" hatasıyla
            // patlar (partial update sadece SQL UPDATE'in hangi KOLONLARI
            // göndereceğini kısıtlar, EF'in nesne doğrulamasını atlamaz).
            // Bu yüzden TÜM alanları dolu, GERÇEK kaydı çekip sadece
            // StokMiktari'nı bellekte değiştiriyoruz — doğrulama geçer,
            // Repository.Update(entity, fields) yine de SADECE StokMiktari
            // kolonunu UPDATE eder.
            var mevcut = BaseSingle(x => x.Id == stokId, x => x) as Stok;
            if (mevcut == null) return;

            mevcut.StokMiktari += fark;
            BasePartialUpdate(mevcut, new[] { "StokMiktari" });
        }

        /// <summary>
        /// Verilen BirimId'nin Carpan (dönüşüm çarpanı) değerini döndürür.
        /// Miktar (satırın kendi biriminde) x Carpan = StokMiktari'nda
        /// (temel birim/Adet cinsinde) karşılık gelen gerçek miktar.
        /// Örn: "Çuval" biriminin Carpan'ı 120 ise, 1 Çuval satışı
        /// StokMiktari'ndan 120 düşürür.
        /// </summary>
        public static decimal BirimCarpaniGetir(long birimId)
        {
            return (new BirimBll().Single(x => x.Id == birimId) as BirimS)?.Carpan ?? 1;
        }
    }
}