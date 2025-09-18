


namespace GSTASK.Application.Features.Admins.Commands.Update;

public class AdminsUpdateRequestHandler(IUnitOfWork unitOfWork) : IRequestHandler<AdminsUpdateRequest, Result>
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<Result> Handle(AdminsUpdateRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var admin = await _unitOfWork.Admins.GetOneAsync(u => u.Id == request.adminId)
                                                  .FirstOrDefaultAsync(cancellationToken);

            if (admin is null)
                return new Result(null, Error.NullValue);

            admin.UserName = request.username;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new Result(true, Error.None);
        }
        catch (Exception ex)
        {
            return new Result(false, new Error("500", ex.Message));
        }
    }
}
