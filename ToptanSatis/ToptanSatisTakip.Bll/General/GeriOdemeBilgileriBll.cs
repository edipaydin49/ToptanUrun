// =============================================================================
// DOSYA   : GeriOdemeBilgileriBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Geri ödeme (iade) iş mantığı.
//           Fazla tahsilat veya iade faturasına bağlı geri ödemeleri yönetir.
//           Kasa veya banka hesabından yapılan iade ödemelerini listeler.
//           GeriOdemeYap() ile SatisFaturaEditForm'daki "Geri Ödeme Yap"
//           butonundan (bkz. GeriOdemeYapForm) tetiklenir.
// BAĞIMLI : SatisFatura, BankaHesap, Kasa entity'lerine bağlıdır.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using ToptanSatisTakip.Bll.Base;
using ToptanSatisTakip.Bll.Interfaces;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Data.Contexts;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Bll.General
{
    /// <summary>
    /// Geri ödeme iş mantığı sınıfı.
    /// HesapTuru: Kasa → KasaAdi, Banka → BankaHesapAdi
    /// </summary>
    public class GeriOdemeBilgileriBll : BaseHareketBll<GeriOdemeBilgileri, ToptanSatisContext>,
        IBaseHareketSelectBll<GeriOdemeBilgileri>
    {
        /// <summary>
        /// Geri ödeme kayıtlarını filtre ile listeler.
        /// Fatura, cari ve hesap bilgileri join ile doldurulur.
        /// </summary>
        public IEnumerable<BaseHareketEntity> List(Expression<Func<GeriOdemeBilgileri, bool>> filter)
        {
            return List(filter, x => new GeriOdemeBilgileriL
            {
                Id = x.Id,
                FaturaId = x.FaturaId,
                FaturaNo = x.Fatura.Kod,
                CariAdi = x.Fatura.Cari.CariAdi,
                Tarih = x.Tarih,
                HesapTuru = x.HesapTuru,
                // Hesap adı: kasa veya banka hesabından biri doldurulur
                HesapAdi = x.KasaId != null
                    ? x.Kasa.KasaAdi
                    : x.BankaHesap != null ? x.BankaHesap.HesapAdi : null,
                Tutar = x.Tutar,
                BankaHesapId = x.BankaHesapId,
                KasaId = x.KasaId,
                Aciklama = x.Aciklama
            }).OrderByDescending(x => x.Tarih).ToList();
        }

        /// <summary>
        /// Bir cariye nakit/banka geri ödeme kaydı oluşturur, karşılığında
        /// muhasebe fişi (BORÇ 120 Alıcılar / ALACAK Kasa-Banka) keser VE
        /// ilgili Kasa/Banka Hareketleri defterine bir çıkış satırı ekler
        /// (MakbuzId=null — geri ödemenin arkasında gerçek bir Makbuz kaydı
        /// yoktur, bu yüzden KasaHareketleriBll/BankaHareketleriBll.
        /// BakiyeHesapla bu satırı İade türü olarak Çıkış sayar).
        /// </summary>
        /// <param name="geriOdeme">Kaydedilecek geri ödeme (FaturaId, Tarih, HesapTuru, KasaId/BankaHesapId, Tutar, Aciklama dolu olmalı)</param>
        /// <param name="cariId">Geri ödemenin yapıldığı cari — muhasebe fişinde kayıt altına alınır</param>
        /// <param name="subeId">İşlemin yapıldığı şube — muhasebe fişinde kayıt altına alınır</param>
        /// <param name="kullaniciId">İşlemi yapan kullanıcı Id — muhasebe fişinde kayıt altına alınır</param>
        /// <param name="faturaKodu">İlişkili faturanın kodu — muhasebe fişi açıklamasında kullanılır</param>
        public bool GeriOdemeYap(
            GeriOdemeBilgileri geriOdeme,
            long cariId,
            long subeId,
            long kullaniciId,
            string faturaKodu)
        {
            if (!InsertSingle(geriOdeme)) return false;

            using (var muhBll = new MuhasebeOtomasyonBll())
            {
                if (!muhBll.GeriOdemeYapildi(geriOdeme, cariId, subeId, kullaniciId, faturaKodu))
                    Messages.UyariMesaji(
                        "Geri ödeme kaydedildi ancak muhasebe fişi oluşturulamadı. " +
                        "Lütfen muhasebe fişlerini manuel kontrol ediniz.");
            }

            if (!KasaBankaHareketiOlustur(geriOdeme, kullaniciId, faturaKodu))
                Messages.UyariMesaji(
                    "Geri ödeme kaydedildi ancak kasa/banka hareketi oluşturulamadı. " +
                    "Lütfen kasa/banka hareketlerini manuel kontrol ediniz.");

            return true;
        }

        /// <summary>
        /// HesapTuru=Kasa ise KasaHareketleri, HesapTuru=Banka ise
        /// BankaHareketleri defterine MakbuzTuru.IadeMakbuzu türünde (çıkış)
        /// bir satır ekler. Diğer hesap türlerinde (Cari, Kredi Kartı vb.)
        /// hiçbir kasa/banka defteri etkilenmediğinden true döner.
        /// </summary>
        private static bool KasaBankaHareketiOlustur(
            GeriOdemeBilgileri geriOdeme, long kullaniciId, string faturaKodu)
        {
            var aciklama = "Geri Ödeme: " + faturaKodu;

            if (geriOdeme.HesapTuru == MakbuzHesapTuru.Kasa && geriOdeme.KasaId != null)
            {
                using (var kasaBll = new KasaHareketleriBll())
                {
                    return kasaBll.InsertSingle(new KasaHareketleri
                    {
                        KasaId = geriOdeme.KasaId.Value,
                        MakbuzId = null,
                        IslemTutari = geriOdeme.Tutar,
                        IslemTuru = MakbuzTuru.IadeMakbuzu,
                        IslemTarihi = geriOdeme.Tarih,
                        KullaniciId = kullaniciId,
                        Aciklama = aciklama
                    });
                }
            }

            if (geriOdeme.HesapTuru == MakbuzHesapTuru.Banka && geriOdeme.BankaHesapId != null)
            {
                using (var bankaBll = new BankaHareketleriBll())
                {
                    return bankaBll.InsertSingle(new BankaHareketleri
                    {
                        BankaHesapId = geriOdeme.BankaHesapId.Value,
                        MakbuzId = null,
                        IslemTutari = geriOdeme.Tutar,
                        IslemTuru = MakbuzTuru.IadeMakbuzu,
                        IslemTarihi = geriOdeme.Tarih,
                        KullaniciId = kullaniciId,
                        Aciklama = aciklama
                    });
                }
            }

            return true;
        }
    }
}