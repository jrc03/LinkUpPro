using AutoMapper;
using LinkUpPro.Application.DTOs.Comment;
using LinkUpPro.Web.ViewModels.Comment;

namespace LinkUpPro.Web.Mappings;

public class CommentProfile : Profile
{
    public CommentProfile()
    {
        CreateMap<CreateCommentViewModel, CreateCommentDto>();

        CreateMap<CommentDto, CommentViewModel>();
    }
}
