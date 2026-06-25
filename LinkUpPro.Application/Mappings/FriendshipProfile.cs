using AutoMapper;
using LinkUpPro.Application.DTOs.Friendship;
using LinkUpPro.Domain.Entities;

namespace LinkUpPro.Application.Mappings
{
    public class FriendshipProfile : Profile
    {
        public FriendshipProfile()
        {
            CreateMap<Friendship, FriendshipDto>()
                .ForMember(dest => dest.FriendId, opt => opt.Ignore())
                .ForMember(dest => dest.FriendName, opt => opt.Ignore())
                .ForMember(dest => dest.FriendUserName, opt => opt.Ignore())
                .ForMember(dest => dest.FriendPhoto, opt => opt.Ignore());
        }
    }
}
