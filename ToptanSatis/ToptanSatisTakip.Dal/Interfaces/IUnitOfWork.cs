using System;
using System.Threading;
using System.Threading.Tasks;

namespace ToptanSatisTakip.Dal.Interfaces
{
    public interface IUnitOfWork<T> : IDisposable where T : class
    {
        IRepository<T> Rep { get; }
        bool Save();
        bool SaveSessiz();
        Task<bool> SaveAsync(CancellationToken ct);
    }
}