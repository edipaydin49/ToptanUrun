// =============================================================================
// DOSYA   : FiltreBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Grid filtre şablonu iş mantığı.
//           Kullanıcıların kaydettiği grid filtreleme şablonlarını yönetir.
//           Hangi listeye ait olduğu KartTuru ile belirlenir.
//           Kullanıcı aynı filtreyi her seferinde tekrar kurmak zorunda kalmaz.
// =============================================================================

using System.Windows.Forms;
using ToptanSatisTakip.Bll.Base;
using ToptanSatisTakip.Bll.Interfaces;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;

namespace ToptanSatisTakip.Bll.General
{
    /// <summary>
    /// Grid filtre şablonu iş mantığı sınıfı.
    /// Basit kart — varsayılan Single/List yeterlidir.
    /// </summary>
    public class FiltreBll : BaseGenelBll<Filtre>, IBaseCommonBll
    {
        public FiltreBll() : base(KartTuru.Filtre) { }
        public FiltreBll(Control ctrl) : base(ctrl, KartTuru.Filtre) { }
    }
}