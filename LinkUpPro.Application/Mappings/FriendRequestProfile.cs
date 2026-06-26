using AutoMapper;
using LinkUpPro.Application.DTOs.FriendRequest;
using LinkUpPro.Domain.Entities;

namespace LinkUpPro.Application.Mappings
{
    public class FriendRequestProfile : Profile
    {
        public FriendRequestProfile()
        {
            CreateMap<FriendRequest, FriendRequestDto>()
                // --- Datos del Emisor ---
                .ForMember(dest => dest.SenderName,
                    opt => opt.MapFrom(src =>
                        src.Sender != null ? $"{src.Sender.Name} {src.Sender.LastName}" : string.Empty))
                .ForMember(dest => dest.SenderUserName,
                    opt => opt.MapFrom(src =>
                        src.Sender != null ? src.Sender.UserName ?? string.Empty : string.Empty))
                .ForMember(dest => dest.SenderPhoto,
                    opt => opt.MapFrom(src =>
                        src.Sender != null ? src.Sender.ProfilePhoto : string.Empty))

                // --- Datos del Receptor ---
                .ForMember(dest => dest.ReceiverName,
                    opt => opt.MapFrom(src =>
                        src.Receiver != null ? $"{src.Receiver.Name} {src.Receiver.LastName}" : string.Empty))
                .ForMember(dest => dest.ReceiverUserName,
                    opt => opt.MapFrom(src =>
                        src.Receiver != null ? src.Receiver.UserName ?? string.Empty : string.Empty))
                .ForMember(dest => dest.ReceiverPhoto,
                    opt => opt.MapFrom(src =>
                        src.Receiver != null ? src.Receiver.ProfilePhoto : string.Empty))

                // MutualFriendsCount NO viene de la entidad; se calcula aparte
                .ForMember(dest => dest.MutualFriendsCount, opt => opt.Ignore());
        }
    }
}