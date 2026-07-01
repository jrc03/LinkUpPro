using AutoMapper;
using FluentValidation;
using LinkUpPro.Application.DTOs.Post;
using LinkUpPro.Application.Interfaces;
using LinkUpPro.Domain.Entities;
using LinkUpPro.Domain.Enums;
using LinkUpPro.Domain.Interfaces;
using System.Text.RegularExpressions;

namespace LinkUpPro.Application.Services
{
    public class PostService : IPostService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IValidator<CreatePostDto> _createValidator;
        private readonly IValidator<UpdatePostDto> _updateValidator;
        private readonly IPostRepository _postRepository;
        private readonly IFileManager _fileManager;
        private readonly IFriendshipService _friendshipService;

        public PostService(IUnitOfWork unitOfWork, IMapper mapper, IValidator<CreatePostDto> createValidator, IValidator<UpdatePostDto> updateValidator, IPostRepository postRepository, IFileManager fileManager, IFriendshipService friendshipService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
            _postRepository = postRepository;
            _fileManager = fileManager;
            _friendshipService = friendshipService;
        }
        public async Task<PostDto> CreatePostAsync(string userId, CreatePostDto dto, Stream? mediaStream = null, string? mediaFileName = null)
        {
            ArgumentNullException.ThrowIfNull(dto);
            await _createValidator.ValidateAndThrowAsync(dto);

            string? mediaUrl = null;

            var post = _mapper.Map<Post>(dto);
            post.Id = Guid.NewGuid();
            post.UserId = userId;

            if (dto.ContentType == "YouTubeVideo")
            {
                var videoId = ExtractYouTubeVideoId(dto.YoutubeUrl) ?? throw new InvalidOperationException("No se pudo extraer el ID del video.");
                mediaUrl = $"https://www.youtube.com/embed/{videoId}";
            }
            else if (dto.ContentType == "Image" && mediaStream != null)
            {
                mediaUrl = _fileManager.Upload(mediaStream, post.Id, "Posts", mediaFileName);
            }

            if (mediaUrl is null)
                throw new NullReferenceException("Se debe indicar un tipo de archivo multimedia");

            post.MediaUrl = mediaUrl;

            await _postRepository.AddAsync(post);
            await _unitOfWork.CompleteAsync();

            var savedPost = await _postRepository.GetPostWithDetailsAsync(post.Id);
            return _mapper.Map<PostDto>(savedPost);
        }

        public async Task<PostDto> UpdatePostAsync(string userId, Guid postId, UpdatePostDto dto, Stream? mediaStream = null, string? mediaFileName = null)
        {
            ArgumentNullException.ThrowIfNull(dto);
            await _updateValidator.ValidateAndThrowAsync(dto);

            var post = await _postRepository.GetById(postId) ?? throw new InvalidOperationException("Ha ocurrido un error inesperado al editar este post");

            if (userId != post.UserId)
                throw new InvalidOperationException("No puedes editar este post, no es de tu propiedad");

            var oldContentType = post.ContentType;
            _mapper.Map(dto, post);

            string? mediaUrl = post.MediaUrl;

            bool isDifferentVideo = false;

            if (oldContentType == "YouTubeVideo")
            {
                isDifferentVideo = ExtractYouTubeVideoId(mediaUrl) != ExtractYouTubeVideoId(dto.YoutubeUrl);
            }

            // si el contenido cambia
            if (oldContentType != dto.ContentType || isDifferentVideo || mediaStream != null)
            {
                if (dto.ContentType == "Image" && mediaStream != null)
                {
                    mediaUrl = _fileManager.Upload(mediaStream, postId, "Posts", mediaFileName, true, post.MediaUrl);
                }
                else if (dto.ContentType == "YouTubeVideo")
                {
                    _fileManager.Delete<Guid>(postId, "Posts");

                    var videoId = ExtractYouTubeVideoId(dto.YoutubeUrl) ?? throw new InvalidOperationException("No se pudo extraer el ID del video.");
                    mediaUrl = $"https://www.youtube.com/embed/{videoId}";
                }
            }

            post.MediaUrl = mediaUrl ?? "";
            post.IsEdited = true;
            post.UpdatedAt = DateTime.UtcNow;

            await _postRepository.UpdateAsync(postId, post);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<PostDto>(post);
        }


        public async Task DeletePostAsync(string userId, Guid postId)
        {
            var post = await _postRepository.GetById(postId) ?? throw new InvalidOperationException("Este post ya fue eliminado");

            if (userId != post.UserId)
                throw new InvalidOperationException("Este post no es de tu propiedad, no puedes eliminarlo");

            post.IsDeleted = true;

            await _postRepository.UpdateAsync(postId, post);
            await _unitOfWork.CompleteAsync();
        }

