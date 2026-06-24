using AutoMapper;
using LinkUpPro.Application.DTOs.Email.FriendRequest;
using LinkUpPro.Domain.Entities;

namespace LinkUpPro.Application.Mappings
{
    public class FriendRequestProfile : Profile
    {
        public FriendRequestProfile()
        {

            CreateMap<FriendRequest, FriendRequestDto>()
                .ForMember(dest => dest.SenderName,
                    opt => opt.MapFrom(src =>
                        src.Sender != null ? $"{src.Sender.Name} {src.Sender.LastName}" : string.Empty))
                .ForMember(dest => dest.SenderPhoto,
                    opt => opt.MapFrom(src =>
                        src.Sender != null ? src.Sender.ProfilePhoto : string.Empty))
                .ForMember(dest => dest.ReceiverName,
                    opt => opt.MapFrom(src =>
                        src.Receiver != null ? $"{src.Receiver.Name} {src.Receiver.LastName}" : string.Empty));
        }
    }
}