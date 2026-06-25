using AutoMapper;
using LinkUpPro.Application.DTOs.User;
using LinkUpPro.Domain.Entities;

namespace LinkUpPro.Application.Mappings.EntityToDto
{
    public class AccountProfile : Profile
    {
        public AccountProfile()
        {
            CreateMap<RegisterUserDto, User>()
                .ForMember(dest => dest.ProfilePhoto, opt => opt.MapFrom(src => src.ProfileImage));

            CreateMap<User, LoginResponseDto>();
        }
    }
}
