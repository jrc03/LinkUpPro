using LinkUpPro.Domain.Entities;

namespace LinkUpPro.Domain.Interfaces
{
    public interface IFriendshipRepository : IGenericRepository<Friendship, Guid>
    {
        Task<bool> AreFriendsActiveAsync(string userId1, string userId2);
        Task<IReadOnlyList<Friendship>> GetActiveFriendsAsync(string userId);
        Task<IReadOnlyList<Friendship>> GetMutualFriendsAsync(string currentUserId, string targetUserId);
        Task<Friendship?> GetByUsersAsync(string userId1, string userId2);

        // Retorna los USUARIOS (no amistades) disponibles para enviar solicitud
        // Un usuario es "disponible" si: está activo, no es el propio usuario,
        // no tiene amistad activa con él, y no hay solicitud pendiente entre ellos
        Task<IReadOnlyList<User>> GetAvailableUsersAsync(string currentUserId);

        Task<User?> GetUserByIdAsync(string id);
        Task<Dictionary<string, int>> GetMutualFriendsCountMapAsync(string userId, IEnumerable<string> friendIds);
        Task<Dictionary<string, int>> GetMutualFriendsCountMapForAvailableUsersAsync(string userId, IEnumerable<string> availableUserIds);
    }
}