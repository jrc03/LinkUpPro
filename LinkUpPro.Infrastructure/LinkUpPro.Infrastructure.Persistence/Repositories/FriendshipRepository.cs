using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LinkUpPro.Domain.Entities;
using LinkUpPro.Domain.Enums;
using LinkUpPro.Domain.Interfaces;
using LinkUpPro.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace LinkUpPro.Infrastructure.Persistence.Repositories
{
    public class FriendshipRepository(AppDbContext context) : GenericRepository<Friendship, Guid>(context), IFriendshipRepository
    {
        public async Task<bool> AreFriendsActiveAsync(string userId1, string userId2)
        {
            return await _context.Friendships
            .AnyAsync(f =>
                    (f.User1Id == userId1 && f.User2Id == userId2 ||
                     f.User1Id == userId2 && f.User2Id == userId1) &&
                    f.Status == FriendshipStatus.Active);
        }

        public async Task<IReadOnlyList<Friendship>> GetActiveFriendsAsync(string userId)
        {
            // Corregido Media #7: el repositorio no decide el orden de presentación.
            return await _context.Friendships
               .Include(f => f.User1)
               .Include(f => f.User2)
               .Where(f =>
                   (f.User1Id == userId || f.User2Id == userId) &&
                   f.Status == FriendshipStatus.Active)
               .AsNoTracking()
               .ToListAsync();
        }

        public async Task<int> CountActiveFriendsAsync(string userId)
        {
            return await _context.Friendships
                .CountAsync(f =>
                    (f.User1Id == userId || f.User2Id == userId) &&
                    f.Status == FriendshipStatus.Active);
        }

        public async Task<IReadOnlyList<string>> GetActiveFriendIdsAsync(string userId)
        {
            return await _context.Friendships
                .Where(f =>
                    (f.User1Id == userId || f.User2Id == userId) &&
                    f.Status == FriendshipStatus.Active)
                .Select(f => f.User1Id == userId ? f.User2Id : f.User1Id)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Friendship?> GetActiveFriendshipByIdAsync(Guid friendshipId, string currentUserId)
        {
            return await _context.Friendships
                .Include(f => f.User1)
                .Include(f => f.User2)
                .AsNoTracking()
                .FirstOrDefaultAsync(f =>
                    f.Id == friendshipId &&
                    (f.User1Id == currentUserId || f.User2Id == currentUserId) &&
                    f.Status == FriendshipStatus.Active);
        }

        public async Task<IReadOnlyList<(string User1Id, string User2Id)>> GetActiveFriendshipPairsBetweenUserSetsAsync(IEnumerable<string> leftUserIds, IEnumerable<string> rightUserIds)
        {
            // Corregido Media #8: el repositorio retorna pares primitivos; el service calcula intersecciones.
            var leftIds = leftUserIds.Where(id => !string.IsNullOrWhiteSpace(id)).Distinct().ToList();
            var rightIds = rightUserIds.Where(id => !string.IsNullOrWhiteSpace(id)).Distinct().ToList();

            if (!leftIds.Any() || !rightIds.Any())
                return new List<(string User1Id, string User2Id)>();

            var pairs = await _context.Friendships
                .Where(f => f.Status == FriendshipStatus.Active &&
                            ((leftIds.Contains(f.User1Id) && rightIds.Contains(f.User2Id)) ||
                             (leftIds.Contains(f.User2Id) && rightIds.Contains(f.User1Id))))
                .Select(f => new { f.User1Id, f.User2Id })
                .AsNoTracking()
                .ToListAsync();

            return pairs.Select(f => (f.User1Id, f.User2Id)).ToList();
        }

        public async Task<IReadOnlyList<User>> GetUsersExceptAsync(string currentUserId, string? search = null)
        {
            // Corregido Alta #6: la disponibilidad se decide en el service; aquí solo se trae el conjunto base.
            var query = _context.Users
                .Where(u => u.Id != currentUserId);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(u =>
                    u.Name.Contains(term) ||
                    u.LastName.Contains(term) ||
                    (u.Name + " " + u.LastName).Contains(term));
            }

            return await query
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IReadOnlyList<User>> GetUsersByIdsAsync(IEnumerable<string> userIds)
        {
            var ids = userIds.Where(id => !string.IsNullOrWhiteSpace(id)).Distinct().ToList();
            if (!ids.Any())
                return new List<User>();

            return await _context.Users
                .Where(u => ids.Contains(u.Id))
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Friendship?> GetByUsersAsync(string userId1, string userId2)
        {
            // Buscamos en cualquier dirección (User1 -> User2 o User2 -> User1)
            // y en cualquier estado (Active, Deleted)
            return await _context.Friendships
                .Include(f => f.User1)
                .Include(f => f.User2)
                .FirstOrDefaultAsync(f =>
                    (f.User1Id == userId1 && f.User2Id == userId2) ||
                    (f.User1Id == userId2 && f.User2Id == userId1));
        }

        public async Task<User?> GetUserByIdAsync(string id)
        {
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == id);
        }

    }
}
