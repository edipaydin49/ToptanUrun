// =============================================================================
// DOSYA   : IrsaliyeBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : İrsaliye (sevk irsaliyesi) iş mantığı.
//           Sipariş onaylandıktan sonra mal sevkini belgeler.
//           İrsaliye faturaya dönüştürülünce stok hareketi oluşur.
//           Satış, iade ve transfer irsaliyeleri bu sınıf üzerinden yönetilir.
// BAĞIMLI : Cari, Siparis, SatisFatura, Sube entity'lerine bağlıdır.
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
    /// İrsaliye iş mantığı sınıfı.
    /// IrsaliyeTuru: SatisIrsaliyesi, SatinAlmaIrsaliyesi, IadeIrsaliyesi, TransferIrsaliyesi
    /// </summary>
    public class IrsaliyeBll : BaseGenelBll<Irsaliye>, IBaseCommonBll
    {
        public IrsaliyeBll() : base(KartTuru.Irsaliye) { }
        public IrsaliyeBll(Control ctrl) : base(ctrl, KartTuru.Irsaliye) { }

        /// <summary>
        /// Şubeye kilitli kullanıcının sadece kendi şubesi adına irsaliye
        /// oluşturabilmesini garanti eder — arayüz kilidine ek sunucu
        /// tarafı kontrolü, bkz. OturumBilgisi.SubeUyumluMu.
        /// </summary>
        public override bool Insert(BaseEntity entity, Expression<Func<Irsaliye, bool>> filter)
        {
            var irsaliye = (Irsaliye)entity;
            if (!OturumBilgisi.SubeUyumluMu(irsaliye.SubeId))
            {
                Messages.UyariMesaji("Sadece kendi şubeniz adına kayıt oluşturabilirsiniz.");
                return false;
            }
            return base.Insert(entity, filter);
        }

        /// <summary>
        /// Tek irsaliye kaydını düzenleme formuna uygun IrsaliyeS DTO ile döndürür.
        /// </summary>
        public override BaseEntity Single(Expression<Func<Irsaliye, bool>> filter)
        {
            return BaseSingle(filter, x => new IrsaliyeS
            {
                Id = x.Id,
                Kod = x.Kod,
                IrsaliyeTuru = x.IrsaliyeTuru,
                IrsaliyeTarihi = x.IrsaliyeTarihi,
                CariId = x.CariId,
                CariAdi = x.Cari.CariAdi,
                SiparisId = x.SiparisId,
                FaturaId = x.FaturaId,
                FaturaKodu = x.Fatura != null ? x.Fatura.Kod : null,
                SubeId = x.SubeId,
                SubeAdi = x.Sube.SubeAdi,
                TeslimAdresi = x.TeslimAdresi,
                Aciklama = x.Aciklama
            });
        }

        /// <summary>
        /// İrsaliye listesini grid görünümüne uygun IrsaliyeL DTO ile döndürür.
        /// </summary>
        public override IEnumerable<BaseEntity> List(Expression<Func<Irsaliye, bool>> filter)
        {
            var list = BaseList(filter, x => new IrsaliyeL
            {
                Id = x.Id,
                Kod = x.Kod,
                IrsaliyeTuru = x.IrsaliyeTuru,
                IrsaliyeTarihi = x.IrsaliyeTarihi,
                CariAdi = x.Cari.CariAdi,
                SubeId = x.SubeId,
                SubeAdi = x.Sube.SubeAdi,
                TeslimAdresi = x.TeslimAdresi,
                Aciklama = x.Aciklama
            }).OrderByDescending(x => x.IrsaliyeTarihi).ToList();

            return OturumBilgisi.SubeId.HasValue
                ? list.Where(x => x.SubeId == OturumBilgisi.SubeId.Value).ToList()
                : list;
        }

        /// <summary>
        /// Belge Hareketleri zinciri için: IrsaliyeL'in aksine SiparisId/FaturaId
        /// dahil döner — Sipariş→İrsaliye→Fatura bağlantısını izlemek için
        /// BelgeZinciriForm tarafından kullanılır. List() ile AYNI şube
        /// filtresini uygular — aksi halde zincirdeki İrsaliye satırı,
        /// filtrelenen Sipariş/Fatura satırlarıyla tutarsız biçimde
        /// (diğerleri kaybolurken bu görünür kalarak) görüntülenir.
        /// </summary>
        public IEnumerable<IrsaliyeS> BelgeZinciriIcinGetir(Expression<Func<Irsaliye, bool>> filter)
        {
            var list = BaseList(filter, x => new IrsaliyeS
            {
                Id = x.Id,
                Kod = x.Kod,
                IrsaliyeTuru = x.IrsaliyeTuru,
                IrsaliyeTarihi = x.IrsaliyeTarihi,
                CariAdi = x.Cari.CariAdi,
                SubeId = x.SubeId,
                SiparisId = x.SiparisId,
                FaturaId = x.FaturaId
            }).OrderBy(x => x.IrsaliyeTarihi).ToList();

            return OturumBilgisi.SubeId.HasValue
                ? list.Where(x => x.SubeId == OturumBilgisi.SubeId.Value).ToList()
                : list;
        }

        /// <summary>
        /// Henüz faturaya dönüştürülmemiş irsaliyeleri listeler.
        /// Fatura oluşturma ekranında kaynak irsaliye seçimi için kullanılır.
        /// </summary>
        public IEnumerable<BaseEntity> FaturasizIrsaliyeler(long cariId)
        {
            return List(x => x.CariId == cariId
                && x.FaturaId == null
                && x.IrsaliyeTuru == IrsaliyeTuru.SatisIrsaliyesi);
        }

        /// <summary>
        /// İrsaliyeyi bir faturaya bağlar — IrsaliyeEditForm'un Faturaya Çevir
        /// akışında, yeni oluşturulan SatisFatura kaydından hemen sonra çağrılır.
        /// FaturaId dolu olan bir irsaliye artık tekrar faturaya dönüştürülemez.
        /// </summary>
        public bool FaturaBaglantisiGuncelle(long irsaliyeId, long faturaId)
        {
            var irsaliye = BaseSingle(
                x => x.Id == irsaliyeId,
                x => x) as Irsaliye;

            if (irsaliye == null) return false;

            // DİKKAT: eskiIrsaliye, irsaliye'den AYRI bir kopya olmalı — aksi
            // halde SiparisBll.Onayla()'daki aynı hatayla karşılaşılır (bkz. o
            // metodun açıklaması): referans paylaşılırsa DegisenAlanlariGetir()
            // hiçbir fark bulamaz ve güncelleme veritabanına hiç yazılmaz.
            var eskiIrsaliye = irsaliye.EntityConvert<Irsaliye>();
            irsaliye.FaturaId = faturaId;
            return BaseUpdate(eskiIrsaliye, irsaliye, x => x.Kod == irsaliye.Kod);
        }
    }
}