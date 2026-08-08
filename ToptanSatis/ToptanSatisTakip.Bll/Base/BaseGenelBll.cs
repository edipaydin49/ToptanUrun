using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Windows.Forms;
using ToptanSatisTakip.Common.Enums;
using ToptanSatisTakip.Common.Functions;
using ToptanSatisTakip.Data.Contexts;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Bll.Base
{
    /// <summary>
    /// Ana veritabanı (ToptanSatisContext) üzerinde çalışan genel BLL tabanı.
    /// Stok, Cari, Fatura gibi tüm ana entity BLL'leri buradan türer.
    /// </summary>
    public class BaseGenelBll<T> : BaseBll<T, ToptanSatisContext> where T : BaseEntity
    {
        private KartTuru _kartTuru;

        public BaseGenelBll() { }
        public BaseGenelBll(Control ctrl) : base(ctrl) { }
        public BaseGenelBll(KartTuru kartTuru) { _kartTuru = kartTuru; }
        public BaseGenelBll(Control ctrl, KartTuru kartTuru) : base(ctrl) { _kartTuru = kartTuru; }

        public virtual BaseEntity Single(Expression<Func<T, bool>> filter)
        {
            return BaseSingle(filter, x => x);
        }

        public virtual IEnumerable<BaseEntity> List(Expression<Func<T, bool>> filter)
        {
            return BaseList(filter, x => x).OrderBy(x => x.Kod).ToList();
        }

        public bool Insert(BaseEntity entity)
        {
            return BaseInsert(entity, x => x.Kod == entity.Kod);
        }

        public virtual bool Insert(BaseEntity entity, Expression<Func<T, bool>> filter)
        {
            return BaseInsert(entity, filter);
        }

        public bool Update(BaseEntity oldEntity, BaseEntity currentEntity)
        {
            return BaseUpdate(oldEntity, currentEntity, x => x.Kod == currentEntity.Kod);
        }

        public bool Update(BaseEntity oldEntity, BaseEntity currentEntity, Expression<Func<T, bool>> filter)
        {
            return BaseUpdate(oldEntity, currentEntity, filter);
        }

        public virtual bool Delete(BaseEntity entity)
        {
            return BaseDelete(entity, _kartTuru);
        }

        public string YeniKodVer()
        {
            return BaseYeniKodVer(_kartTuru.ToName(), x => x.Kod);
        }

        public string YeniKodVer(Expression<Func<T, bool>> filter)
        {
            return BaseYeniKodVer(_kartTuru.ToName(), x => x.Kod, filter);
        }
    }
}