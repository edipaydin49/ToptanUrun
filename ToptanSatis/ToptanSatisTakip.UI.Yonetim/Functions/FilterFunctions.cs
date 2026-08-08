// =============================================================================
// DOSYA   : FilterFunctions.cs
// KATMAN  : ToptanSatisTakip.UI.Yonetim / Functions
// AMAÇ    : Grid listesi için LINQ filtre ifadeleri üreten yardımcı sınıf.
//           BaseListForm.Listele() metodunda DataSource atanırken kullanılır.
//
//           İki overload bulunur:
//             1. Filter<T>(bool aktifKartlariGoster)
//                BaseEntityDurum türevi kartlar için aktif/pasif filtresi.
//                Örn: bll.List(FilterFunctions.Filter<Banka>(aktifKartlariGoster))
//
//             2. Filter<T>(long id)
//                Tek kayıt getirmek için Id filtresi.
//                Örn: bll.Single(FilterFunctions.Filter<Banka>(id))
//
// KULLANIM: BaseListForm.Listele() ve BaseEditForm.Yukle() metodlarında.
// =============================================================================

using System;
using System.Linq.Expressions;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.UI.Yonetim.Functions
{
    /// <summary>
    /// Grid ve form için standart LINQ filtre ifadeleri üretir.
    /// Tüm liste ve düzenleme formlarında tutarlı filtreleme sağlar.
    /// </summary>
    public class FilterFunctions
    {
        /// <summary>
        /// BaseEntityDurum türevi entity'ler için aktif/pasif filtresi üretir.
        /// Liste formunda "Aktif Kartları Göster" toggle'ı bu filtreyi kullanır.
        /// aktifKartlariGoster = true  → sadece Durum = true olanlar (aktif)
        /// aktifKartlariGoster = false → sadece Durum = false olanlar (pasif)
        /// </summary>
        /// <typeparam name="T">BaseEntityDurum türevi entity tipi (Banka, Cari, Stok vb.)</typeparam>
        /// <param name="aktifKartlariGoster">true = aktif, false = pasif kayıtları getir</param>
        public static Expression<Func<T, bool>> Filter<T>(bool aktifKartlariGoster)
            where T : BaseEntityDurum
        {
            return x => x.Durum == aktifKartlariGoster;
        }

        /// <summary>
        /// Tek kayıt getirmek için Id filtresi üretir.
        /// BaseEditForm.Yukle() metodunda mevcut kaydı yüklerken kullanılır.
        /// Hem BaseEntity hem BaseEntityDurum türevleri için geçerlidir.
        /// Kullanım: bll.Single(FilterFunctions.Filter&lt;Banka&gt;(id))
        /// </summary>
        /// <typeparam name="T">BaseEntity türevi herhangi bir entity tipi</typeparam>
        /// <param name="id">Getirilecek kaydın veritabanı Id'si</param>
        public static Expression<Func<T, bool>> Filter<T>(long id)
            where T : BaseEntity
        {
            return x => x.Id == id;
        }
    }
}