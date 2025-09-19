



namespace GSTASK.Application.Features.Articles.Queries.Get;

public class ArticlesGetRequestHandler(IUnitOfWork unitOfWork) : IRequestHandler<ArticlesGetRequest, Result>
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<Result> Handle(ArticlesGetRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var article = await _unitOfWork.Articles.GetOneAsync(u => u.Id == request.articleId)
                                                     .Select(a => new ArticleGetDTO(
                                                         a.Id,
                                                         a.Title,
                                                         a.Content,
                                                         a.CreatedAt,
                                                         a.AuthorId,
                                                         a.Author.UserName,
                                                         a.Comments.Select(c => new ArticleCommentDTO(
                                                             c.Id,
                                                             c.Content,
                                                             c.Author.Id,
                                                             c.Author.UserName
                                                         )).ToList()
                                                     )).FirstOrDefaultAsync(cancellationToken);
            if (article is null)
                return new Result(false, Error.NullValue);

            return new Result(article, Error.None);
        }
        catch (Exception ex)
        {
            return new Result(null, new Error("500", ex.Message));
        }
    }
}

