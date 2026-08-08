// =============================================================================
// DOSYA   : MesajAyarlariBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : WhatsApp/SMS ödeme hatırlatma ayarları iş mantığı.
//           Basit kart — varsayılan Single/List yeterlidir (EFaturaApiAyarlariBll
//           ile aynı desen). MesajOlustur() ile OdemeBilgileriListForm için
//           şablon tabanlı hatırlatma metni üretir.
// =============================================================================

using System.Windows.Forms;
using ToptanSatisTakip.Bll.Base;
using ToptanSatisTakip.Bll.Interfaces;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;

namespace ToptanSatisTakip.Bll.General
{
    public class MesajAyarlariBll : BaseGenelBll<MesajAyarlari>, IBaseGenelBll, IBaseCommonBll
    {
        public MesajAyarlariBll() { }
        public MesajAyarlariBll(Control ctrl) : base(ctrl) { }

        /// <summary>Ayarlarda bir şablon girilmemişse kullanılan varsayılan metin.</summary>
        public const string VarsayilanSablon =
            "Sayın {CariAdi}, {FaturaNo} numaralı {Tutar} TL tutarındaki ödemenizin vadesi " +
            "{Vade} tarihinde dolmuştur. Bilgilerinize sunarız.";

        /// <summary>
        /// Bir ödeme belgesi için hatırlatma mesajı metnini, ayarlarda kayıtlı
        /// şablonu (yoksa VarsayilanSablon'u) placeholder'ları doldurarak üretir.
        /// {CariAdi}/{FaturaNo}/{Tutar}/{Vade} dışındaki metin AYNEN korunur.
        /// </summary>
        public string MesajOlustur(OdemeBilgileriL odeme)
        {
            var ayar = (MesajAyarlari)Single(null);
            var sablon = string.IsNullOrWhiteSpace(ayar?.SablonMetni) ? VarsayilanSablon : ayar.SablonMetni;

            return sablon
                .Replace("{CariAdi}", odeme.CariAdi)
                .Replace("{FaturaNo}", odeme.FaturaNo)
                .Replace("{Tutar}", odeme.Kalan.ToString("n2"))
                .Replace("{Vade}", odeme.Vade.ToString("dd.MM.yyyy"));
        }

        /// <summary>
        /// Gönderim için kullanılacak servis — ayarlarda Aktif=true ise (ileride
        /// gerçek bir implementasyon takıldığında) o servis, aksi halde her
        /// zaman Basarili=false dönen stub kullanılır.
        /// </summary>
        public IMesajGonderici GondericiGetir()
        {
            // NOT: Aktif=true olsa bile şu an tek implementasyon stub'dır —
            // gerçek bir API sağlayıcısı entegre edildiğinde buraya
            // "ayar.Aktif ? new GercekGonderici(ayar) : new MesajGondericiStub()"
            // şeklinde bir dallanma eklenecektir (bkz. EFaturaBelgesiBll._servis
            // ile AYNI desen).
            return new MesajGondericiStub();
        }
    }
}
