

namespace GSTASK.Application.Features.Auth.Commands.ResetKnownPassword;

public class ResetKnownPasswordRequestHandler(IUnitOfWork unitOfWork,UserManager<User> manager) : IRequestHandler<ResetKnownPasswordRequest, Result>
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly UserManager<User> _manager = manager;

    public async Task<Result> Handle(ResetKnownPasswordRequest request, CancellationToken cancellationToken)
    {
        try
        {

            var user = await _unitOfWork.Users.GetOneAsync(u => u.Id==request.userId).FirstOrDefaultAsync(cancellationToken);

            if (user is null)
                return new Result(false, Error.UserNotFound);

            var result = await _manager.ChangePasswordAsync(user, request.currentPassword, request.newPassword);
            if (result.Succeeded == false)
                return new Result(false, Error.WrongPassword);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new Result(true, Error.None);

        }
        catch (Exception ex)
        {
            return new Result(false, new Error("500", ex.Message));
        }
    }
}


