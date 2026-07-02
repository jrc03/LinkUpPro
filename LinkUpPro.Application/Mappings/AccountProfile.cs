using AutoMapper;
using LinkUpPro.Application.DTOs.User;
using LinkUpPro.Domain.Entities;

namespace LinkUpPro.Application.Mappings
{
    public class AccountProfile : Profile
    {
        public AccountProfile()
        {
            CreateMap<RegisterUserDto, User>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            CreateMap<User, LoginResponseDto>();

            CreateMap<User, UpdateUserDto>()
                .ReverseMap()
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            CreateMap<User, UserGetDto>();
        }
    }
}
