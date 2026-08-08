// =============================================================================
// DOSYA   : HesapPlaniBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Hesap planı kartı iş mantığı.
//           Muhasebe hesap planını yönetir.
//           Ana hesaplar (100 Kasa, 120 Alıcılar vb.) ve alt hesaplar hiyerarşik tutulur.
//           MuhasebeOtomasyonBll bu hesap kodlarını kullanarak fiş oluşturur.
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
    /// Hesap planı kartı iş mantığı sınıfı.
    /// Üst hesap adı join ile doldurulur.
    /// Hiyerarşik yapı: Ana hesap → Alt hesaplar
    /// </summary>
    public class HesapPlaniBll : BaseGenelBll<HesapPlani>, IBaseGenelBll, IBaseCommonBll
    {
        public HesapPlaniBll() : base(KartTuru.HesapPlani) { }
        public HesapPlaniBll(Control ctrl) : base(ctrl, KartTuru.HesapPlani) { }

        /// <summary>
        /// Tek hesap planı kaydını düzenleme formuna uygun HesapPlaniS DTO ile döndürür.
        /// Üst hesap adı join ile doldurulur.
        /// </summary>
        public override BaseEntity Single(Expression<Func<HesapPlani, bool>> filter)
        {
            return BaseSingle(filter, x => new HesapPlaniS
            {
                Id = x.Id,
                Kod = x.Kod,
                HesapAdi = x.HesapAdi,
                HesapTipi = x.HesapTipi,
                UstHesapId = x.UstHesapId,
                // Üst hesap yoksa (ana hesap) null döner
                UstHesapAdi = x.UstHesap != null ? x.UstHesap.HesapAdi : null,
                Aciklama = x.Aciklama,
                Durum = x.Durum
            });
        }

        /// <summary>
        /// Hesap planı listesini grid görünümüne uygun HesapPlaniL DTO ile döndürür.
        /// Hesap koduna göre sıralıdır (100, 102, 120 ... şeklinde).
        /// </summary>
        public override IEnumerable<BaseEntity> List(Expression<Func<HesapPlani, bool>> filter)
        {
            return BaseList(filter, x => new HesapPlaniL
            {
                Id = x.Id,
                Kod = x.Kod,
                HesapAdi = x.HesapAdi,
                HesapTipi = x.HesapTipi,
                UstHesapKodu = x.UstHesap != null ? x.UstHesap.Kod : null,
                UstHesapAdi = x.UstHesap != null ? x.UstHesap.HesapAdi : null,
                Aciklama = x.Aciklama,
                Durum = x.Durum
                // Alt hesaplar üst hesabın koduna göre gruplanır, sonra kendi
                // koduna göre sıralanır — düz Kod sıralaması alt hesapları
                // üst hesabından uzağa düşürebiliyordu (Kod string prefix
                // taşımıyorsa) — bkz. kullanıcı geri bildirimi.
            }).OrderBy(x => x.UstHesapKodu ?? x.Kod).ThenBy(x => x.Kod).ToList();
        }

        /// <summary>
        /// Belirli hesap tipine göre filtrelenmiş hesap listesi döndürür.
        /// MuhasebeOtomasyonBll'de hesap kodu arama için kullanılır.
        /// </summary>
        /// <param name="hesapTipi">A=Aktif, P=Pasif, G=Gelir/Gider</param>
        public IEnumerable<BaseEntity> TipeGoreListele(string hesapTipi)
        {
            return List(x => x.Durum && x.HesapTipi == hesapTipi);
        }
    }
}