// =============================================================================
// DOSYA   : OdemeBilgileriBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Ödeme belgesi iş mantığı.
//           Faturalara bağlı çek, senet, havale gibi ödeme belgelerini yönetir.
//           Her belgenin tahsilat durumu ve kalan tutarı hesaplanır.
//           BelgeDurumu: Portföyde → Tahsilde → Tahsil Edildi / İade
// BAĞIMLI : SatisFatura, OdemeTuru, BankaHesap, Banka entity'lerine bağlıdır.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using ToptanSatisTakip.Bll.Base;
using ToptanSatisTakip.Bll.Interfaces;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Data.Contexts;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Bll.General
{
    /// <summary>
    /// Ödeme belgesi iş mantığı sınıfı.
    /// Tahsilat hesabı: Toplam Tutar - Tahsil Edilen - İade = Kalan
    /// Son hareket tarihi ve son işlem yeri makbuz hareketlerinden hesaplanır.
    /// </summary>
    public class OdemeBilgileriBll : BaseHareketBll<OdemeBilgileri, ToptanSatisContext>,
        IBaseHareketSelectBll<OdemeBilgileri>
    {
        /// <summary>
        /// Ödeme belgelerini filtre ile listeler.
        /// Her belge için tahsil, tahsilde, iade ve kalan tutarlar hesaplanır.
        /// </summary>
        public IEnumerable<BaseHareketEntity> List(Expression<Func<OdemeBilgileri, bool>> filter)
        {
            // Ödeme belgelerini makbuz hareketleriyle birlikte sorgula
            var liste = List(filter, x => new
            {
                // Belge üzerindeki tüm hareketleri grupla
                Toplamlar = x.MakbuzHareketleri
                    .GroupBy(y => y.OdemeBilgileriId)
                    .DefaultIfEmpty()
                    .Select(y => new
                    {
                        // Tahsil edilen: kasa/banka/mahsup işlemleri
                        Tahsil = y.Where(z =>
                            z.BelgeDurumu == BelgeDurumu.TahsilEtmeKasa ||
                            z.BelgeDurumu == BelgeDurumu.TahsilEtmeBanka ||
                            z.BelgeDurumu == BelgeDurumu.KismiTahsilEdildi ||
                            z.BelgeDurumu == BelgeDurumu.OdenmisOlarakIsaretleme ||
                            z.BelgeDurumu == BelgeDurumu.MahsupEtme)
                            .Select(z => z.IslemTutari).DefaultIfEmpty(0).Sum(),

                        // İade edilen: müşteriye geri iade
                        Iade = y.Where(z =>
                            z.BelgeDurumu == BelgeDurumu.MusteriyeGeriIade)
                            .Select(z => z.IslemTutari).DefaultIfEmpty(0).Sum(),

                        // Tahsilde: bankaya/avukata gönderilmiş, henüz tahsil edilmemiş
                        Tahsilde = y.Where(z =>
                            z.BelgeDurumu == BelgeDurumu.BankayaTahsileGonderme ||
                            z.BelgeDurumu == BelgeDurumu.CiroEtme ||
                            z.BelgeDurumu == BelgeDurumu.BlokeyeAlma ||
                            z.BelgeDurumu == BelgeDurumu.AvukataGonderme)
                            .Select(z => z.IslemTutari).DefaultIfEmpty(0).Sum()
                          - y.Where(z =>
                            z.BelgeDurumu == BelgeDurumu.BankaYoluylaTahsilEtme ||
                            z.BelgeDurumu == BelgeDurumu.BlokeCozumu ||
                            z.BelgeDurumu == BelgeDurumu.PortfoyeGeriIade ||
                            z.BelgeDurumu == BelgeDurumu.AvukatYoluylaTahsilEtme)
                            .Select(z => z.IslemTutari).DefaultIfEmpty(0).Sum(),

                        // Son belge durumu
                        BelgeDurumu = y.Any()
                            ? y.OrderByDescending(z => z.Id).FirstOrDefault().BelgeDurumu
                            : BelgeDurumu.Portfoyde,

                        SonHareketId = (int?)y.Max(z => z.Id),
                        SonHareketTarih = (DateTime?)y.OrderByDescending(z => z.Id)
                            .FirstOrDefault().Makbuz.Tarih,

                        // Son işlem yeri: kasa, banka veya cari hesabı
                        SonIslemYeri = y.OrderByDescending(z => z.Id).Select(z =>
                            z.Makbuz.KasaHesapId != null ? z.Makbuz.KasaHesap.KasaAdi :
                            z.Makbuz.BankaHesapId != null ? z.Makbuz.BankaHesap.HesapAdi :
                            z.Makbuz.CariHesapId != null ? z.Makbuz.CariHesap.CariAdi : null)
                            .FirstOrDefault()
                    }).FirstOrDefault(),
                OdemeBelgesi = x
            }).Select(x => new OdemeBilgileriL
            {
                Id = x.OdemeBelgesi.Id,
                FaturaId = x.OdemeBelgesi.FaturaId,
                OdemeTuruId = x.OdemeBelgesi.OdemeTuruId,
                OdemeTuruAdi = x.OdemeBelgesi.OdemeTuru.OdemeTuruAdi,
                OdemeTipi = x.OdemeBelgesi.OdemeTipi,
                BankaHesapId = x.OdemeBelgesi.BankaHesapId,
                BankaHesapAdi = x.OdemeBelgesi.BankaHesap != null
                    ? x.OdemeBelgesi.BankaHesap.HesapAdi : null,
                BlokeGunSayisi = x.OdemeBelgesi.BlokeGunSayisi,
                GirisTarihi = x.OdemeBelgesi.GirisTarihi,
                Vade = x.OdemeBelgesi.Vade,
                HesabaGecisTarihi = x.OdemeBelgesi.HesabaGecisTarihi,
                Tutar = x.OdemeBelgesi.Tutar,
                TaksitNo = x.OdemeBelgesi.TaksitNo,
                TakipNo = x.OdemeBelgesi.TakipNo,
                BankaId = x.OdemeBelgesi.BankaId,
                BankaAdi = x.OdemeBelgesi.Banka != null
                    ? x.OdemeBelgesi.Banka.BankaAdi : null,
                BankaSubeId = x.OdemeBelgesi.BankaSubeId,
                BankaSubeAdi = x.OdemeBelgesi.BankaSube != null
                    ? x.OdemeBelgesi.BankaSube.SubeAdi : null,
                BelgeNo = x.OdemeBelgesi.BelgeNo,
                HesapNo = x.OdemeBelgesi.HesapNo,
                AsilBorclu = x.OdemeBelgesi.AsilBorclu,
                Ciranta = x.OdemeBelgesi.Ciranta,
                TutarYazi = x.OdemeBelgesi.TutarYazi,
                VadeYazi = x.OdemeBelgesi.VadeYazi,
                Aciklama = x.OdemeBelgesi.Aciklama,
                // DTO'da tanımlı ama daha önce hiç doldurulmuyordu — fatura
                // üzerinden cari/şube/fatura no join'i eklendi.
                CariId = x.OdemeBelgesi.Fatura.CariId,
                SubeId = x.OdemeBelgesi.Fatura.SubeId,
                CariAdi = x.OdemeBelgesi.Fatura.Cari.CariAdi,
                SubeAdi = x.OdemeBelgesi.Fatura.Sube.SubeAdi,
                FaturaNo = x.OdemeBelgesi.Fatura.Kod,
                // Hesaplanan alanlar
                Tahsil = x.Toplamlar != null ? x.Toplamlar.Tahsil : 0,
                Tahsilde = x.Toplamlar != null ? x.Toplamlar.Tahsilde : 0,
                Iade = x.Toplamlar != null ? x.Toplamlar.Iade : 0,
                // Kalan = Tutar - (Tahsil + İade)
                Kalan = x.OdemeBelgesi.Tutar - (
                    x.Toplamlar != null ? x.Toplamlar.Tahsil + x.Toplamlar.Iade : 0),
                BelgeDurumu = x.Toplamlar != null
                    ? x.Toplamlar.BelgeDurumu : BelgeDurumu.Portfoyde,
                SonHareketId = x.Toplamlar != null ? x.Toplamlar.SonHareketId : null,
                SonHareketTarih = x.Toplamlar != null ? x.Toplamlar.SonHareketTarih : null,
                SonIslemYeri = x.Toplamlar != null ? x.Toplamlar.SonIslemYeri : null
            }).ToList();

            // Kullanıcının tek bakışta anlayabileceği özet durum — "Belge Durumu"
            // (son makbuz hareketinin ham enum değeri) ile karıştırılmasın diye
            // ayrı bir alan. DateTime.Today karşılaştırması LINQ to Entities'e
            // güvenilir çevrilmediğinden materialize olduktan sonra bellekte
            // hesaplanır (bkz. StokHareketleriBll.HareketTuruAdi ile aynı desen).
            foreach (var item in liste)
            {
                item.DurumAdi =
                    item.Kalan <= 0 ? "Ödendi" :
                    item.Tahsil > 0 ? "Kısmi Ödendi" :
                    item.Vade < DateTime.Today ? "Vadesi Geçti" :
                    "Bekliyor";
            }

            return liste;
        }

        /// <summary>
        /// Tek bir ödeme belgesinin bağlı olduğu fatura no + cari adını
        /// "Fatura No - Cari Adı" biçiminde döndürür.
        /// GecikmeAciklamalariEditForm'da salt okunur bilgi göstermek için kullanılır.
        /// </summary>
        public string CariFaturaBilgisiGetir(int odemeBilgileriId)
        {
            return List(x => x.Id == odemeBilgileriId,
                x => x.Fatura.Kod + " - " + x.Fatura.Cari.CariAdi)
                .FirstOrDefault();
        }
    }
}