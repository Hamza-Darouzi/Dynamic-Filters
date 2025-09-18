
namespace GSTASK.Application.Features.Articles.Commands.Update;

public record ArticlesUpdateRequest(Guid articleId, string title, string content):IRequest<Result>;
