

namespace GSTASK.Application.Features.Articles.Commands.Delete;

public class ArticleDeleteRequestHandler(IUnitOfWork unitOfWork):IRequestHandler<ArticleDeleteRequest, Result>
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<Result> Handle(ArticleDeleteRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var article = await _unitOfWork.Articles.GetOneAsync(u => u.Id == request.articleId).FirstOrDefaultAsync(cancellationToken);
            if (article is null)
                return new Result(false, Error.NullValue);

            _unitOfWork.Articles.Remove(article);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new Result(true, Error.None);
        }
        catch (Exception ex)
        {
            return new Result(false, new Error("500", ex.Message));
        }
    }
}
