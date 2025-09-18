


namespace GSTASK.Application.Features.Articles.Commands.Create;

public record ArticlesCreateRequest(string title , string content , Guid userId):IRequest<Result>;
