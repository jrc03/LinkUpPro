using AutoMapper;
using LinkUpPro.Application.DTOs.Comment;
using LinkUpPro.Domain.Entities;

namespace LinkUpPro.Application.Mappings
{
    public class CommentProfile : Profile
    {
        public CommentProfile()
        {
            CreateMap<Comment, CommentDto>()
                .ForMember(dest => dest.UserName,
                    opt => opt.MapFrom(src => src.User.Name))
                .ForMember(dest => dest.UserPhoto,
                    opt => opt.MapFrom(src => src.User.ProfilePhoto))
                .ForMember(dest => dest.Replies, opt => opt.Ignore());

            CreateMap<CreateCommentDto, Comment>();

            CreateMap<UpdateCommentDto, Comment>();
        }
    }
}
