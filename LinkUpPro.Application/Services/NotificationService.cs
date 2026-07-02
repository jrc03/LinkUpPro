using AutoMapper;
using LinkUpPro.Application.DTOs.Notification;
using LinkUpPro.Application.Interfaces;
using LinkUpPro.Domain.Entities;
using LinkUpPro.Domain.Enums;
using LinkUpPro.Domain.Interfaces;

namespace LinkUpPro.Application.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPostService _postService;
        private readonly IPostRepository _postRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public NotificationService(INotificationRepository notificationRepository, IUnitOfWork unitOfWork, IPostService postService, IPostRepository postRepository, IUserRepository userRepository, IMapper mapper)
        {
            _notificationRepository = notificationRepository;
            _unitOfWork = unitOfWork;
            _postService = postService;
            _postRepository = postRepository;
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task CreateNotificationAsync(NotificationType type, string triggerUserId, string recipientUserId, Guid postId, Guid? commentId)
        {
            // unica validación critica
            if (triggerUserId == recipientUserId)
                return;

            var triggerUser = await _userRepository.GetById(triggerUserId) ?? throw new InvalidOperationException("Ha ocurrido un error inesperado");
            string description = string.Empty;

            if (type == NotificationType.Comment)
            {
                description = $"{triggerUser.Name} {triggerUser.LastName} comentó tu publicación.";
            }
            else if (type == NotificationType.Reaction)
            {
                description = $"{triggerUser.Name} {triggerUser.LastName} reaccionó a tu publicación.";
            }
            else if (type == NotificationType.Reply)
            {
                description = $"{triggerUser.Name} {triggerUser.LastName} respondió tu comentario.";
            }

            var notification = new Notification
            {
                Id = Guid.NewGuid(),
                Type = type,
                TriggerUserId = triggerUserId,
                RecipientUserId = recipientUserId,
                PostId = postId,
                CommentId = commentId,
                Description = description
            };

            await _notificationRepository.AddAsync(notification);
            await _unitOfWork.CompleteAsync();
        }

        public async Task<IReadOnlyList<NotificationDto>> GetUserNotificationsAsync(string userId, string? filterType = null, string? filterStatus = null)
        {
            var notifications = await _notificationRepository.GetUserNotificationsAsync(userId);

            if (!string.IsNullOrWhiteSpace(filterType))
            {
                notifications = filterType switch
                {
                    "Comment" => notifications.Where(n => n.Type == NotificationType.Comment).ToList(),
                    "Reply" => notifications.Where(n => n.Type == NotificationType.Reply).ToList(),
                    "Reaction" => notifications.Where(n => n.Type == NotificationType.Reaction).ToList(),
                    _ => notifications
                };
            }

            if (!string.IsNullOrWhiteSpace(filterStatus))
            {
                notifications = filterStatus switch
                {
                    "Read" => notifications.Where(n => n.IsRead).ToList(),
                    "Unread" => notifications.Where(n => !n.IsRead).ToList(),
                    _ => notifications
                };
            }

            return _mapper.Map<IReadOnlyList<NotificationDto>>(notifications);
        }
        public async Task<int> GetUnreadCountAsync(string userId)
        {
            return await _notificationRepository.GetUnreadCountAsync(userId);
        }

        public async Task MarkAllAsReadAsync(string userId)
        {
            var notifications = await _notificationRepository.GetUnreadUserNotificationsAsync(userId);

            foreach (var noti in notifications)
            {
                noti.IsRead = true;
                await _notificationRepository.UpdateAsync(noti.Id, noti);
            }

            await _unitOfWork.CompleteAsync();
        }

        public async Task MarkAsReadAsync(string userId, Guid notificationId)
        {
            var notification = await _notificationRepository.GetById(notificationId) ?? throw new InvalidOperationException("Ha ocurrido un error inesperado");

            if (notification.RecipientUserId != userId)
                throw new InvalidOperationException("No tienes permiso para modificar esta notificación");

            notification.IsRead = true;

            await _notificationRepository.UpdateAsync(notificationId, notification);
            await _unitOfWork.CompleteAsync();
        }
    }
}