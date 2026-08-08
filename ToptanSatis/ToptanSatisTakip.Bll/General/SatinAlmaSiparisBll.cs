// =============================================================================
// DOSYA   : SatinAlmaSiparisBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Satın alma sipariş kartı iş mantığı.
//           Tedarikçilere verilen satın alma siparişlerini yönetir.
//           Onaylanan sipariş irsaliye ve fatura beklentisi oluşturur.
// BAĞIMLI : Cari (Tedarikçi), Sube entity'lerine bağlıdır.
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
    /// Satın alma sipariş kartı iş mantığı sınıfı.
    /// Tedarikçi seçimi Cari.CariTuru == Tedarikci filtresiyle yapılır.
    /// </summary>
    public class SatinAlmaSiparisBll : BaseGenelBll<SatinAlmaSiparis>, IBaseCommonBll
    {
        public SatinAlmaSiparisBll() : base(KartTuru.SatinAlmaSiparis) { }
        public SatinAlmaSiparisBll(Control ctrl) : base(ctrl, KartTuru.SatinAlmaSiparis) { }

        /// <summary>
        /// Şubeye kilitli kullanıcının sadece kendi şubesi adına satın alma
        /// siparişi oluşturabilmesini garanti eder — arayüz kilidine ek
        /// sunucu tarafı kontrolü, bkz. OturumBilgisi.SubeUyumluMu.
        /// </summary>
        public override bool Insert(BaseEntity entity, Expression<Func<SatinAlmaSiparis, bool>> filter)
        {
            var siparis = (SatinAlmaSiparis)entity;
            if (!OturumBilgisi.SubeUyumluMu(siparis.SubeId))
            {
                Messages.UyariMesaji("Sadece kendi şubeniz adına kayıt oluşturabilirsiniz.");
                return false;
            }
            return base.Insert(entity, filter);
        }

        /// <summary>
        /// Tek satın alma sipariş kaydını düzenleme formuna uygun DTO ile döndürür.
        /// </summary>
        public override BaseEntity Single(Expression<Func<SatinAlmaSiparis, bool>> filter)
        {
            return BaseSingle(filter, x => new SatinAlmaSiparisS
            {
                Id = x.Id,
                Kod = x.Kod,
                SiparisTarihi = x.SiparisTarihi,
                TeslimTarihi = x.TeslimTarihi,
                // CariId tedarikçiyi temsil eder
                CariId = x.CariId,
                CariAdi = x.Cari.CariAdi,
                SubeId = x.SubeId,
                SubeAdi = x.Sube.SubeAdi,
                SiparisDurumu = x.SiparisDurumu,
                GenelToplam = x.GenelToplam,
                Aciklama = x.Aciklama
            });
        }

        /// <summary>
        /// Satın alma sipariş listesini grid görünümüne uygun DTO ile döndürür.
        /// </summary>
        public override IEnumerable<BaseEntity> List(Expression<Func<SatinAlmaSiparis, bool>> filter)
        {
            var list = BaseList(filter, x => new SatinAlmaSiparisL
            {
                Id = x.Id,
                Kod = x.Kod,
                SiparisTarihi = x.SiparisTarihi,
                TeslimTarihi = x.TeslimTarihi,
                CariAdi = x.Cari.CariAdi,
                SubeId = x.SubeId,
                SubeAdi = x.Sube.SubeAdi,
                SiparisDurumu = x.SiparisDurumu,
                GenelToplam = x.GenelToplam,
                Aciklama = x.Aciklama
            }).OrderByDescending(x => x.SiparisTarihi).ToList();

            return OturumBilgisi.SubeId.HasValue
                ? list.Where(x => x.SubeId == OturumBilgisi.SubeId.Value).ToList()
                : list;
        }

        /// <summary>
        /// Siparişi onaylar — durumu Beklemede'den Onaylandı'ya çevirir.
        /// Onaylanan sipariş satın alma irsaliyesi/faturasına aktarılabilir.
        /// </summary>
        public bool Onayla(long siparisId, long kullaniciId)
        {
            var siparis = BaseSingle(
                x => x.Id == siparisId,
                x => x) as SatinAlmaSiparis;

            if (siparis == null) return false;

            if (siparis.SiparisDurumu != SiparisDurumu.Beklemede)
            {
                Messages.UyariMesaji("Yalnızca 'Beklemede' durumundaki siparişler onaylanabilir.");
                return false;
            }

            var eskiSiparis = siparis.EntityConvert<SatinAlmaSiparis>();
            siparis.SiparisDurumu = SiparisDurumu.Onaylandi;
            return BaseUpdate(eskiSiparis, siparis, x => x.Kod == siparis.Kod);
        }

        /// <summary>
        /// Sipariş durumunu doğrudan günceller. SatinAlmaSiparisEditForm'un
        /// İrsaliyeye/Faturaya Çevir akışında, kalemlerin teslim durumuna göre
        /// çağrılır (Onaylandi → KismiSevkEdildi → Tamamlandi) — bkz.
        /// SiparisBll.DurumGuncelle (satış tarafındaki aynı desen).
        /// </summary>
        public bool DurumGuncelle(long siparisId, SiparisDurumu yeniDurum)
        {
            var siparis = BaseSingle(
                x => x.Id == siparisId,
                x => x) as SatinAlmaSiparis;

            if (siparis == null) return false;

            var eskiSiparis = siparis.EntityConvert<SatinAlmaSiparis>();
            siparis.SiparisDurumu = yeniDurum;
            return BaseUpdate(eskiSiparis, siparis, x => x.Kod == siparis.Kod);
        }
    }
}