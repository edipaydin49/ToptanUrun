// =============================================================================
// DOSYA   : PersonelBll.cs
// KATMAN  : ToptanSatisTakip.Bll / General
// AMAÇ    : Personel/İK kartı iş mantığı.
//           Şirket çalışanlarının şube/departman ataması, işe giriş-çıkış ve
//           maaş bilgisini yönetir. Şube ve departman adları join ile
//           doldurulur.
// =============================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Windows.Forms;
using ToptanSatisTakip.Bll.Base;
using ToptanSatisTakip.Bll.Interfaces;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Model.DTO;
using ToptanSatisTakip.Model.Entities;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Bll.General
{
    /// <summary>
    /// Personel kartı iş mantığı sınıfı.
    /// Şube ve departman alanları join ile doldurulur.
    /// </summary>
    public class PersonelBll : BaseGenelBll<Personel>, IBaseGenelBll, IBaseCommonBll
    {
        public PersonelBll() : base(KartTuru.Personel) { }
        public PersonelBll(Control ctrl) : base(ctrl, KartTuru.Personel) { }

        /// <summary>
        /// Tek personel kaydını düzenleme formuna uygun PersonelS DTO ile döndürür.
        /// </summary>
        public override BaseEntity Single(Expression<Func<Personel, bool>> filter)
        {
            return BaseSingle(filter, x => new PersonelS
            {
                Id = x.Id,
                Kod = x.Kod,
                Adi = x.Adi,
                Soyadi = x.Soyadi,
                TcKimlikNo = x.TcKimlikNo,
                Telefon = x.Telefon,
                Email = x.Email,
                SubeId = x.SubeId,
                SubeAdi = x.Sube.SubeAdi,
                DepartmanId = x.DepartmanId,
                DepartmanAdi = x.Departman.DepartmanAdi,
                Gorevi = x.Gorevi,
                IseGirisTarihi = x.IseGirisTarihi,
                IstenCikisTarihi = x.IstenCikisTarihi,
                Maas = x.Maas,
                Aciklama = x.Aciklama,
                Durum = x.Durum
            });
        }

        /// <summary>
        /// Personel listesini grid görünümüne uygun PersonelL DTO ile döndürür.
        /// Soyad + Ada göre sıralıdır.
        /// </summary>
        public override IEnumerable<BaseEntity> List(Expression<Func<Personel, bool>> filter)
        {
            return BaseList(filter, x => new PersonelL
            {
                Id = x.Id,
                Kod = x.Kod,
                Adi = x.Adi,
                Soyadi = x.Soyadi,
                TcKimlikNo = x.TcKimlikNo,
                Telefon = x.Telefon,
                Email = x.Email,
                SubeAdi = x.Sube.SubeAdi,
                DepartmanAdi = x.Departman.DepartmanAdi,
                Gorevi = x.Gorevi,
                IseGirisTarihi = x.IseGirisTarihi,
                IstenCikisTarihi = x.IstenCikisTarihi,
                Maas = x.Maas,
                Aciklama = x.Aciklama
            }).OrderBy(x => x.Soyadi).ThenBy(x => x.Adi).ToList();
        }
    }
}
