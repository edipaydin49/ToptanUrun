// =============================================================================
// DOSYA   : KurumBilgileriBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Kurum/firma bilgileri iş mantığı.
//           Fatura, irsaliye ve makbuz başlıklarında görünen firma bilgilerini yönetir.
//           Sistemde yalnızca tek bir kayıt bulunur.
//           Vergi no, adres, IBAN, logo gibi bilgileri içerir.
// =============================================================================

using System;
using System.Linq.Expressions;
using System.Windows.Forms;
using ToptanSatisTakip.Bll.Base;
using ToptanSatisTakip.Bll.Interfaces;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Bll.General
{
    /// <summary>
    /// Kurum bilgileri iş mantığı sınıfı.
    /// Sistemde tek kayıt olduğundan List metodu nadiren kullanılır.
    /// </summary>
    public class KurumBilgileriBll : BaseGenelBll<KurumBilgileri>, IBaseGenelBll, IBaseCommonBll
    {
        public KurumBilgileriBll() { }
        public KurumBilgileriBll(Control ctrl) : base(ctrl) { }

        /// <summary>
        /// Kurum bilgilerini düzenleme formuna uygun KurumBilgileriS DTO ile döndürür.
        /// Şehir string olarak tutulur (Il/Ilce bağımlılığı kaldırıldı).
        /// </summary>
        public override BaseEntity Single(Expression<Func<KurumBilgileri, bool>> filter)
        {
            return BaseSingle(filter, x => new KurumBilgileriS
            {
                Id = x.Id,
                Kod = x.Kod,
                KurumAdi = x.KurumAdi,
                VergiNo = x.VergiNo,
                VergiDairesi = x.VergiDairesi,
                Adres = x.Adres,
                Sehir = x.Sehir,
                Telefon = x.Telefon,
                Fax = x.Fax,
                Email = x.Email,
                Web = x.Web
            });
        }
    }
}