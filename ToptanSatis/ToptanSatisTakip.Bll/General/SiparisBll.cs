// =============================================================================
// DOSYA   : SiparisBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Satış sipariş kartı iş mantığı.
//           Müşterilerin verdiği siparişleri yönetir.
//           Sipariş onaylanınca irsaliye ve faturaya dönüştürülebilir.
//           SiparisDurumu takibi bu sınıf üzerinden yapılır.
// BAĞIMLI : Cari, Plasiyer, Sube, OzelKod entity'lerine bağlıdır.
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
    /// Satış sipariş kartı iş mantığı sınıfı.
    /// Sipariş durumu: Beklemede → Onaylandı → Kısmi Sevk → Tamamlandı / İptal
    /// </summary>
    public class SiparisBll : BaseGenelBll<Siparis>, IBaseCommonBll
    {
        public SiparisBll() : base(KartTuru.Siparis) { }
        public SiparisBll(Control ctrl) : base(ctrl, KartTuru.Siparis) { }

        /// <summary>
        /// Şubeye kilitli kullanıcının sadece kendi şubesi adına sipariş
        /// oluşturabilmesini garanti eder — arayüz kilidine ek sunucu
        /// tarafı kontrolü, bkz. OturumBilgisi.SubeUyumluMu.
        /// </summary>
        public override bool Insert(BaseEntity entity, Expression<Func<Siparis, bool>> filter)
        {
            var siparis = (Siparis)entity;
            if (!OturumBilgisi.SubeUyumluMu(siparis.SubeId))
            {
                Messages.UyariMesaji("Sadece kendi şubeniz adına kayıt oluşturabilirsiniz.");
                return false;
            }
            return base.Insert(entity, filter);
        }

        /// <summary>
        /// Tek sipariş kaydını düzenleme formuna uygun SiparisS DTO ile döndürür.
        /// Cari, plasiyer, şube ve özel kod adları join ile doldurulur.
        /// </summary>
        public override BaseEntity Single(Expression<Func<Siparis, bool>> filter)
        {
            return BaseSingle(filter, x => new SiparisS
            {
                Id = x.Id,
                Kod = x.Kod,
                SiparisTarihi = x.SiparisTarihi,
                TeslimTarihi = x.TeslimTarihi,
                CariId = x.CariId,
                CariAdi = x.Cari.CariAdi,
                PlasiyerId = x.PlasiyerId,
                // Plasiyer adı soyadı birleştirilerek doldurulur
                PlasiyerAdi = x.Plasiyer != null
                    ? x.Plasiyer.Adi + " " + x.Plasiyer.Soyadi : null,
                SubeId = x.SubeId,
                SubeAdi = x.Sube.SubeAdi,
                SiparisDurumu = x.SiparisDurumu,
                AraToplam = x.AraToplam,
                IndirimTutari = x.IndirimTutari,
                GenelToplam = x.GenelToplam,
                OzelKod1Id = x.OzelKod1Id,
                OzelKod1Adi = x.OzelKod1 != null ? x.OzelKod1.OzelKodAdi : null,
                OzelKod2Id = x.OzelKod2Id,
                OzelKod2Adi = x.OzelKod2 != null ? x.OzelKod2.OzelKodAdi : null,
                Aciklama = x.Aciklama
            });
        }

        /// <summary>
        /// Sipariş listesini grid görünümüne uygun SiparisL DTO ile döndürür.
        /// Tarihe göre azalan sırada gelir (en yeni önce).
        /// </summary>
        public override IEnumerable<BaseEntity> List(Expression<Func<Siparis, bool>> filter)
        {
            var list = BaseList(filter, x => new SiparisL
            {
                Id = x.Id,
                Kod = x.Kod,
                SiparisTarihi = x.SiparisTarihi,
                TeslimTarihi = x.TeslimTarihi,
                CariAdi = x.Cari.CariAdi,
                PlasiyerAdi = x.Plasiyer != null
                    ? x.Plasiyer.Adi + " " + x.Plasiyer.Soyadi : null,
                SubeId = x.SubeId,
                SubeAdi = x.Sube.SubeAdi,
                SiparisDurumu = x.SiparisDurumu,
                GenelToplam = x.GenelToplam,
                Aciklama = x.Aciklama
            }).OrderByDescending(x => x.SiparisTarihi).ToList();

            // Yönetici değilse (OturumBilgisi.SubeId dolu) sadece kendi şubesinin
            // siparişlerini görür — bkz. OturumBilgisi.SubeId, Kullanici.SubeId.
            return OturumBilgisi.SubeId.HasValue
                ? list.Where(x => x.SubeId == OturumBilgisi.SubeId.Value).ToList()
                : list;
        }

        /// <summary>
        /// Siparişi onaylar — durumu Beklemede'den Onaylandı'ya çevirir.
        /// Onaylanan sipariş irsaliye veya faturaya aktarılabilir.
        /// </summary>
        public bool Onayla(long siparisId, long kullaniciId)
        {
            // Mevcut siparişi yükle
            var siparis = BaseSingle(
                x => x.Id == siparisId,
                x => x) as Siparis;

            if (siparis == null) return false;

            // Zaten onaylanmış veya tamamlanmış siparişi tekrar onaylama
            if (siparis.SiparisDurumu != SiparisDurumu.Beklemede)
            {
                Messages.UyariMesaji("Yalnızca 'Beklemede' durumundaki siparişler onaylanabilir.");
                return false;
            }

            // DİKKAT: eskiSiparis, siparis'ten AYRI bir kopya olmalı — aksi halde
            // aynı referansı gösterirler, siparis.SiparisDurumu değiştirildiğinde
            // eskiSiparis de otomatik değişir ve DegisenAlanlariGetir() hiçbir
            // fark bulamayıp BaseUpdate'in veritabanına hiç yazmadan "true"
            // dönmesine yol açar (Onayla() başarılı görünür ama durum hiç
            // değişmez).
            var eskiSiparis = siparis.EntityConvert<Siparis>();
            siparis.SiparisDurumu = SiparisDurumu.Onaylandi;
            return BaseUpdate(eskiSiparis, siparis, x => x.Kod == siparis.Kod);
        }

        /// <summary>
        /// Sipariş durumunu doğrudan günceller. SiparisEditForm'un İrsaliyeye/
        /// Faturaya Çevir akışında, kalemlerin sevk durumuna göre çağrılır
        /// (Onaylandi → KismiSevkEdildi → Tamamlandi).
        /// </summary>
        public bool DurumGuncelle(long siparisId, SiparisDurumu yeniDurum)
        {
            var siparis = BaseSingle(
                x => x.Id == siparisId,
                x => x) as Siparis;

            if (siparis == null) return false;

            var eskiSiparis = siparis.EntityConvert<Siparis>();
            siparis.SiparisDurumu = yeniDurum;
            return BaseUpdate(eskiSiparis, siparis, x => x.Kod == siparis.Kod);
        }

        /// <summary>
        /// Belirli bir cariye ait açık (tamamlanmamış) siparişleri listeler.
        /// Cari kartı üzerindeki sipariş sekmesinde kullanılır.
        /// </summary>
        public IEnumerable<BaseEntity> CariSiparisleri(long cariId)
        {
            return List(x => x.CariId == cariId
                && x.SiparisDurumu != SiparisDurumu.Tamamlandi
                && x.SiparisDurumu != SiparisDurumu.IptalEdildi);
        }
    }
}