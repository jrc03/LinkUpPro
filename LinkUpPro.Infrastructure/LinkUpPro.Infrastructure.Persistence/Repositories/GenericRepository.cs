using LinkUpPro.Domain.Entities;
using LinkUpPro.Domain.Interfaces;
using LinkUpPro.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace LinkUpPro.Infrastructure.Persistence.Repositories
{
    public class GenericRepository<T, TKey> : IGenericRepository<T, TKey>
    where T : BaseEntity<TKey>
    
    {
        protected readonly AppDbContext _context;
        protected DbSet<T> Entities => _context.Set<T>();

        public GenericRepository(AppDbContext context)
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
            if (entity is null)
                return null;
            
            var entry = _context.Entry(entity);
            var property = entry.Metadata.FindProperty("IsDeleted");
            if (property is not null && property.ClrType == typeof(bool))
            {
                entry.Property("IsDeleted").CurrentValue = true;
                entry.State = EntityState.Modified;
            }
            // Para evitar cualquier inconveniente llamando esto donde no se debe
            else
            {
                throw new InvalidOperationException($"La entidad {typeof(T).Name} no soporta borrado lógico (no tiene la propiedad IsDeleted).");
            }
            return entity;
        }

        public IQueryable<T> GetAll(bool trackChanges = false)
            => trackChanges ? Entities : Entities.AsNoTracking();

        public async Task<IReadOnlyList<T>> GetAllAsync(bool trackChanges = false)
            => await GetAll(trackChanges).ToListAsync();

        public async Task<T?> GetById(TKey id)
            => await Entities.FindAsync(id);

        public async Task<T?> UpdateAsync(TKey id, T value)
        {
            var existing = await Entities.FindAsync(id);
            if (existing is null)
                return null;
            
            // Forzar que el Id coincida para evitar excepciones al actualizar la clave primaria en EF
            value.Id = id;

            var entry = _context.Entry(existing);
            var isDeletedProperty = entry.Metadata.FindProperty("IsDeleted");
            bool wasDeleted = false;

            if (isDeletedProperty is not null)
                wasDeleted = (bool)(entry.Property("IsDeleted").CurrentValue ?? false);
            
            entry.CurrentValues.SetValues(value);

            if (isDeletedProperty is not null)
                entry.Property("IsDeleted").CurrentValue = wasDeleted;
            
            // Evitar que la fecha de creación original se sobrescriba
            var createdAtProperty = entry.Metadata.FindProperty("CreatedAt");
            if (createdAtProperty is not null)
            {
                entry.Property("CreatedAt").IsModified = false;
            }

            return existing;
        }
    }
}
