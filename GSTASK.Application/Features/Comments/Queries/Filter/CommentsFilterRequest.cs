

namespace GSTASK.Application.Features.Comments.Queries.Filter;

public record CommentsFilterRequest(
                                DateTime? after,
                                DateTime? before,
                                Guid? userId,
                                Guid? articleId,
                                int page=1,
                                int size=10) :IRequest<Result>;
