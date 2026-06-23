using System.Runtime.InteropServices;

namespace LinkUpPro.Domain.Interfaces
{
    public interface IGenericRepository<T, TKey>
    {
        Task<T> AddAsync(T value);
        Task<T?> GetById(TKey id);
        IQueryable<T> GetAll();
        Task<T?> UpdateAsync(TKey id, T value);
        Task<T?> DeleteAsync(TKey id);
    }
}