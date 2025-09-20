



namespace GSTASK.Application.Features.Articles.Queries.Filter;

public class ArticlesFilterRequestHandler(IUnitOfWork unitOfWork,IFilteringService filteringService) : IRequestHandler<ArticlesFilterRequest, Result>
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IFilteringService _filteringService = filteringService;

    public async Task<Result> Handle(ArticlesFilterRequest request, CancellationToken cancellationToken)
    {
        try
        {

            IQueryable<Article> query = _unitOfWork.Articles.GetAll(true);
            query = _filteringService.ApplyFilters<Article>(query,request.filters);

            query = await Filter(query,
                                 request.after,
                                 request.before,
                                 request.userId, 
                                 request.key, 
                                 cancellationToken);

            query = Order(query, request.order);

            var result = await query.Select(a => new ArticlesFilterDTO(
                a.Id,
                a.AuthorId,
                a.Title,
                a.Author.UserName,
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
    public IQueryable<Article> Order(IQueryable<Article> posts, ArticlesOrderBy? order)
       =>  order switch
        {
            ArticlesOrderBy.CreatedAtASC => posts.OrderBy(p => p.CreatedAt),
            ArticlesOrderBy.CreatedAtDES => posts.OrderByDescending(p => p.CreatedAt),
            ArticlesOrderBy.TitleASC => posts.OrderBy(p => p.Title),
            ArticlesOrderBy.TitleDES => posts.OrderByDescending(p => p.Title),
            _ => posts.OrderByDescending(p => p.CreatedAt)
        };
       

    public async Task<IQueryable<Article>> Filter(IQueryable<Article> query,
                                  DateTime? after,
                                  DateTime? before,
                                  Guid? userId,
                                  string? key,
                                  CancellationToken cancellationToken)
    {


        if (before is not null)
            query = query.Where(p => p.CreatedAt.Date >= after);
        if (after is not null)
            query = query.Where(p => p.CreatedAt.Date <= before);

        if (key is not null)
            query = query.Where(p => (p.Title.ToLower().Contains(key.ToLower()))
                                     ||
                                    (p.Content.ToLower().Contains(key.ToLower()))
                                );
        if (userId is not null)
            query = query.Where(p => p.AuthorId == userId);
       

        return query;
    }
}

