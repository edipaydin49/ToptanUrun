// =============================================================================
// DOSYA   : DepartmanBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Departman (personel/İK bölümü) kartı iş mantığı.
//           Personel kartlarına atanan departman bilgisini yönetir.
// =============================================================================

using System.Windows.Forms;
using ToptanSatisTakip.Bll.Base;
using ToptanSatisTakip.Bll.Interfaces;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.Entities;

namespace ToptanSatisTakip.Bll.General
{
    /// <summary>
    /// Departman kartı iş mantığı sınıfı.
    /// Basit bir kart olduğundan BaseGenelBll'in varsayılan
    /// Single/List metodları yeterlidir.
    /// </summary>
    public class DepartmanBll : BaseGenelBll<Departman>, IBaseGenelBll, IBaseCommonBll
    {
        public DepartmanBll() : base(KartTuru.Departman) { }
        public DepartmanBll(Control ctrl) : base(ctrl, KartTuru.Departman) { }
    }
}
