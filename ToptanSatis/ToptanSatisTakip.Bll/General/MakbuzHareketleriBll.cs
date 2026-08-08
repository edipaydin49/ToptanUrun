// =============================================================================
// DOSYA   : MakbuzHareketleriBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Makbuz hareketi iş mantığı.
//           Ödeme belgeleri (çek, senet vb.) üzerindeki tahsilat adımlarını yönetir.
//           Her hareket: belgenin hangi aşamada olduğunu (BelgeDurumu) gösterir.
//           EskiSube/YeniSube ile belgenin hangi şubede olduğu takip edilir.
// BAĞIMLI : Makbuz, OdemeBilgileri, Kullanici, Sube entity'lerine bağlıdır.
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
    /// Makbuz hareketi iş mantığı sınıfı.
    /// Çek/Senet portföy takibi: Portföyde → Tahsile Gönderme → Tahsil Etme
    /// </summary>
    public class MakbuzHareketleriBll : BaseHareketBll<MakbuzHareketleri, ToptanSatisContext>,
        IBaseHareketSelectBll<MakbuzHareketleri>
    {
        /// <summary>
        /// Makbuz hareketlerini filtre ile listeler.
        /// Tüm belge detayları ve tahsilat bilgileri join ile doldurulur.
        /// </summary>
        public IEnumerable<BaseHareketEntity> List(Expression<Func<MakbuzHareketleri, bool>> filter)
        {
            return List(filter, x => new MakbuzHareketleriL
            {
                Id = x.Id,
                MakbuzId = x.MakbuzId,
                MakbuzNo = x.Makbuz.Kod,
                OdemeBilgileriId = x.OdemeBilgileriId,
                CariAdi = x.OdemeBilgileri.Fatura.Cari.CariAdi,
                CariKodu = x.OdemeBilgileri.Fatura.Cari.Kod,
                SubeAdi = x.Makbuz.Sube.SubeAdi,
                OdemeTuruAdi = x.OdemeBilgileri.OdemeTuru.OdemeTuruAdi,
                OdemeTipi = x.OdemeBilgileri.OdemeTipi,
                TakipNo = x.OdemeBilgileri.TakipNo,
                GirisTarihi = x.OdemeBilgileri.GirisTarihi,
                Vade = x.OdemeBilgileri.Vade,
                Tutar = x.OdemeBilgileri.Tutar,
                IslemOncesiTutar = x.IslemOncesiTutar,
                IslemTutari = x.IslemTutari,
                BelgeDurumu = x.BelgeDurumu,
                BankaHesapAdi = x.OdemeBilgileri.BankaHesap != null
                    ? x.OdemeBilgileri.BankaHesap.HesapAdi : null,
                BankaAdi = x.OdemeBilgileri.Banka != null
                    ? x.OdemeBilgileri.Banka.BankaAdi : null,
                BankaSubeAdi = x.OdemeBilgileri.BankaSube != null
                    ? x.OdemeBilgileri.BankaSube.SubeAdi : null,
                BelgeNo = x.OdemeBilgileri.BelgeNo,
                HesapNo = x.OdemeBilgileri.HesapNo,
                AsilBorclu = x.OdemeBilgileri.AsilBorclu,
                Ciranta = x.OdemeBilgileri.Ciranta,
                IslemTarihi = x.Makbuz.Tarih,
                KullaniciAdi = x.Kullanici.Adi + " " + x.Kullanici.Soyadi,
                SonHareketId = null,
                SonHareketTarihi = null,
                SonIslemYeri = null
            }).OrderByDescending(x => x.IslemTarihi).ToList();
        }

        /// <summary>
        /// Belge durumu değiştiren bir Makbuz hareketi oluşturur: önce Makbuz
        /// başlığını, sonra ona bağlı MakbuzHareketleri satırını kaydeder.
        /// Para hareketi doğuran aksiyonlarda (Tahsil Etme Kasa/Banka) muhasebe
        /// otomasyonu tetiklenir (MakbuzBll.Insert(makbuz, kullaniciId)); durum
        /// işaretleyici aksiyonlarda (Bankaya/Avukata Gönderme, Bloke vb.)
        /// muhasebe fişi/kasa hareketi oluşturulmadan düz kayıt yapılır.
        /// </summary>
        public bool HareketOlustur(Makbuz makbuz, int odemeBilgileriId, BelgeDurumu yeniDurum,
            decimal islemOncesiTutar, decimal islemTutari, long kullaniciId,
            long eskiSubeId, long? yeniSubeId, bool muhasebeOtomasyonu)
        {
            bool kaydedildi;
            using (var makbuzBll = new MakbuzBll())
            {
                kaydedildi = muhasebeOtomasyonu
                    ? makbuzBll.Insert(makbuz, kullaniciId)
                    : makbuzBll.Insert(makbuz);
            }

            if (!kaydedildi) return false;

            return InsertSingle(new MakbuzHareketleri
            {
                MakbuzId = makbuz.Id,
                OdemeBilgileriId = odemeBilgileriId,
                IslemOncesiTutar = islemOncesiTutar,
                IslemTutari = islemTutari,
                BelgeDurumu = yeniDurum,
                KullaniciId = kullaniciId,
                EskiSubeId = eskiSubeId,
                YeniSubeId = yeniSubeId
            });
        }
    }
}