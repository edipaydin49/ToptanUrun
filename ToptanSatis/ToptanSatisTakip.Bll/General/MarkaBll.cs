// =============================================================================
// DOSYA   : MarkaBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Marka kartı iş mantığı.
//           Stok kartlarına atanan marka bilgisini yönetir.
//           Marka bazlı stok filtrelemesi için kullanılır.
// =============================================================================

using System.Windows.Forms;
using ToptanSatisTakip.Bll.Base;
using ToptanSatisTakip.Bll.Interfaces;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;

namespace ToptanSatisTakip.Bll.General
{
    /// <summary>
    /// Marka kartı iş mantığı sınıfı.
    /// Basit bir kart olduğundan BaseGenelBll'in varsayılan
    /// Single/List metodları yeterlidir.
    /// </summary>
    public class MarkaBll : BaseGenelBll<Marka>, IBaseGenelBll, IBaseCommonBll
    {
        public MarkaBll() : base(KartTuru.Marka) { }
        public MarkaBll(Control ctrl) : base(ctrl, KartTuru.Marka) { }
    }
}