


namespace GSTASK.Application.Features.Users.Commands.SignUp;

public class UserSignUpRequestHandler(IUnitOfWork unitOfWork) : IRequestHandler<UserSignUpRequest, Result>
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<Result> Handle(UserSignUpRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var emailExist = await _unitOfWork.Users.Exist(u => u.Email == request.email);
            if(emailExist)
                return new Result(false, Error.EmailExist);
            var user = new User(request.email, request.username, request.gender, request.age);
            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new Result(true, Error.None);
        }
        catch (Exception ex)
        {
            return new Result(false, new Error("500", ex.Message));
        }
    }
}
