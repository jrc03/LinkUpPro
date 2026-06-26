using AutoMapper;
using LinkUpPro.Application.DTOs.User;
using LinkUpPro.Web.ViewModels.User;

namespace LinkUpPro.Web.Mappings
{
    public class AccountProfile : Profile
    {
        public AccountProfile()
        {
            CreateMap<LoginDto, LoginViewModel>()
                .ReverseMap();

            CreateMap<RegisterUserViewModel, RegisterUserDto>()
                .ForMember(dest => dest.ProfilePhoto, opt => opt.Ignore())
                .ForMember(dest => dest.Id, opt => opt.Ignore());
        }
    }
}