using System.Linq.Expressions;

namespace Application.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        bool Add(T entity);
        void AddRange(IEnumerable<T> entities);
        bool Update(T entity);
        void UpdateRange(IEnumerable<T> entities);
        bool Delete(T entity);
        void DeleteRange(IEnumerable<T> entities);
        Task<bool> DeleteByIdAsync(int id);
        Task<T> GetById(int id);
        IQueryable<T> GetAll();
        IQueryable<T> GetWhere(Expression<Func<T, bool>> predicate);
    }
}
