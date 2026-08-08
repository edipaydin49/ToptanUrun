// =============================================================================
// DOSYA   : EFaturaBelgesiBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : e-Fatura/e-Arşiv/e-İrsaliye gönderim kayıtlarını yönetir.
//           Gonder() metodu IEFaturaEntegrasyonServisi üzerinden çalışır —
//           EFaturaApiAyarlari doğrulanmışsa (Dogrulandi=true)
//           EFaturaEntegrasyonServisiHttp, aksi halde EFaturaEntegrasyonServisiStub
//           kullanılır (bkz. ServisSec()).
// BAĞIMLI : SatisFatura entity'sine bağlıdır.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using ToptanSatisTakip.Bll.Base;
using ToptanSatisTakip.Bll.Functions;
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
    /// e-Belge gönderim kaydı iş mantığı sınıfı.
    /// </summary>
    public class EFaturaBelgesiBll : BaseHareketBll<EFaturaBelgesi, ToptanSatisContext>,
        IBaseHareketSelectBll<EFaturaBelgesi>
    {
        /// <summary>
        /// EFaturaApiAyarlari doğrulanmışsa gerçek (genel HTTP) servisi, aksi
        /// halde her zaman Basarili=false dönen stub'ı seçer. Şifre burada
        /// çözülür (Crypto.Decrypt) — EFaturaApiAyarlariEditForm ile aynı
        /// (Id + Kod) anahtarı kullanılır.
        /// </summary>
        private static IEFaturaEntegrasyonServisi ServisSec()
        {
            var ayarlarBll = new EFaturaApiAyarlariBll();
            if (!ayarlarBll.AyarlarGecerliMi())
                return new EFaturaEntegrasyonServisiStub();

            var ayar = (EFaturaApiAyarlari)ayarlarBll.Single(null);
            return new EFaturaEntegrasyonServisiHttp(new EFaturaApiAyarlari
            {
                ApiUrl = ayar.ApiUrl,
                KullaniciAdi = ayar.KullaniciAdi,
                Sifre = ayar.Sifre.Decrypt(ayar.Id + ayar.Kod),
                Vkn = ayar.Vkn
            });
        }

        /// <summary>
        /// e-Belge kayıtlarını listeler. Fatura no, cari ve şube adı join ile doldurulur.
        /// </summary>
        public IEnumerable<BaseHareketEntity> List(Expression<Func<EFaturaBelgesi, bool>> filter)
        {
            return List(filter, x => new EFaturaBelgesiL
            {
                Id = x.Id,
                FaturaId = x.FaturaId,
                BelgeTuru = x.BelgeTuru,
                Durum = x.Durum,
                Uuid = x.Uuid,
                EttnNo = x.EttnNo,
                GonderimTarihi = x.GonderimTarihi,
                HataMesaji = x.HataMesaji,
                FaturaNo = x.Fatura.Kod,
                CariAdi = x.Fatura.Cari.CariAdi,
                SubeAdi = x.Fatura.Sube.SubeAdi
            }).OrderByDescending(x => x.Id).ToList();
        }

        /// <summary>
        /// Belirtilen faturayı seçilen e-belge türünde göndermeyi dener ve
        /// sonucu (başarılı olsun olmasın) bir EFaturaBelgesi kaydı olarak
        /// saklar. Dönen sonuç UI'da kullanıcıya gösterilir.
        /// </summary>
        public EFaturaSonucu Gonder(long faturaId, EFaturaBelgeTuru belgeTuru)
        {
            var fatura = ListEntity<SatisFatura, SatisFatura>(
                x => x.Id == faturaId, x => x).FirstOrDefault();

            var sonuc = fatura != null
                ? ServisSec().Gonder(fatura, belgeTuru)
                : new EFaturaSonucu { Basarili = false, Mesaj = "Fatura bulunamadı." };

            var kaydedildi = InsertSingle(new EFaturaBelgesi
            {
                FaturaId = faturaId,
                BelgeTuru = belgeTuru,
                Durum = sonuc.Basarili ? EFaturaDurumu.Gonderildi : EFaturaDurumu.Hata,
                Uuid = sonuc.Uuid,
                EttnNo = sonuc.EttnNo,
                GonderimTarihi = DateTime.Now,
                HataMesaji = sonuc.Basarili ? null : sonuc.Mesaj
            });

            // Gönderim sonucu (sonuc) her durumda çağırana döner — log kaydının
            // başarısız olması gönderim sonucunu etkilemez, sadece e-Belge
            // geçmiş ekranında bu denemenin görünmeyeceği anlamına gelir.
            if (!kaydedildi)
                Messages.UyariMesaji(
                    "Gönderim işlendi ancak e-Belge geçmiş kaydı oluşturulamadı. " +
                    "Lütfen e-Belge listesini manuel kontrol ediniz.");

            return sonuc;
        }
    }
}
