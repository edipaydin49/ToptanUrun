// =============================================================================
// DOSYA   : RolBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Kullanıcı rolü kartı iş mantığı.
//           Kullanıcılara atanan rolleri yönetir.
//           Her role ait ekran yetkileri RolYetkileriBll üzerinden tanımlanır.
// =============================================================================

using System.Windows.Forms;
using ToptanSatisTakip.Bll.Base;
using ToptanSatisTakip.Bll.Interfaces;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;

namespace ToptanSatisTakip.Bll.General
{
    /// <summary>
    /// Kullanıcı rolü kartı iş mantığı sınıfı.
    /// Basit kart — varsayılan Single/List yeterlidir.
    /// </summary>
    public class RolBll : BaseGenelBll<Rol>, IBaseGenelBll, IBaseCommonBll
    {
        public RolBll() : base(KartTuru.Rol) { }
        public RolBll(Control ctrl) : base(ctrl, KartTuru.Rol) { }
    }
}