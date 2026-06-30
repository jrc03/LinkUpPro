using AutoMapper;
using LinkUpPro.Application.DTOs.Reaction;
using LinkUpPro.Domain.Enums;
using LinkUpPro.Web.ViewModels.Reaction;

namespace LinkUpPro.Web.Mappings;

public class ReactionProfile : Profile
{
    public ReactionProfile()
    {
        CreateMap<ReactionViewModel, CreateReactionDto>()
            .ForMember(dest => dest.Type, opt => opt.MapFrom(src => Enum.Parse<ReactionType>(src.Type)));
    }
}
