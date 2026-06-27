using LinkUpPro.Domain.Entities;
using LinkUpPro.Domain.Interfaces;
using LinkUpPro.Infrastructure.Identity.Entities;
using LinkUpPro.Infrastructure.Persistence.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LinkUpPro.Infrastructure.Persistence.Repositories
{
    public class UserRepository : GenericRepository<User, string>, IUserRepository
    {
        private readonly UserManager<AppUser> _userManager;

        public UserRepository(AppDbContext context, UserManager<AppUser> userManager) : base(context)
        {
            _userManager = userManager;
        }

        public async Task<bool> GetUserByPhoneAsync(string phone)
        {
            return await _context.Users.AnyAsync(x => x.Phone == phone);
        }

        public async Task<List<string>> GetActiveUserIdsAsync(IEnumerable<string> userIds)
        {
            if (userIds == null || !userIds.Any())
                return new List<string>();

            var ids = userIds.Where(id => !string.IsNullOrWhiteSpace(id)).ToList();
            return await _userManager.Users
                .Where(u => ids.Contains(u.Id) && u.EmailConfirmed)
                .Select(u => u.Id)
                .ToListAsync();
        }

        public async Task<List<string>> SearchActiveUserIdsByUserNameAsync(string search)
        {
            if (string.IsNullOrWhiteSpace(search))
                return new List<string>();

            var term = search.Trim();
            return await _userManager.Users
                .Where(u => u.EmailConfirmed &&
                            u.UserName != null &&
                            u.UserName.Contains(term))
                .Select(u => u.Id)
                .ToListAsync();
        }

        public async Task<Dictionary<string, string>> GetUsernamesAsync(IEnumerable<string> userIds)
        {
            if (userIds == null || !userIds.Any())
                return new Dictionary<string, string>();

            var ids = userIds.Where(id => !string.IsNullOrWhiteSpace(id)).ToList();
            return await _userManager.Users
                .Where(u => ids.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id, u => u.UserName ?? "");
        }
    }
}