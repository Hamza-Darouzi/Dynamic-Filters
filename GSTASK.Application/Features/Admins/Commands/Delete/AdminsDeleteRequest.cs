

namespace GSTASK.Application.Features.Admins.Commands.Delete;

public record AdminsDeleteRequest(Guid adminId):IRequest<Result>;
public class AdminsDeleteRequestHandler(IUnitOfWork unitOfWork) : IRequestHandler<AdminsDeleteRequest, Result>
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<Result> Handle(AdminsDeleteRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var customer = await _unitOfWork.Admins.GetOneAsync(a => a.Id == request.adminId)
                                                 .FirstOrDefaultAsync(cancellationToken);
            if (customer is null)
                return new Result(false, Error.UserNotFound);
            _unitOfWork.Admins.Remove(customer);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new Result(true, Error.None);
        }
        catch (Exception ex)
        {
            return new Result(true, new Error("500", ex.Message));
        }
    }
}
