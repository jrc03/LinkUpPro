using LinkUpPro.Domain.Entities;
using LinkUpPro.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace LinkUpPro.Infrastructure.Persistence.Repositories
{
    public abstract class GenericRepository<T, TKey> : IGenericRepository<T, TKey>
    where T : BaseEntity<TKey>
    
    {
        private readonly DbContext _context;
        protected DbSet<T> Entities => _context.Set<T>();

        public GenericRepository(DbContext context)
        {
            _context = context;
        }


        public async Task<T> AddAsync(T value)
        {
            EntityEntry<T> result = await Entities.AddAsync(value);
            return result.Entity;
        }

        // Soft
        public async Task<T?> DeleteAsync(TKey id)
        {
            T? entity = await Entities.FindAsync(id);
            if(entity is null)
                return null;
            
            var entry = _context.Entry(entity);
            var property = entry.Metadata.FindProperty("IsDeleted");
            if(property is not null && property.ClrType == typeof(bool))
            {
                entry.Property("IsDeleted").CurrentValue = true;
                entry.State = EntityState.Modified;
            }
            return entity;
        }

        public IQueryable<T> GetAll()
            => Entities.AsNoTracking();

        public async Task<T?> GetById(TKey id)
            => await Entities.FindAsync(id);

        public async Task<T?> UpdateAsync(TKey id, T value)
        {
            var existing = await Entities.FindAsync(id);
            if (existing is null)
                return null;
            
            var entry = _context.Entry(existing);
            var isDeletedProperty = entry.Metadata.FindProperty("IsDeleted");
            bool wasDeleted = false;

            if (isDeletedProperty is not null)
                wasDeleted = (bool)(entry.Property("IsDeleted").CurrentValue ?? false);
            
            entry.CurrentValues.SetValues(value);

            if(isDeletedProperty is not null)
                entry.Property("IsDeleted").CurrentValue = wasDeleted;
            
            return existing;
        }
    }
}