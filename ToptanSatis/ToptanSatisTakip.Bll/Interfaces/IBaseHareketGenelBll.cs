using System.Collections.Generic;
using ToptanSatisTakip.Model.Entities.Base;

namespace ToptanSatisTakip.Bll.Interfaces
{
    public interface IBaseHareketGenelBll
    {
        bool Insert(IList<BaseHareketEntity> entities);
        bool Update(IList<BaseHareketEntity> entities);
        bool Delete(IList<BaseHareketEntity> entities);
    }
}