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
        }
    }
}