
namespace GSTASK.Application.Features.Comments.Commands.Delete;

public record CommentsDeleteRequest(Guid commentId):IRequest<Result>;
