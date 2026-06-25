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

        public async Task<Friendship?> GetByUsersAsync(string userId1, string userId2)
        {
            // Buscamos en cualquier dirección (User1 -> User2 o User2 -> User1)
            // y en cualquier estado (Active, Deleted)
            return await _context.Friendships
                .FirstOrDefaultAsync(f =>
                    (f.User1Id == userId1 && f.User2Id == userId2) ||
                    (f.User1Id == userId2 && f.User2Id == userId1));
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
    }
}