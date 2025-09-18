


namespace GSTASK.Application.Features.Users.Commands.Delete;

public class UsersDeleteRequestHandler(IUnitOfWork unitOfWork) : IRequestHandler<UsersDeleteRequest, Result>
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<Result> Handle(UsersDeleteRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var user = await _unitOfWork.Users.GetOneAsync(u => u.Id == request.userId).FirstOrDefaultAsync(cancellationToken);
            if (user is null)
                return new Result(false, Error.NullValue);
            _unitOfWork.Users.Remove(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new Result(true, Error.None);
        }
        catch (Exception ex)
        {
            return new Result(false, new Error("500", ex.Message));
        }
    }
}
