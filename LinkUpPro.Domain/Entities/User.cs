using System;
using System.Collections.Generic;

namespace LinkUpPro.Domain.Entities
{
    public class User
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;     
        public string LastName { get; set; } = string.Empty;     
        public string ProfilePhoto { get; set; } = string.Empty;     
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public bool IsActive { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties (non-virtual to avoid lazy loading cycle serialization)
        public ICollection<Post> Posts { get; set; } = new List<Post>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public ICollection<Reaction> Reactions { get; set; } = new List<Reaction>();
        
        public ICollection<Notification> NotificationsReceived { get; set; } = new List<Notification>();
        public ICollection<Notification> NotificationsSent { get; set; } = new List<Notification>();
        
        public ICollection<Friendship> FriendshipsInitiated { get; set; } = new List<Friendship>();
        public ICollection<Friendship> FriendshipsReceived { get; set; } = new List<Friendship>();
        
        public ICollection<FriendRequest> FriendRequestsSent { get; set; } = new List<FriendRequest>();
        public ICollection<FriendRequest> FriendRequestsReceived { get; set; } = new List<FriendRequest>();

        public ICollection<Game> GamesCreated { get; set; } = new List<Game>();
        public ICollection<Game> GamesJoined { get; set; } = new List<Game>();
        public ICollection<Game> GamesWon { get; set; } = new List<Game>();
    }
}