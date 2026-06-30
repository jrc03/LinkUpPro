using AutoMapper;
using LinkUpPro.Application.DTOs.Notification;
using LinkUpPro.Web.ViewModels.Notification;

namespace LinkUpPro.Web.Mappings;

public class NotificationProfile : Profile
{
    public NotificationProfile()
    {
        CreateMap<NotificationDto, NotificationViewModel>()
            .ForMember(dest => dest.ContentAvailable, opt => opt.Ignore());
    }
}
