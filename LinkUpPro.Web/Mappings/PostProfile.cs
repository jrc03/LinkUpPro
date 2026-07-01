using AutoMapper;
using LinkUpPro.Application.DTOs.Post;
using LinkUpPro.Domain.Enums;
using LinkUpPro.Web.ViewModels.Comment;
using LinkUpPro.Web.ViewModels.Post;

namespace LinkUpPro.Web.Mappings;

public class PostProfile : Profile
{
    public PostProfile()
    {
        CreateMap<CreatePostViewModel, CreatePostDto>()
            .ForMember(dest => dest.Privacy, opt => opt.MapFrom(src => Enum.Parse<PrivacyType>(src.Privacy)))
            .ForMember(dest => dest.YoutubeUrl, opt => opt.MapFrom(src => src.YouTubeUrl));

        CreateMap<EditPostViewModel, UpdatePostDto>()
            .ForMember(dest => dest.Privacy, opt => opt.MapFrom(src => Enum.Parse<PrivacyType>(src.Privacy)))
            .ForMember(dest => dest.YoutubeUrl, opt => opt.MapFrom(src => src.YouTubeUrl));

        CreateMap<PostDto, PostViewModel>()
            .ForMember(dest => dest.YouTubeEmbedUrl, opt => opt.MapFrom(src =>
                src.ContentType == "YouTubeVideo" ? src.MediaUrl : null))
            .ForMember(dest => dest.Comments, opt => opt.Ignore())
            .ForMember(dest => dest.CurrentUserReaction, opt => opt.Ignore());

        CreateMap<PostFilterViewModel, PostFilterDto>()
            .ForMember(dest => dest.FriendId, opt => opt.MapFrom(src => src.FriendId));
    }
}
