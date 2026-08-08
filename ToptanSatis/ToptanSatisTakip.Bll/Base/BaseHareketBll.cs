using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using ToptanSatisTakip.Bll.Functions;
using ToptanSatisTakip.Bll.Interfaces;
using ToptanSatisTakip.Dal.Base;
using ToptanSatisTakip.Dal.Interfaces;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Bll.Base
{
    public class BaseHareketBll<T, TContext> : IBaseBll, IBaseHareketGenelBll
        where T : BaseHareketEntity
        where TContext : DbContext
    {
        private IUnitOfWork<T> _uow;

        protected IQueryable<TResult> List<TResult>(
            Expression<Func<T, bool>> filter,
            Expression<Func<T, TResult>> selector)
        {
            GeneralFunctions.CreateOfUnitOfWork<T, TContext>(ref _uow);
            return _uow.Rep.Select(filter, selector);
        }

        protected TResult Single<TResult>(
            Expression<Func<T, bool>> filter,
            Expression<Func<T, TResult>> selector)
        {
            GeneralFunctions.CreateOfUnitOfWork<T, TContext>(ref _uow);
            return _uow.Rep.Find(filter, selector);
        }

        /// <summary>
        /// Farklı entity tiplerini sorgulamak için generic yardımcı.
        /// CariEkstreBll gibi birden fazla tabloyu kullanan BLL'lerde kullanılır.
        /// </summary>
        protected IEnumerable<TResult> ListEntity<TEntity, TResult>(
            Expression<Func<TEntity, bool>> filter,
            Expression<Func<TEntity, TResult>> selector)
            where TEntity : class
        {
            IUnitOfWork<TEntity> uow = new UnitOfWork<TEntity>(
                (TContext)Activator.CreateInstance(typeof(TContext),
                    GeneralFunctions.GetConnectionString()));
            try
            {
                return uow.Rep.Select(filter, selector).ToList();
            }
            finally
            {
                uow.Dispose();
            }
        }

        public virtual bool InsertSingle(BaseHareketEntity entity)
        {
            GeneralFunctions.CreateOfUnitOfWork<T, TContext>(ref _uow);
            _uow.Rep.Insert(entity.EntityConvert<T>());
            return _uow.Save();
        }

        public virtual bool Insert(IList<BaseHareketEntity> entities)
        {
            GeneralFunctions.CreateOfUnitOfWork<T, TContext>(ref _uow);
            _uow.Rep.Insert(entities.EntityListConvert<T>());
            return _uow.Save();
        }

        /// <summary>
        /// InsertSingle() ile aynı işi yapar ancak hata durumunda kullanıcıya
        /// mesaj kutusu GÖSTERMEZ (bkz. IUnitOfWork.SaveSessiz). İşlem
        /// Günlüğü gibi "en iyi çaba" ile yazılması, başarısız olursa
        /// sessizce yutulması gereken kayıtlar için kullanılır.
        /// </summary>
        public bool InsertSingleSessiz(BaseHareketEntity entity)
        {
            GeneralFunctions.CreateOfUnitOfWork<T, TContext>(ref _uow);
            _uow.Rep.Insert(entity.EntityConvert<T>());
            return _uow.SaveSessiz();
        }

        /// <summary>Insert() ile aynı işi yapar, sessiz sürümü — bkz. InsertSingleSessiz.</summary>
        public bool InsertSessiz(IList<BaseHareketEntity> entities)
        {
            GeneralFunctions.CreateOfUnitOfWork<T, TContext>(ref _uow);
            _uow.Rep.Insert(entities.EntityListConvert<T>());
            return _uow.SaveSessiz();
        }

        public virtual bool Update(IList<BaseHareketEntity> entities)
        {
            GeneralFunctions.CreateOfUnitOfWork<T, TContext>(ref _uow);
            _uow.Rep.Update(entities.EntityListConvert<T>());
            return _uow.Save();
        }

        public virtual bool Delete(IList<BaseHareketEntity> entities)
        {
            GeneralFunctions.CreateOfUnitOfWork<T, TContext>(ref _uow);
            _uow.Rep.Delete(entities.EntityListConvert<T>());
            return _uow.Save();
        }

        public void Dispose()
        {
            if (_uow != null) _uow.Dispose();
        }
    }
}