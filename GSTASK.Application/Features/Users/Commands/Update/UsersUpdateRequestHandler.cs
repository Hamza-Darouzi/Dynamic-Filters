

namespace GSTASK.Application.Features.Users.Commands.Update;

public class UsersUpdateRequestHandler(IUnitOfWork unitOfWork) : IRequestHandler<UsersUpdateRequest, Result>
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<Result> Handle(UsersUpdateRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var user = await _unitOfWork.Authors.GetOneAsync(u => u.Id == request.userId).FirstOrDefaultAsync(cancellationToken);
            if (user is null)
                return new Result(false, Error.NullValue);

            user.UserName = request.username;
            user.Age = request.age;
            user.Gender = request.gender;

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new Result(true, Error.None);
        }
        catch (Exception ex)
        {
            return new Result(false, new Error("500", ex.Message));
        }
    }
}
