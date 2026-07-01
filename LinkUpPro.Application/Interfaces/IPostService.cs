using LinkUpPro.Application.DTOs.Post;
using LinkUpPro.Domain.Entities;

namespace LinkUpPro.Application.Interfaces
{
    public interface IPostService
    {
        Task<PostDto> CreatePostAsync(string userId, CreatePostDto dto, Stream? mediaStream = null, string? mediaFileName = null);
        Task<PostDto> UpdatePostAsync(string userId, Guid postId, UpdatePostDto dto, Stream? mediaStream = null, string? mediaFileName = null);
        Task DeletePostAsync(string userId, Guid postId);
        Task<PostDto?> GetPostByIdAsync(Guid postId, string currentUserId);
        Task<IReadOnlyList<PostDto>> GetUserPostsAsync(string userId, PostFilterDto? filter = null);
        Task<bool> CanViewPostAsync(Guid postId, string currentUserId);
        Task<IReadOnlyList<PostDto>> GetFriendsFeedAsync(string userId, PostFilterDto? filter = null);
        Task<Dictionary<Guid, (int Likes, int Dislikes, int Comments)>> GetPostCountsAsync(IEnumerable<Guid> postIds);
    }
}