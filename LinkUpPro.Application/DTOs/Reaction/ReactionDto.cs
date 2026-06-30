using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LinkUpPro.Domain.Enums;

namespace LinkUpPro.Application.DTOs.Reaction
{
    public class ReactionDto
    {
        public Guid Id {get; set;}
        public Guid PostId {get; set;}
        public string UserId {get; set;} = string.Empty;
        public ReactionType Type {get; set;}
    }
}