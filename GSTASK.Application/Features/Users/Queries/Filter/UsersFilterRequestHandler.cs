

using GSTASK.Infrastructure.Services.Filter;

namespace GSTASK.Application.Features.Users.Queries.Filter;

public class UsersFilterRequestHandler(IUnitOfWork unitOfWork,IFilteringService filteringService) : IRequestHandler<UsersFilterRequest, Result>
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IFilteringService _filteringService = filteringService;

    public async Task<Result> Handle(UsersFilterRequest request, CancellationToken cancellationToken)
    {
        try
        {

            IQueryable<Author> query = _unitOfWork.Authors.GetAll(true);

            query = _filteringService.ApplyFilters<Author>(query,request.filters);  
            query = await Filter(query,
                                 request.after,
                                 request.before,
                                 request.key,
                                 cancellationToken);

            var result = await query.OrderByDescending(c=>c.CreatedAt).Select(a => new UsersFilterDTO(
                a.Id,
                a.UserName,
                a.Email,
                a.Age,
                a.Gender,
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
    public async Task<IQueryable<Author>> Filter(IQueryable<Author> query,
                                DateTime? after,
                                DateTime? before,
                                string? key,
                                CancellationToken cancellationToken)
    {


        if (before is not null)
            query = query.Where(p => p.CreatedAt.Date >= after);
        if (after is not null)
            query = query.Where(p => p.CreatedAt.Date <= before);

        if (key is not null)
            query = query.Where(p => (p.Email.ToLower().Contains(key.ToLower()))
                                     ||
                                    (p.UserName.ToLower().Contains(key.ToLower()))
                                );


        return query;
    }
}

