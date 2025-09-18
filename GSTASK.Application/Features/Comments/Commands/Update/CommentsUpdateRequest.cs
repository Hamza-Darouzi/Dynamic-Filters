

namespace GSTASK.Application.Features.Comments.Commands.Update;

public record CommentsUpdateRequest(Guid commentId,string content):IRequest<Result>;
