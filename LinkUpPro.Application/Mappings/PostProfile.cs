using AutoMapper;
using LinkUpPro.Application.DTOs.Post;
using LinkUpPro.Domain.Entities;

namespace LinkUpPro.Application.Mappings
{
    public class PostProfile : Profile
    {
        public PostProfile()
        {
            CreateMap<Post, PostDto>()
                .ForMember(dest => dest.UserName, opt =>
                opt.MapFrom(src => src.User.Name))
                .ForMember(dest => dest.UserPhoto, opt =>
                opt.MapFrom(src => src.User.ProfilePhoto))
                .ForMember(dest => dest.LikeCount, opt =>
                opt.Ignore())
                .ForMember(dest => dest.DislikeCount, opt =>
                opt.Ignore())
                .ForMember(dest => dest.CommentCount, opt =>
                opt.Ignore());
            
            CreateMap<CreatePostDto, Post>();

             CreateMap<UpdatePostDto, Post>()
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());
           
        }
    }
}