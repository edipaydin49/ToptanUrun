using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    /// <summary>
    /// Kullanıcının hangi şubede hangi kart türüne erişebileceğini tanımlar.
    /// Dönem bağımlılığı kaldırıldı.
    /// </summary>
    public class KullaniciBirimYetkileri : BaseHareketEntity
    {
        public long KullaniciId { get; set; }
        public KartTuru KartTuru { get; set; }
        public long? SubeId { get; set; }

        // Navigation
        public Kullanici Kullanici { get; set; }
        public Sube Sube { get; set; }
    }
}