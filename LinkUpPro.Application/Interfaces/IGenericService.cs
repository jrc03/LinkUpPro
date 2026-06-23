using LinkUpPro.Domain.Entities;

namespace LinkUpPro.Application.Interfaces
{
    public interface IGenericService<TEntity, TDto, TKey> 
        where TDto : class 
        where TEntity : BaseEntity<TKey>
    {
        Task<TDto?> AddAsync(TDto dto);
        Task<TDto?> UpdateAsync(TDto dto, TKey id);
        Task<bool> DeleteAsync(TKey id);
        Task<TDto?> GetByIdAsync(TKey id);
        Task<IReadOnlyList<TDto>> GetAllAsync();
    }
}