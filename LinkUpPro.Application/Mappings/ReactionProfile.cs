using AutoMapper;
using LinkUpPro.Application.DTOs.Comment;
using LinkUpPro.Application.DTOs.Reaction;
using LinkUpPro.Domain.Entities;

namespace LinkUpPro.Application.Mappings
{
    public class ReactionProfile : Profile
    {
        public ReactionProfile()
        {
            CreateMap<Reaction, ReactionDto>();

            CreateMap<CreateReactionDto, Reaction>();
        }
    }
}