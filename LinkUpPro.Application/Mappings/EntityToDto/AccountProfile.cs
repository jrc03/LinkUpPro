using AutoMapper;
using LinkUpPro.Application.DTOs.User;
using LinkUpPro.Domain.Entities;

namespace LinkUpPro.Application.Mappings.EntityToDto
{
    public class AccountProfile : Profile
    {
        public AccountProfile()
        {
            CreateMap<RegisterUserDto, User>();

            CreateMap<User, LoginResponseDto>();

            CreateMap<User, UpdateUserDto>()
                .ReverseMap();

            CreateMap<User, UserGetDto>();
        }
    }
}
