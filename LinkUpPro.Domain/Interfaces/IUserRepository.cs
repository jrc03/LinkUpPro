using LinkUpPro.Domain.Entities;

namespace LinkUpPro.Domain.Interfaces
{
    public interface IUserRepository : IGenericRepository<User, string>
    {
        Task<bool> GetUserByPhoneAsync(string phone);
        Task<List<string>> GetActiveUserIdsAsync(IEnumerable<string> userIds);
        Task<List<string>> SearchActiveUserIdsByUserNameAsync(string search);
        Task<Dictionary<string, string>> GetUsernamesAsync(IEnumerable<string> userIds);
    }

}