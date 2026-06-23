using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LinkUpPro.Domain.Enums;

namespace LinkUpPro.Application.DTOs.Friendship
{
    public class FriendshipDto
    {
        public Guid Id { get; set; }
        public string FriendId { get; set; } = string.Empty;
        public string FriendName { get; set; } = string.Empty;
        public string FriendPhoto { get; set; } = string.Empty;
        public FriendshipStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}