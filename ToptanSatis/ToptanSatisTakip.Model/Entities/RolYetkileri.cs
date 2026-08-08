using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    /// <summary>
    /// Rol + KartTuru bazında CRUD yetkileri.
    /// 0 = Yetkisiz, 1 = Yetkili
    /// </summary>
    public class RolYetkileri : BaseHareketEntity
    {
        public long RolId { get; set; }
        public KartTuru KartTuru { get; set; }
        public byte Gorebilir { get; set; }
        public byte Ekleyebilir { get; set; }
        public byte Degistirebilir { get; set; }
        public byte Silebilir { get; set; }

        // Navigation
        public Rol Rol { get; set; }
    }
}
