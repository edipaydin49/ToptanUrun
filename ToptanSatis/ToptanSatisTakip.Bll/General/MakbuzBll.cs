// =============================================================================
// DOSYA   : MakbuzBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Makbuz kartı iş mantığı.
//           Tahsilat ve ödeme makbuzlarını yönetir.
//           MakbuzTuru: TahsilatMakbuzu, OdemeMakbuzu, IadeMakbuzu, VirmanMakbuzu
//           Her makbuz bir veya daha fazla ödeme belgesine hareket ekler.
// BAĞIMLI : Cari, BankaHesap, Kasa, Sube entity'lerine bağlıdır.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Windows.Forms;
using ToptanSatisTakip.Bll.Base;
using ToptanSatisTakip.Bll.Interfaces;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.Common.Message;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Bll.General
{
    /// <summary>
    /// Makbuz kartı iş mantığı sınıfı.
    /// Hesap türüne göre HesapAdi dinamik olarak doldurulur:
    /// Kasa → KasaAdi, Banka → HesapAdi, Cari → CariAdi
    ///
    /// KAPSAM: Bu fazda yalnızca Tahsilat/Ödeme/Virman makbuzları UI'dan
    /// girilebilir (MakbuzTuru enum'undaki İade/Mahsup/Avans türleri kapsam
    /// dışıdır). Çek/Senet portföy takibi — OdemeBilgileri/BelgeDurumu state
    /// machine — artık MakbuzHareketleriBll.HareketOlustur üzerinden yazılıyor
    /// (bkz. CekSenetPortfoyListForm'daki Belge Hareketleri aksiyonları).
    /// </summary>
    public class MakbuzBll : BaseGenelBll<Makbuz>, IBaseCommonBll
    {
        public MakbuzBll() : base(KartTuru.TahsilatMakbuzu) { }
        public MakbuzBll(Control ctrl) : base(ctrl, KartTuru.TahsilatMakbuzu) { }

        /// <summary>
        /// Tek makbuz kaydını düzenleme formuna uygun MakbuzS DTO ile döndürür.
        /// HesapAdi, HesapTuru'na göre farklı tablodan join ile doldurulur.
        /// </summary>
        public override BaseEntity Single(Expression<Func<Makbuz, bool>> filter)
        {
            return BaseSingle(filter, x => new MakbuzS
            {
                Id = x.Id,
                Kod = x.Kod,
                Tarih = x.Tarih,
                MakbuzTuru = x.MakbuzTuru,
                HesapTuru = x.HesapTuru,
                BankaHesapId = x.BankaHesapId,
                CariHesapId = x.CariHesapId,
                KasaHesapId = x.KasaHesapId,
                // HesapAdi: Kasa, Banka veya Cari adından biri doldurulur
                HesapAdi =
                    x.HesapTuru == MakbuzHesapTuru.Kasa ? x.KasaHesap.KasaAdi :
                    x.HesapTuru == MakbuzHesapTuru.Banka ? x.BankaHesap.HesapAdi :
                    x.HesapTuru == MakbuzHesapTuru.Cari ? x.CariHesap.CariAdi : null,
                CariAdi = x.CariHesap != null ? x.CariHesap.CariAdi : null,
                MakbuzToplami = x.MakbuzToplami,
                HareketSayisi = x.HareketSayisi,
                SubeId = x.SubeId,
                SubeAdi = x.Sube.SubeAdi,
                Aciklama = x.Aciklama
            });
        }

        /// <summary>
        /// Makbuz listesini grid görünümüne uygun MakbuzL DTO ile döndürür.
        /// Tarihe göre azalan sırada gelir.
        /// </summary>
        public override IEnumerable<BaseEntity> List(Expression<Func<Makbuz, bool>> filter)
        {
            var list = BaseList(filter, x => new MakbuzL
            {
                Id = x.Id,
                Kod = x.Kod,
                Tarih = x.Tarih,
                MakbuzTuru = x.MakbuzTuru,
                HesapTuru = x.HesapTuru,
                HesapAdi =
                    x.HesapTuru == MakbuzHesapTuru.Kasa ? x.KasaHesap.KasaAdi :
                    x.HesapTuru == MakbuzHesapTuru.Banka ? x.BankaHesap.HesapAdi :
                    x.HesapTuru == MakbuzHesapTuru.Cari ? x.CariHesap.CariAdi : null,
                CariAdi = x.CariHesap != null ? x.CariHesap.CariAdi : null,
                SubeId = x.SubeId,
                SubeAdi = x.Sube.SubeAdi,
                MakbuzToplami = x.MakbuzToplami,
                HareketSayisi = x.HareketSayisi,
                Aciklama = x.Aciklama
            }).OrderByDescending(x => x.Tarih).ToList();

            return OturumBilgisi.SubeId.HasValue
                ? list.Where(x => x.SubeId == OturumBilgisi.SubeId.Value).ToList()
                : list;
        }

        // ── Kaydetme (Otomatik Muhasebe Tetiklemeli) ─────────────────────────────

        /// <summary>
        /// Yeni makbuzu kaydeder ve türüne göre otomatik muhasebe fişi oluşturur.
        /// Tahsilat → 100/102 Borç, 120 Alacak. Ödeme → 320 Borç, 100/102 Alacak.
        /// Virman → Kasa/Banka arası, Cari etkilenmez.
        /// </summary>
        /// <param name="makbuz">Kaydedilecek makbuz</param>
        /// <param name="kullaniciId">İşlemi yapan kullanıcı Id — muhasebe fişinde kayıt altına alınır</param>
        public bool Insert(Makbuz makbuz, long kullaniciId)
        {
            // Şubeye kilitli kullanıcının sadece kendi şubesi adına makbuz
            // oluşturabilmesini garanti eder — arayüz kilidine ek sunucu
            // tarafı kontrolü, bkz. OturumBilgisi.SubeUyumluMu.
            if (!OturumBilgisi.SubeUyumluMu(makbuz.SubeId))
            {
                Messages.UyariMesaji("Sadece kendi şubeniz adına kayıt oluşturabilirsiniz.");
                return false;
            }

            var kaydedildi = BaseInsert(makbuz, x => x.Kod == makbuz.Kod);
            if (!kaydedildi) return false;

            using (var muhBll = new MuhasebeOtomasyonBll())
            {
                bool fisOlusturuldu;

                switch (makbuz.MakbuzTuru)
                {
                    case MakbuzTuru.TahsilatMakbuzu:
                        fisOlusturuldu = muhBll.TahsilatMakbuzuKesildi(
                            makbuz, makbuz.MakbuzToplami, makbuz.CariHesapId ?? 0, kullaniciId);
                        break;
                    case MakbuzTuru.OdemeMakbuzu:
                        fisOlusturuldu = muhBll.OdemeMakbuzuKesildi(
                            makbuz, makbuz.MakbuzToplami, makbuz.CariHesapId ?? 0, kullaniciId);
                        break;
                    case MakbuzTuru.VirmanMakbuzu:
                        fisOlusturuldu = muhBll.VirmanYapildi(makbuz, makbuz.MakbuzToplami, kullaniciId);
                        break;
                    default:
                        // İade/Mahsup/Avans türleri bu fazın kapsamı dışında —
                        // yalnızca kayıt yapılır, otomatik fiş oluşturulmaz.
                        fisOlusturuldu = true;
                        break;
                }

                if (!fisOlusturuldu)
                    Messages.UyariMesaji(
                        "Makbuz kaydedildi ancak muhasebe fişi oluşturulamadı. " +
                        "Lütfen muhasebe fişlerini manuel kontrol ediniz.");
            }

            if (!KasaHareketiOlustur(makbuz, kullaniciId))
                Messages.UyariMesaji(
                    "Makbuz kaydedildi ancak kasa hareketi oluşturulamadı. " +
                    "Lütfen kasa hareketlerini manuel kontrol ediniz.");

            if (!BankaHareketiOlustur(makbuz, kullaniciId))
                Messages.UyariMesaji(
                    "Makbuz kaydedildi ancak banka hareketi oluşturulamadı. " +
                    "Lütfen banka hareketlerini manuel kontrol ediniz.");

            return true;
        }

        /// <summary>
        /// Kasa hesabı üzerinden yapılan Tahsilat/Ödeme/Virman makbuzları için
        /// KasaHareketleri satırı oluşturur — kasa bakiyesi (KasaHareketleriBll.
        /// BakiyeHesapla) bu satırlardan hesaplanır. Banka/Cari hesaplı
        /// makbuzlarda ve kapsam dışı İade/Mahsup/Avans türlerinde hareket
        /// oluşturulmaz (muhasebe fişi oluşturma kapsamıyla aynı sınır) —
        /// bu durumlarda true döner (beklenen "hareket yok" durumu, hata değil).
        /// InsertSingle'ın dönüş değeri artık göz ardı edilmiyor — önceden
        /// sessizce yutulan bir kayıt hatası, Insert() tarafından kullanıcıya
        /// bir uyarı olarak gösteriliyor.
        /// </summary>
        private static bool KasaHareketiOlustur(Makbuz makbuz, long kullaniciId)
        {
            if (makbuz.HesapTuru != MakbuzHesapTuru.Kasa || makbuz.KasaHesapId == null) return true;

            if (makbuz.MakbuzTuru != MakbuzTuru.TahsilatMakbuzu
                && makbuz.MakbuzTuru != MakbuzTuru.OdemeMakbuzu
                && makbuz.MakbuzTuru != MakbuzTuru.VirmanMakbuzu) return true;

            using (var kasaBll = new KasaHareketleriBll())
            {
                return kasaBll.InsertSingle(new KasaHareketleri
                {
                    KasaId = makbuz.KasaHesapId.Value,
                    MakbuzId = makbuz.Id,
                    IslemTutari = makbuz.MakbuzToplami,
                    IslemTuru = makbuz.MakbuzTuru,
                    IslemTarihi = makbuz.Tarih,
                    KullaniciId = kullaniciId,
                    Aciklama = makbuz.Aciklama
                });
            }
        }

        /// <summary>
        /// Banka hesabı üzerinden yapılan Tahsilat/Ödeme/Virman makbuzları için
        /// BankaHareketleri satırı oluşturur — KasaHareketiOlustur ile BİREBİR
        /// aynı desen (bkz. o metodun açıklaması). Önceden Banka hesaplı
        /// makbuzlarda HİÇBİR hareket izi tutulmuyordu (BankaHareketleri diye
        /// bir tablo yoktu) — muhasebe fişi doğru kesiliyor ama para hareketi
        /// hiçbir defterde görünmüyordu. Kasa/Cari hesaplı makbuzlarda ve
        /// kapsam dışı İade/Mahsup/Avans türlerinde hareket oluşturulmaz, bu
        /// durumlarda true döner (beklenen "hareket yok" durumu, hata değil).
        /// </summary>
        private static bool BankaHareketiOlustur(Makbuz makbuz, long kullaniciId)
        {
            if (makbuz.HesapTuru != MakbuzHesapTuru.Banka || makbuz.BankaHesapId == null) return true;

            if (makbuz.MakbuzTuru != MakbuzTuru.TahsilatMakbuzu
                && makbuz.MakbuzTuru != MakbuzTuru.OdemeMakbuzu
                && makbuz.MakbuzTuru != MakbuzTuru.VirmanMakbuzu) return true;

            using (var bankaBll = new BankaHareketleriBll())
            {
                return bankaBll.InsertSingle(new BankaHareketleri
                {
                    BankaHesapId = makbuz.BankaHesapId.Value,
                    MakbuzId = makbuz.Id,
                    IslemTutari = makbuz.MakbuzToplami,
                    IslemTuru = makbuz.MakbuzTuru,
                    IslemTarihi = makbuz.Tarih,
                    KullaniciId = kullaniciId,
                    Aciklama = makbuz.Aciklama
                });
            }
        }
    }
}