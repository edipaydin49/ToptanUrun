// =============================================================================
// DOSYA   : MailParametreBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : E-posta parametre kartı iş mantığı.
//           SMTP sunucu ayarlarını yönetir.
//           Otomatik e-posta bildirimleri (tahsilat hatırlatma, vade uyarısı) için kullanılır.
//           Şifre Crypto ile şifreli saklanır.
// =============================================================================

using System.Windows.Forms;
using ToptanSatisTakip.Bll.Base;
using ToptanSatisTakip.Bll.Interfaces;
using ToptanSatisTakip.Model.Entities;

namespace ToptanSatisTakip.Bll.General
{
    /// <summary>
    /// E-posta parametre kartı iş mantığı sınıfı.
    /// Basit kart — varsayılan Single/List yeterlidir.
    /// SMTP şifresi Crypto.Encrypt ile şifrelenmelidir.
    /// </summary>
    public class MailParametreBll : BaseGenelBll<MailParametre>, IBaseGenelBll, IBaseCommonBll
    {
        public MailParametreBll() { }
        public MailParametreBll(Control ctrl) : base(ctrl) { }
    }
}