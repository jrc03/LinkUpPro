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
               .AsNoTracking()
               .ToListAsync();
        }

        public async Task<IReadOnlyList<Friendship>> GetAvailableUsersAsync(string userId)
        {
            // Retorna amistades donde el usuario NO participa (para derivar usuarios disponibles)
            // La lógica completa de "usuarios disponibles" se construirá en el servicio y el controlador
            var friendIds = await _context.Friendships
                .Where(f =>
                    (f.User1Id == userId || f.User2Id == userId) &&
                    f.Status == FriendshipStatus.Active)
                .Select(f => f.User1Id == userId ? f.User2Id : f.User1Id)
                .ToListAsync();

            return await _context.Friendships
                .Where(f => !friendIds.Contains(f.User1Id) && !friendIds.Contains(f.User2Id))
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IReadOnlyList<Friendship>> GetMutualFriendsAsync(string userId, string otherUserId)
        {
            // IDs de amigos del usuario actual
            var myFriendIds = await _context.Friendships
                .Where(f =>
                    (f.User1Id == userId || f.User2Id == userId) &&
                    f.Status == FriendshipStatus.Active)
                .Select(f => f.User1Id == userId ? f.User2Id : f.User1Id)
                .ToListAsync();

            // Amistades del otro usuario que intersectan con los míos
            return await _context.Friendships
                .Include(f => f.User1)
                .Include(f => f.User2)
                .Where(f =>
                    (f.User1Id == otherUserId || f.User2Id == otherUserId) &&
                    f.Status == FriendshipStatus.Active &&
                    (myFriendIds.Contains(f.User1Id) || myFriendIds.Contains(f.User2Id)))
                .AsNoTracking()
                .ToListAsync();
        }
    }
}