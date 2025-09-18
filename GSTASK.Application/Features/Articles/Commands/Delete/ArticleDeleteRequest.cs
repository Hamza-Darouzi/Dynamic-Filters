

namespace GSTASK.Application.Features.Articles.Commands.Delete;

public record ArticleDeleteRequest(Guid articleId):IRequest<Result>;