        public async Task<PostDto?> GetPostByIdAsync(Guid postId, string currentUserId)
        {
            var post = await _postRepository.GetPostWithDetailsAsync(postId) ?? throw new InvalidOperationException("Hubo un error inesperado");

            if (currentUserId != post.UserId)
            {
                if (post.Privacy == PrivacyType.OnlyMe)
                    throw new InvalidOperationException("Este post es privado, no puedes visualizarlo");

                if (post.Privacy == PrivacyType.OnlyFriends && !await _friendshipService.AreFriendsAsync(currentUserId, post.UserId))
                    throw new InvalidOperationException("No eres amigo del autor de la publicación, no puedes ver su post");
            }
            var dto = _mapper.Map<PostDto>(post);

            dto.LikeCount = post.Reactions.Count(x => x.Type == ReactionType.Like);
            dto.DislikeCount = post.Reactions.Count(x => x.Type == ReactionType.Dislike);
            dto.CommentCount = post.Comments.Count(x => !x.IsDeleted);

            return dto;
        }

        public async Task<IReadOnlyList<PostDto>> GetUserPostsAsync(string userId, PostFilterDto? filter = null)
        {
            var posts = (await _postRepository.GetUserPostsWithDetailsAsync(userId)).AsEnumerable();

            if (filter is not null)
            {
                if (!string.IsNullOrWhiteSpace(filter.SearchText))
                    posts = posts.Where(x => x.Content.Contains(filter.SearchText, StringComparison.OrdinalIgnoreCase));

                if (!string.IsNullOrWhiteSpace(filter.ContentType))
                    posts = posts.Where(x => x.ContentType == filter.ContentType);

                if (filter.DateFrom.HasValue)
                    posts = posts.Where(x => x.CreatedAt >= filter.DateFrom.Value);

                if (filter.DateTo.HasValue)
                    posts = posts.Where(x => x.CreatedAt <= filter.DateTo.Value.AddDays(1));

                if (filter.IsEdited.HasValue)
                    posts = posts.Where(x => x.IsEdited == filter.IsEdited.Value);
            }

            return posts.Select(x =>
            {
                var dto = _mapper.Map<PostDto>(x);
                dto.LikeCount = x.Reactions.Count(r => r.Type == ReactionType.Like);
                dto.DislikeCount = x.Reactions.Count(r => r.Type == ReactionType.Dislike);
                dto.CommentCount = x.Comments.Count(c => !c.IsDeleted);
                return dto;
            }).ToList();
        }
        

        public async Task<IReadOnlyList<PostDto>> GetFriendsFeedAsync(string userId, PostFilterDto? filter = null)
        {
            var friendIds = await _friendshipService.GetActiveFriendIdsAsync(userId);

            if (friendIds.Count == 0)
                return new List<PostDto>();

            if (filter?.FriendId is not null)
            {
                if (!friendIds.Contains(filter.FriendId))
                    throw new InvalidOperationException("El usuario seleccionado ya no forma parte de su lista de amigos.");

                friendIds = new List<string> { filter.FriendId };
            }

            var posts = (await _postRepository.GetFriendsFeedAsync(friendIds)).AsEnumerable();

            if (filter is not null)
            {
                if (!string.IsNullOrWhiteSpace(filter.SearchText))
                    posts = posts.Where(x => x.Content.Contains(filter.SearchText, StringComparison.OrdinalIgnoreCase));

                if (!string.IsNullOrWhiteSpace(filter.ContentType))
                    posts = posts.Where(x => x.ContentType == filter.ContentType);

                if (filter.DateFrom.HasValue)
                    posts = posts.Where(x => x.CreatedAt >= filter.DateFrom.Value);

                if (filter.DateTo.HasValue)
                    posts = posts.Where(x => x.CreatedAt <= filter.DateTo.Value.AddDays(1));

                if (filter.IsEdited.HasValue)
                    posts = posts.Where(x => x.IsEdited == filter.IsEdited.Value);
            }

            return posts.Select(x =>
            {
                var dto = _mapper.Map<PostDto>(x);
                dto.LikeCount = x.Reactions.Count(r => r.Type == ReactionType.Like);
                dto.DislikeCount = x.Reactions.Count(r => r.Type == ReactionType.Dislike);
                dto.CommentCount = x.Comments.Count(c => !c.IsDeleted);
                return dto;
            }).ToList();
        }

        public async Task<bool> CanViewPostAsync(Guid postId, string currentUserId)
        {
            var post = await _postRepository.GetById(postId);

            if (post is null || post.IsDeleted)
                return false;

            if (currentUserId == post.UserId)
                return true;

            if (post.Privacy == PrivacyType.OnlyMe)
                return false;

            if (post.Privacy == PrivacyType.OnlyFriends)
                return await _friendshipService.AreFriendsAsync(currentUserId, post.UserId);

            return false;
        }

        public async Task<Dictionary<Guid, (int Likes, int Dislikes, int Comments)>> GetPostCountsAsync(IEnumerable<Guid> postIds)
        {
            return await _postRepository.GetPostCountsAsync(postIds);
        }



        #region private methods
        private static string? ExtractYouTubeVideoId(string? url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return null;

            var match = Regex.Match(url, @"(?:watch\?v=|youtu\.be/|embed/)([\w\-]{11})");

            return match.Success ? match.Groups[1].Value : null;
        }
        #endregion
    }

}