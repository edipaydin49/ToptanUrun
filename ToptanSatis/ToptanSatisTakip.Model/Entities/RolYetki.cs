using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Model.Entities
{
    /// <summary>
    /// Rol bazlı kart yetki tanımı.
    /// Hangi kart türüne yetki verileceğini belirtir.
    /// </summary>
    public class RolYetki : BaseEntity
    {
        public KartTuru KartTuru { get; set; }
    }
}