// =============================================================================
// DOSYA   : BelgeEkiBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Belge eki (dosya/fotoğraf) kayıtlarının iş mantığı.
//           Dosyanın kendisi diskte saklanır (bkz. BelgeEkleriForm) — bu sınıf
//           sadece meta veri (KaynakTuru/KaynakId/DosyaAdi/DosyaYolu) CRUD'unu
//           yönetir. KaynakTuru+KaynakId, MuhasebeFisi.KaynakBelgeId'deki gibi
//           polimorfik bir ilişkidir (Fatura, İrsaliye, Makbuz vb. hepsi aynı
//           tabloyu paylaşır).
// =============================================================================

using System.Collections.Generic;
using System.Linq;
using ToptanSatisTakip.Bll.Base;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Data.Contexts;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;

namespace ToptanSatisTakip.Bll.General
{
    public class BelgeEkiBll : BaseHareketBll<BelgeEki, ToptanSatisContext>
    {
        /// <summary>Belirtilen belgeye (KaynakTuru+KaynakId) ait tüm ekleri listeler.</summary>
        public IEnumerable<BelgeEkiL> Listele(KartTuru kaynakTuru, long kaynakId)
        {
            return List(
                x => x.KaynakTuru == kaynakTuru && x.KaynakId == kaynakId,
                x => new BelgeEkiL
                {
                    Id = x.Id,
                    DosyaAdi = x.DosyaAdi,
                    DosyaYolu = x.DosyaYolu,
                    YuklemeTarihi = x.YuklemeTarihi,
                    KullaniciAdi = x.Kullanici.Adi + " " + x.Kullanici.Soyadi
                })
                .OrderByDescending(x => x.YuklemeTarihi)
                .ToList();
        }
    }
}
