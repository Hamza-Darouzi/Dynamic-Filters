


namespace GSTASK.Application.Features.Admins.Queries.Filter;

public record AdminsFilterRequest(DateTime? after,
                                 DateTime? before,
                                 string? key,
                                 int page = 1,
                                 int size = 10) :IRequest<Result>;
public class AdminsFilterRequestHandler(IUnitOfWork unitOfWork) : IRequestHandler<AdminsFilterRequest, Result>
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<Result> Handle(AdminsFilterRequest request, CancellationToken cancellationToken)
    {
        try
        {

            IQueryable<Admin> query = _unitOfWork.Admins.GetAll(true);

            query = await Filter(query,
                                 request.after,
                                 request.before,
                                 request.key,
                                 cancellationToken);

            var result = await query.OrderByDescending(c => c.CreatedAt).Select(a => new AdminsFilterDTO(
                a.Id,
                a.UserName,
                a.Email,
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
    public async Task<IQueryable<Admin>> Filter(IQueryable<Admin> query,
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
