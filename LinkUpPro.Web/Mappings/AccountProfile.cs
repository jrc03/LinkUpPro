using AutoMapper;
using LinkUpPro.Application.DTOs.User;
using LinkUpPro.Web.ViewModels.Profile;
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

            CreateMap<UserGetDto, ProfileViewModel>();

            CreateMap<EditProfileViewModel, UpdateUserDto>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.ProfilePhoto, opt => opt.Ignore());

            CreateMap<ForgotPasswordViewModel, ForgotPasswordRequestDto>();

            CreateMap<ResetPasswordViewModel, ResetPasswordRequestDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.UserId));

            CreateMap<UserGetDto, EditProfileViewModel>()
                .ForMember(dest => dest.ProfilePhoto, opt => opt.Ignore())
                .ForMember(dest => dest.CurrentPhoto, opt => opt.MapFrom(src => src.ProfilePhoto));
        }
    }
}
