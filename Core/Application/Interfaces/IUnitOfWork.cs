using Domain.Entities;

namespace Application.Interfaces
{
    public interface IUnitOfWork : IAsyncDisposable
    {
        Task<int> SaveAsync();
        int Save();
        IGenericRepository<T> GetRepository<T>() where T : BaseEntity, new();
    }
}
