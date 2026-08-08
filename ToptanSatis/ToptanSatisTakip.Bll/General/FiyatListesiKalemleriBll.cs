// =============================================================================
// DOSYA   : FiyatListesiKalemleriBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Fiyat listesi kalemi (satır) iş mantığı.
//           FiyatListesiEditForm'un alt tablosundaki stok/miktar/fiyat
//           satırlarını yönetir.
// BAĞIMLI : FiyatListesi, Stok, Birim entity'lerine bağlıdır.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using ToptanSatisTakip.Bll.Base;
using ToptanSatisTakip.Bll.Interfaces;
using ToptanSatisTakip.Data.Contexts;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Bll.General
{
    /// <summary>
    /// Fiyat listesi kalemi iş mantığı sınıfı.
    /// Grid üzerinde Insert/Update/Delete işlemleri IBaseHareketEntity ile yönetilir.
    /// </summary>
    public class FiyatListesiKalemleriBll : BaseHareketBll<FiyatListesiKalemleri, ToptanSatisContext>,
        IBaseHareketSelectBll<FiyatListesiKalemleri>
    {
        /// <summary>
        /// Fiyat listesi kalemlerini listeler.
        /// Stok adı, kodu ve birimi join ile doldurulur.
        /// </summary>
        public IEnumerable<BaseHareketEntity> List(Expression<Func<FiyatListesiKalemleri, bool>> filter)
        {
            return List(filter, x => new FiyatListesiKalemleriS
            {
                Id = x.Id,
                FiyatListesiId = x.FiyatListesiId,
                StokId = x.StokId,
                StokAdi = x.Stok.StokAdi,
                StokKodu = x.Stok.Kod,
                BirimId = x.BirimId,
                BirimAdi = x.Birim.BirimAdi,
                SatirNo = x.SatirNo,
                MinMiktar = x.MinMiktar,
                BirimFiyat = x.BirimFiyat,
                IndirimOrani = x.IndirimOrani
            }).OrderBy(x => x.StokAdi).ThenBy(x => x.MinMiktar).ToList();
        }

        /// <summary>
        /// Verilen cari ve stok için, aktif (Durum + tarih aralığı içinde) fiyat
        /// listelerinden miktara uygun birim fiyatı bulur. Cariye özel liste
        /// (FiyatListesi.CariId = cariId) varsa ve stok için satırı varsa o
        /// öncelenir; yoksa genel listeye (CariId = null) bakılır. Kademeli
        /// fiyatlandırma için MinMiktar'ı miktarı aşmayan en yüksek satır
        /// seçilir. Hiçbir eşleşme yoksa null döner — çağıran taraf
        /// Stok.SatisFiyati'ne düşmelidir (bkz. SiparisKalemleriTable).
        /// Seçilen satırın IndirimOrani &gt; 0 ise (kademeli/otomatik iskonto
        /// motoru), efektif fiyat "Stok.SatisFiyati * (1 - IndirimOrani/100)"
        /// olarak hesaplanır; aksi halde satırın sabit BirimFiyat'ı kullanılır.
        /// </summary>
        public decimal? FiyatBul(long? cariId, long stokId, decimal miktar)
        {
            var bugun = DateTime.Today;

            if (cariId.HasValue && cariId.Value > 0)
            {
                var cariOzel = List(x =>
                        x.StokId == stokId &&
                        x.MinMiktar <= miktar &&
                        x.FiyatListesi.Durum &&
                        x.FiyatListesi.BaslangicTarihi <= bugun &&
                        (x.FiyatListesi.BitisTarihi == null || x.FiyatListesi.BitisTarihi >= bugun) &&
                        x.FiyatListesi.CariId == cariId.Value,
                        x => new { x.MinMiktar, x.BirimFiyat, x.IndirimOrani, StokSatisFiyati = x.Stok.SatisFiyati })
                    .ToList()
                    .OrderByDescending(x => x.MinMiktar)
                    .FirstOrDefault();

                if (cariOzel != null) return EfektifFiyat(cariOzel.BirimFiyat, cariOzel.IndirimOrani, cariOzel.StokSatisFiyati);
            }

            var genel = List(x =>
                    x.StokId == stokId &&
                    x.MinMiktar <= miktar &&
                    x.FiyatListesi.Durum &&
                    x.FiyatListesi.BaslangicTarihi <= bugun &&
                    (x.FiyatListesi.BitisTarihi == null || x.FiyatListesi.BitisTarihi >= bugun) &&
                    x.FiyatListesi.CariId == null,
                    x => new { x.MinMiktar, x.BirimFiyat, x.IndirimOrani, StokSatisFiyati = x.Stok.SatisFiyati })
                .ToList()
                .OrderByDescending(x => x.MinMiktar)
                .FirstOrDefault();

            return genel != null ? EfektifFiyat(genel.BirimFiyat, genel.IndirimOrani, genel.StokSatisFiyati) : (decimal?)null;
        }

        private static decimal EfektifFiyat(decimal birimFiyat, decimal indirimOrani, decimal stokSatisFiyati)
        {
            return indirimOrani > 0
                ? stokSatisFiyati * (1 - indirimOrani / 100m)
                : birimFiyat;
        }
    }
}
