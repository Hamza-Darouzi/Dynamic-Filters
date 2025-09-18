

namespace GSTASK.Application.Features.Users.Queries.Get;

public class UsersGetRequestHandler(IUnitOfWork unitOfWork) : IRequestHandler<UsersGetRequest, Result>
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<Result> Handle(UsersGetRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var user = await _unitOfWork.Authors.GetOneAsync(u => u.Id == request.userId)
                                                     .Select(a => new UsersGetDTO(
                                                         a.Id,
                                                         a.Email,
                                                         a.Username,
                                                         a.Age,
                                                         a.Gender,
                                                         a.CreatedAt
                                                     )).FirstOrDefaultAsync(cancellationToken);
            if (user is null)
                return new Result(false, Error.NullValue);

            return new Result(user, Error.None);
        }
        catch (Exception ex)
        {
            return new Result(null, new Error("500", ex.Message));
        }
    }
}

