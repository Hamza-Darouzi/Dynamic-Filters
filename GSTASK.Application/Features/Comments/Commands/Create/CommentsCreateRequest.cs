

namespace GSTASK.Application.Features.Comments.Commands.Create;

public record CommentsCreateRequest(Guid userId,Guid articleId,string content):IRequest<Result>;
