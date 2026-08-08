// =============================================================================
// DOSYA   : IBaseHareketSelectBll.cs
// KATMAN  : ToptanSatisTakip.Bll / Interfaces
// AMAÇ    : Alt tablo (hareket/kalem) sorgulama arayüzü.
//           KasaHareketleriBll, MakbuzHareketleriBll gibi hareket
//           sınıflarının List metodunu zorunlu kılar.
//           T: filtreleme yapılacak entity tipi (BaseHareketEntity türevi)
// =============================================================================

using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Bll.Interfaces
{
    /// <summary>
    /// Hareket/alt tablo BLL sınıfları için sorgulama arayüzü.
    /// Bu interface'i implement eden her BLL, filtreli liste metodu sağlar.
    /// </summary>
    /// <typeparam name="T">Filtrelenecek entity tipi (BaseHareketEntity türevi)</typeparam>
    public interface IBaseHareketSelectBll<T>
    {
        /// <summary>
        /// Verilen LINQ filtresiyle hareket listesini döndürür.
        /// </summary>
        /// <param name="filter">LINQ filtre ifadesi</param>
        IEnumerable<BaseHareketEntity> List(Expression<Func<T, bool>> filter);
    }
}