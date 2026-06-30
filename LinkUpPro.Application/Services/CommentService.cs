using AutoMapper;
using FluentValidation;
using LinkUpPro.Application.DTOs.Comment;
using LinkUpPro.Application.Interfaces;
using LinkUpPro.Domain.Entities;
using LinkUpPro.Domain.Enums;
using LinkUpPro.Domain.Interfaces;

namespace LinkUpPro.Application.Services
{
    public class CommentService : ICommentService
    {
        private readonly ICommentRepository _commentRepository;
        private readonly IPostRepository _postRepository;
        private readonly IPostService _postService;
        private readonly IFriendshipService _friendshipService;
        private readonly INotificationService _notificationService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly AbstractValidator<CreateCommentDto> _createValidator;
        private readonly AbstractValidator<UpdateCommentDto> _updateValidator;

        public CommentService(ICommentRepository commentRepository, IPostRepository postRepository, IUnitOfWork unitOfWork, IMapper mapper, AbstractValidator<CreateCommentDto> createValidator, AbstractValidator<UpdateCommentDto> updateValidator, IFriendshipService friendshipService, IPostService postService, INotificationService notificationService)
        {
            _commentRepository = commentRepository;
            _postRepository = postRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
            _friendshipService = friendshipService;
            _postService = postService;
            _notificationService = notificationService;
        }

        public async Task<CommentDto> CreateCommentAsync(string userId, CreateCommentDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);
            await _createValidator.ValidateAndThrowAsync(dto);

            // Verificaciones del post
            var post = await _postRepository.GetById(dto.PostId) ?? throw new InvalidOperationException("La publicación no existe.");

            if (!post.AllowComments)
                throw new InvalidOperationException("La publicación no permite comentarios.");

            // Verificación de si el user puede ver/comentarf el post
            if (!await _postService.CanViewPostAsync(dto.PostId, userId))
                throw new InvalidOperationException("No puedes comentar este post.");

            Comment? parentComment = null;
            if (dto.ParentCommentId != null)
            {
                parentComment = await _commentRepository.GetById(dto.ParentCommentId.Value) ?? throw new InvalidOperationException("El comentario que intenta responder no existe");

                if (parentComment.PostId != dto.PostId)
                    throw new InvalidOperationException("El comentario no pertenece a esta publicación");
            }
            var comment = _mapper.Map<Comment>(dto);
            comment.Id = Guid.NewGuid();
            comment.UserId = userId;

            await _commentRepository.AddAsync(comment);
            await _unitOfWork.CompleteAsync();

            if (dto.ParentCommentId is null)
            {
                await _notificationService.CreateNotificationAsync(
                    NotificationType.Comment, userId, post.UserId, dto.PostId, null);
            }
            else
            {
                await _notificationService.CreateNotificationAsync(
                    NotificationType.Reply, userId, parentComment!.UserId, dto.PostId, parentComment.Id);
            }

            var savedComment = await _commentRepository.GetCommentWithUserAsync(comment.Id);
            return _mapper.Map<CommentDto>(savedComment);
        }

        public async Task<CommentDto> UpdateCommentAsync(string userId, Guid commentId, UpdateCommentDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);
            await _updateValidator.ValidateAndThrowAsync(dto);

            var comment = await _commentRepository.GetById(commentId) ?? throw new InvalidOperationException("El comentario no existe.");

            if (userId != comment.UserId)
                throw new InvalidOperationException("No puedes editar este comentario.");

            _mapper.Map(dto, comment);
            comment.IsEdited = true;
            comment.UpdatedAt = DateTime.UtcNow;

            await _commentRepository.UpdateAsync(commentId, comment);
            await _unitOfWork.CompleteAsync();

            var savedComment = await _commentRepository.GetCommentWithUserAsync(commentId);
            return _mapper.Map<CommentDto>(savedComment);
        }
        public async Task DeleteCommentAsync(string userId, Guid commentId)
        {
            var comment = await _commentRepository.GetById(commentId) ?? throw new InvalidOperationException("Ha ocurrido un error inesperado");

            if (userId != comment.UserId)
                throw new InvalidOperationException("No puedes eliminar este comentario");

            if (!await _commentRepository.HasRepliesAsync(commentId))
            {
                await _commentRepository.HardDeleteAsync(commentId);
                await _unitOfWork.CompleteAsync();
            }
            else
            {
                comment.Content = "Este comentario fue eliminado";
                await _commentRepository.UpdateAsync(commentId, comment);
                await _commentRepository.DeleteAsync(commentId);
                await _unitOfWork.CompleteAsync();
            }
        }

        public async Task<IReadOnlyList<CommentDto>> GetPostCommentsAsync(Guid postId, string currentUserId)
        {
            var post = await _postRepository.GetById(postId)
                ?? throw new InvalidOperationException("La publicación no existe.");

            if (!await _postService.CanViewPostAsync(postId, currentUserId))
                throw new InvalidOperationException("No tienes permiso para ver esta publicación.");

            var comments = await _commentRepository.GetPostCommentsAsync(postId);

            var idsWithReplies = comments
                .Where(c => c.ParentCommentId.HasValue)
                .Select(c => c.ParentCommentId!.Value)
                .ToHashSet();

            var filtered = new List<Comment>(comments.Count);
            foreach (var comment in comments)
            {
                if (comment.IsDeleted && !idsWithReplies.Contains(comment.Id))
                    continue;

                if (comment.IsDeleted && idsWithReplies.Contains(comment.Id))
                    comment.Content = "Este comentario fue eliminado.";

                filtered.Add(comment);
            }

            var dtos = _mapper.Map<List<CommentDto>>(filtered);
            var lookup = dtos.ToDictionary(d => d.Id);
            var roots = new List<CommentDto>();

            foreach (var dto in dtos)
            {
                if (dto.ParentCommentId.HasValue && lookup.TryGetValue(dto.ParentCommentId.Value, out var parent))
                {
                    parent.Replies ??= [];
                    parent.Replies.Add(dto);
                }
                else
                {
                    roots.Add(dto);
                }
            }

            return roots.AsReadOnly();
        }

    }
}