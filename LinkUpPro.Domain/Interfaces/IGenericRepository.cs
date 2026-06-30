using LinkUpPro.Domain.Entities;
using System.Runtime.InteropServices;

namespace LinkUpPro.Domain.Interfaces
{
    public interface IGenericRepository<T, TKey> where T : BaseEntity<TKey>
    {
        Task<T> AddAsync(T value);
        Task<T?> GetById(TKey id);
        IQueryable<T> GetAll(bool trackChanges = false);
        Task<IReadOnlyList<T>> GetAllAsync(bool trackChanges = false);
        Task<T?> UpdateAsync(TKey id, T value);
        Task<T?> DeleteAsync(TKey id);
    }
}
