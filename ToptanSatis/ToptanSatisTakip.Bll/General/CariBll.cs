// =============================================================================
// DOSYA   : CariBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Cari kartı iş mantığı.
//           Müşteri, tedarikçi ve acente gibi tüm ticari muhatapları yönetir.
//           Toptan satış projesinde en kritik kartlardan biridir.
//           Sipariş, fatura, makbuz ve ödeme belgeleri cari kartına bağlıdır.
//           Kredi limiti kontrolü bu sınıf üzerinden yapılır.
// BAĞIMLI : Plasiyer, Bolge, OzelKod entity'lerine bağlıdır.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Windows.Forms;
using ToptanSatisTakip.Bll.Base;
using ToptanSatisTakip.Bll.Functions;
using ToptanSatisTakip.Bll.Interfaces;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Bll.General
{
    /// <summary>
    /// Cari kartı iş mantığı sınıfı.
    /// Müşteri (CariTuru.Musteri), tedarikçi (CariTuru.Tedarikci)
    /// ve her ikisi olan cariler tek tabloda tutulur.
    /// CariTuru filtresiyle ayrımı yapılır.
    /// </summary>
    public class CariBll : BaseGenelBll<Cari>, IBaseGenelBll, IBaseCommonBll
    {
        // Parametre almayan constructor — API katmanı için
        public CariBll() : base(KartTuru.Cari) { }

        // Control alan constructor — WinForms validation için
        public CariBll(Control ctrl) : base(ctrl, KartTuru.Cari) { }

        /// <summary>
        /// Tek cari kaydını düzenleme formuna uygun CariS DTO ile döndürür.
        /// Plasiyer, bölge ve özel kod adları join ile doldurulur.
        /// </summary>
        public override BaseEntity Single(Expression<Func<Cari, bool>> filter)
        {
            return BaseSingle(filter, x => new CariS
            {
                Id = x.Id,
                Kod = x.Kod,
                CariAdi = x.CariAdi,
                CariTuru = x.CariTuru,
                TcKimlikNo = x.TcKimlikNo,
                VergiNo = x.VergiNo,
                VergiDairesi = x.VergiDairesi,
                Telefon1 = x.Telefon1,
                Telefon2 = x.Telefon2,
                Telefon3 = x.Telefon3,
                Telefon4 = x.Telefon4,
                Fax = x.Fax,
                Email = x.Email,
                Web = x.Web,
                Adres = x.Adres,
                Sehir = x.Sehir,
                IlId = x.IlId,
                IlceId = x.IlceId,
                // JOIN ile il/ilçe adları (navigation property üzerinden)
                IlAdi = x.Il != null ? x.Il.IlAdi : null,
                IlceAdi = x.Ilce != null ? x.Ilce.IlceAdi : null,
                KrediLimiti = x.KrediLimiti,
                VadeGunSayisi = x.VadeGunSayisi,
                IbanNo = x.IbanNo,
                PlasiyerId = x.PlasiyerId,
                // Plasiyer adı: Adi + Soyadi birleştirilerek doldurulur
                PlasiyerAdi = x.Plasiyer != null
                    ? x.Plasiyer.Adi + " " + x.Plasiyer.Soyadi
                    : null,
                BolgeId = x.BolgeId,
                BolgeAdi = x.Bolge != null ? x.Bolge.BolgeAdi : null,
                OzelKod1Id = x.OzelKod1Id,
                OzelKod1Adi = x.OzelKod1 != null ? x.OzelKod1.OzelKodAdi : null,
                OzelKod2Id = x.OzelKod2Id,
                OzelKod2Adi = x.OzelKod2 != null ? x.OzelKod2.OzelKodAdi : null,
                Aciklama = x.Aciklama,
                Durum = x.Durum
            });
        }

        /// <summary>
        /// Cari listesini grid görünümüne uygun CariL DTO ile döndürür.
        /// CariAdi'na göre sıralıdır.
        /// </summary>
        public override IEnumerable<BaseEntity> List(Expression<Func<Cari, bool>> filter)
        {
            return BaseList(filter, x => new CariL
            {
                Id = x.Id,
                Kod = x.Kod,
                CariAdi = x.CariAdi,
                CariTuru = x.CariTuru,
                TcKimlikNo = x.TcKimlikNo,
                VergiNo = x.VergiNo,
                Telefon1 = x.Telefon1,
                Telefon2 = x.Telefon2,
                Telefon3 = x.Telefon3,
                Telefon4 = x.Telefon4,
                Fax = x.Fax,
                Email = x.Email,
                Web = x.Web,
                Adres = x.Adres,
                Sehir = x.Sehir,
                // JOIN ile il/ilçe adları — grid kolonlarında görünür
                IlAdi = x.Il != null ? x.Il.IlAdi : null,
                IlceAdi = x.Ilce != null ? x.Ilce.IlceAdi : null,
                KrediLimiti = x.KrediLimiti,
                PlasiyerAdi = x.Plasiyer != null
                    ? x.Plasiyer.Adi + " " + x.Plasiyer.Soyadi
                    : null,
                BolgeAdi = x.Bolge != null ? x.Bolge.BolgeAdi : null,
                OzelKod1Adi = x.OzelKod1 != null ? x.OzelKod1.OzelKodAdi : null,
                OzelKod2Adi = x.OzelKod2 != null ? x.OzelKod2.OzelKodAdi : null,
                Aciklama = x.Aciklama,
                Durum = x.Durum
            }).OrderBy(x => x.CariAdi).ToList();
        }

        /// <summary>
        /// Yalnızca müşteri tipindeki carileri listeler.
        /// Sipariş ve satış faturası formlarında müşteri seçimi için kullanılır.
        /// </summary>
        public IEnumerable<BaseEntity> MusteriListesi()
        {
            return List(x => x.Durum &&
                (x.CariTuru == CariTuru.Musteri ||
                 x.CariTuru == CariTuru.MusteriTedarikci));
        }

        /// <summary>
        /// Yalnızca tedarikçi tipindeki carileri listeler.
        /// Satın alma sipariş ve fatura formlarında tedarikçi seçimi için kullanılır.
        /// </summary>
        public IEnumerable<BaseEntity> TedarikciListesi()
        {
            return List(x => x.Durum &&
                (x.CariTuru == CariTuru.Tedarikci ||
                 x.CariTuru == CariTuru.MusteriTedarikci));
        }

        /// <summary>
        /// Belirtilen carinin kredi limitini kontrol eder.
        /// Yeni fatura/sipariş eklemeden önce çağrılmalıdır.
        /// </summary>
        /// <param name="cariId">Kontrol edilecek cari Id'si</param>
        /// <param name="eklenecekTutar">Eklenmek istenen tutar</param>
        /// <returns>true = limit aşılmadı, false = limit aşıldı</returns>
        public bool KrediLimitiKontrol(long cariId, decimal eklenecekTutar)
        {
            // Carinin kredi limiti ve CariTuru'nu al
            var cari = BaseSingle(
                x => x.Id == cariId,
                x => new { x.KrediLimiti, x.CariAdi });

            if (cari == null) return false;

            // Kredi limiti 0 ise sınırsız kabul edilir
            if (cari.KrediLimiti == 0) return true;

            // Mevcut açık bakiyeyi hesapla
            var ekstreBll = new CariEkstreBll();
            var bakiye = ekstreBll.BakiyeOzeti(x => x.Id == cariId)
                                     .FirstOrDefault();

            if (bakiye == null) return true;

            // Mevcut bakiye + yeni tutar limiti aşıyor mu?
            var yeniBakiye = bakiye.Bakiye + eklenecekTutar;

            if (yeniBakiye > cari.KrediLimiti)
            {
                // Limit aşıldığında kullanıcıya uyarı ver
                Messages.KrediLimitiAsildiMesaji(cari.CariAdi);
                return false;
            }

            return true;
        }

        /// <summary>
        /// Plasiyere göre cari listesi döndürür.
        /// Plasiyer bazlı satış takibi için kullanılır.
        /// </summary>
        /// <param name="plasiyerId">Plasiyer Id'si</param>
        public IEnumerable<BaseEntity> PlasiyereGoreListele(long plasiyerId)
        {
            return List(x => x.Durum && x.PlasiyerId == plasiyerId);
        }

        /// <summary>
        /// Bölgeye göre cari listesi döndürür.
        /// Bölge bazlı satış takibi için kullanılır.
        /// </summary>
        /// <param name="bolgeId">Bölge Id'si</param>
        public IEnumerable<BaseEntity> BolgeyeGoreListele(long bolgeId)
        {
            return List(x => x.Durum && x.BolgeId == bolgeId);
        }
    }
}