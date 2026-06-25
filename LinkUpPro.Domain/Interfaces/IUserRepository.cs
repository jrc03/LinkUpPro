using LinkUpPro.Domain.Entities;

namespace LinkUpPro.Domain.Interfaces
{
    public interface IUserRepository : IGenericRepository<User, string>
    {
        Task<bool> GetUserByPhoneAsync(string phone);
    }

}