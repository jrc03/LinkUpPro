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
            return await _context.Friendships
               .Include(f => f.User1)
               .Include(f => f.User2)
               .Where(f =>
                   (f.User1Id == userId || f.User2Id == userId) &&
                   f.Status == FriendshipStatus.Active)
               .OrderBy(f => f.User1Id == userId ? f.User2!.Name : f.User1!.Name)
               .ThenBy(f => f.User1Id == userId ? f.User2!.LastName : f.User1!.LastName)
               .AsNoTracking()
               .ToListAsync();
        }

        public async Task<IReadOnlyList<User>> GetAvailableUsersAsync(string currentUserId)
        {
            // Paso 1: IDs de mis amigos activos (en cualquier posición de la relación)
            var friendIds = await _context.Friendships
                .Where(f =>
                    (f.User1Id == currentUserId || f.User2Id == currentUserId) &&
                    f.Status == FriendshipStatus.Active)
                .Select(f => f.User1Id == currentUserId ? f.User2Id : f.User1Id)
                .ToListAsync();

            // Paso 2: IDs con solicitudes pendientes (en CUALQUIER dirección)
            var pendingIds = await _context.FriendRequests
                .Where(r =>
                    (r.SenderId == currentUserId || r.ReceiverId == currentUserId) &&
                    r.Status == FriendRequestStatus.Pending)
                .Select(r => r.SenderId == currentUserId ? r.ReceiverId : r.SenderId)
                .ToListAsync();

            // Paso 3: Todos los usuarios que NO son yo, NO son amigos activos,
            // y NO tienen solicitud pendiente conmigo
            return await _context.Users
                .Where(u =>
                    u.Id != currentUserId &&
                    !friendIds.Contains(u.Id) &&
                    !pendingIds.Contains(u.Id))
                .OrderBy(u => u.Name)
                .ThenBy(u => u.LastName)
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

        public async Task<IReadOnlyList<Friendship>> GetMutualFriendsAsync(string currentUserId, string targetUserId)
        {
            // IDs de amigos míos reales (Usuario Actual Logueado)
            var myFriendIds = await _context.Friendships
                .Where(f => (f.User1Id == currentUserId || f.User2Id == currentUserId) && f.Status == FriendshipStatus.Active)
                .Select(f => f.User1Id == currentUserId ? f.User2Id : f.User1Id)
                .ToListAsync();

            // Buscamos las amistades de Él (targetUserId) que intersectan con mis amigos
            return await _context.Friendships
                .Include(f => f.User1)
                .Include(f => f.User2)
                .Where(f => f.Status == FriendshipStatus.Active &&
                    // Si Él es User1, el amigo mutuo es User2 (y descartamos que sea yo mismo)
                    ((f.User1Id == targetUserId && myFriendIds.Contains(f.User2Id) && f.User2Id != currentUserId) ||
                     // Si Él es User2, el amigo mutuo es User1 (y descartamos que sea yo mismo)
                     (f.User2Id == targetUserId && myFriendIds.Contains(f.User1Id) && f.User1Id != currentUserId)))
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Dictionary<string, int>> GetMutualFriendsCountMapAsync(string userId, IEnumerable<string> friendIds)
        {
            var fIds = friendIds.ToList();
            if (!fIds.Any())
                return new Dictionary<string, int>();

            var internalFriendships = await _context.Friendships
                .Where(f => f.Status == FriendshipStatus.Active &&
                            fIds.Contains(f.User1Id) &&
                            fIds.Contains(f.User2Id))
                .Select(f => new { f.User1Id, f.User2Id })
                .ToListAsync();

            var map = fIds.ToDictionary(id => id, id => 0);

            foreach (var f in internalFriendships)
            {
                if (map.ContainsKey(f.User1Id))
                    map[f.User1Id]++;
                if (map.ContainsKey(f.User2Id))
                    map[f.User2Id]++;
            }

            return map;
        }

        public async Task<Dictionary<string, int>> GetMutualFriendsCountMapForAvailableUsersAsync(string userId, IEnumerable<string> availableUserIds)
        {
            var availIds = availableUserIds.ToList();
            if (!availIds.Any())
                return new Dictionary<string, int>();

            var myFriendIds = await _context.Friendships
                .Where(f => (f.User1Id == userId || f.User2Id == userId) && f.Status == FriendshipStatus.Active)
                .Select(f => f.User1Id == userId ? f.User2Id : f.User1Id)
                .ToListAsync();

            if (!myFriendIds.Any())
                return availIds.ToDictionary(id => id, id => 0);

            var mutualFriendships = await _context.Friendships
                .Where(f => f.Status == FriendshipStatus.Active &&
                            ((myFriendIds.Contains(f.User1Id) && availIds.Contains(f.User2Id)) ||
                             (myFriendIds.Contains(f.User2Id) && availIds.Contains(f.User1Id))))
                .Select(f => new { f.User1Id, f.User2Id })
                .ToListAsync();

            var map = availIds.ToDictionary(id => id, id => 0);

            foreach (var f in mutualFriendships)
            {
                if (map.ContainsKey(f.User1Id))
                    map[f.User1Id]++;
                else if (map.ContainsKey(f.User2Id))
                    map[f.User2Id]++;
            }

            return map;
        }
    }
}
