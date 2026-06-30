using AutoMapper;
using FluentValidation;
using LinkUpPro.Application.DTOs.Reaction;
using LinkUpPro.Application.Interfaces;
using LinkUpPro.Domain.Entities;
using LinkUpPro.Domain.Enums;
using LinkUpPro.Domain.Interfaces;

namespace LinkUpPro.Application.Services
{
    public class ReactionService : IReactionService
    {
        private readonly IReactionRepository _reactionRepository;
        private readonly IPostService _postService;
        private readonly IPostRepository _postRepository;
        private readonly IValidator<CreateReactionDto> _validator;
        private readonly INotificationService _notificationService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ReactionService(IReactionRepository reactionRepository, IValidator<CreateReactionDto> validator, IUnitOfWork unitOfWork, IPostService postService, IPostRepository postRepository, INotificationService notificationService, IMapper mapper)
        {
            _reactionRepository = reactionRepository;
            _validator = validator;
            _unitOfWork = unitOfWork;
            _postService = postService;
            _postRepository = postRepository;
            _notificationService = notificationService;
            _mapper = mapper;
        }

        public async Task<ReactionDto?> SetReactionAsync(string userId, CreateReactionDto dto)
        {
            await _validator.ValidateAndThrowAsync(dto);

            var post = await _postRepository.GetById(dto.PostId) ?? throw new InvalidOperationException("Esta publicación ya no existe.");

            if (post.IsDeleted)
                throw new InvalidOperationException("No puedes reaccionar a una publicación eliminada.");

            if (!await _postService.CanViewPostAsync(dto.PostId, userId))
                throw new InvalidOperationException("No tienes permiso para ver esta publicación.");

            var existing = await _reactionRepository.GetByUserAndPostAsync(userId, dto.PostId);

            if (existing is not null)
            {
                if (existing.Type == dto.Type)
                    return _mapper.Map<ReactionDto>(existing);

                existing.Type = dto.Type;
                await _reactionRepository.UpdateAsync(existing.Id, existing);
                await _unitOfWork.CompleteAsync();

                await _notificationService.CreateNotificationAsync(
                    NotificationType.Reaction, userId, post.UserId, dto.PostId, null);

                return _mapper.Map<ReactionDto>(existing);
            }

            var reaction = _mapper.Map<Reaction>(dto);
            reaction.Id = Guid.NewGuid();
            reaction.UserId = userId;
            await _reactionRepository.AddAsync(reaction);
            await _unitOfWork.CompleteAsync();

            await _notificationService.CreateNotificationAsync(
                NotificationType.Reaction, userId, post.UserId, dto.PostId, null);

            return _mapper.Map<ReactionDto>(reaction);
        }

        public async Task RemoveReactionAsync(string userId, Guid postId)
        {
            var reaction = await _reactionRepository.GetByUserAndPostAsync(userId, postId)
                ?? throw new InvalidOperationException("No tienes una reacción en esta publicación.");

            if (reaction.UserId != userId)
                throw new InvalidOperationException("No puedes eliminar esta reacción.");

            await _reactionRepository.HardDeleteAsync(reaction.Id);
            await _unitOfWork.CompleteAsync();
        }

        public async Task<Dictionary<Guid, string>> GetUserReactionsAsync(string userId, IEnumerable<Guid> postIds)
        {
            return await _reactionRepository.GetUserReactionsAsync(userId, postIds);
        }
    }
}