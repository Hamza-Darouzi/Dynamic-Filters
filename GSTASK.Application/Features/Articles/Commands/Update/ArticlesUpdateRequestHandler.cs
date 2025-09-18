namespace GSTASK.Application.Features.Articles.Commands.Update;

public class ArticlesUpdateRequestHandler(IUnitOfWork unitOfWork) : IRequestHandler<ArticlesUpdateRequest, Result>
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<Result> Handle(ArticlesUpdateRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var article = await _unitOfWork.Articles.GetOneAsync(u => u.Id == request.articleId).FirstOrDefaultAsync(cancellationToken);
            if (article is null)
                return new Result(false, Error.NullValue);

             article.Title = request.title;
             article.Content= request.content;

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new Result(true, Error.None);
        }
        catch (Exception ex)
        {
            return new Result(false, new Error("500", ex.Message));
        }
    }
}
