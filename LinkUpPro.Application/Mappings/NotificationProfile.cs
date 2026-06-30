using AutoMapper;
using LinkUpPro.Application.DTOs.Notification;
using LinkUpPro.Domain.Entities;

namespace LinkUpPro.Application.Mappings
{
    public class NotificationProfile : Profile
    {
        public NotificationProfile()
        {
            CreateMap<Notification, NotificationDto>()
                .ForMember(dest => dest.TriggerUserName, opt =>
                    opt.MapFrom(src => src.TriggerUser.Name))
                .ForMember(dest => dest.TriggerUserPhoto, opt =>
                    opt.MapFrom(src => src.TriggerUser.ProfilePhoto));
        }
    }
}