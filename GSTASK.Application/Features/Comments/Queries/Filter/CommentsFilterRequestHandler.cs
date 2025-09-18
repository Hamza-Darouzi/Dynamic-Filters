
namespace GSTASK.Application.Features.Comments.Queries.Filter;

public class CommentsFilterRequestHandler(IUnitOfWork unitOfWork) : IRequestHandler<CommentsFilterRequest, Result>
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<Result> Handle(CommentsFilterRequest request, CancellationToken cancellationToken)
    {
        try
        {

            IQueryable<Comment> query = _unitOfWork.Comments.GetAll(true);
            query = await Filter(query,
                                 request.after,
                                 request.before,
                                 request.userId,
                                 request.articleId,
                                 cancellationToken);

            var result = await query
                                   .OrderByDescending(c=>c.CreatedAt)
                                   .Select(a => new CommentsFilterDTO(
                                       a.Id,
                                       a.AuthorId,
                                       a.Author.Username,
                                       a.Content,
                                       a.CreatedAt
                                   ))
                                   .PaginateAsync(request.page, request.size);

            return new Result(result, Error.None);
        }
        catch (Exception ex)
        {
            return new Result(null, new Error("500", ex.Message));
        }
    }
    public async Task<IQueryable<Comment>> Filter(IQueryable<Comment> query,
                                DateTime? after,
                                DateTime? before,
                                Guid? userId,
                                Guid? articleId,
                                CancellationToken cancellationToken)
    {


        if (before is not null)
            query = query.Where(p => p.CreatedAt.Date >= after);
        if (after is not null)
            query = query.Where(p => p.CreatedAt.Date <= before);
        if (userId is not null)
            query = query.Where(p => p.AuthorId == userId);
        if (articleId is not null)
            query = query.Where(p => p.ArticleId == articleId);


        return query;
    }
}

