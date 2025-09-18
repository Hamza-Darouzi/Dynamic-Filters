


namespace GSTASK.Application.Features.Auth.Commands.Login;

public class LoginRequestHandler(UserManager<User> manager,
                                 TokenServices tokenServices,
                                 IUnitOfWork unitOfWork) : IRequestHandler<LoginRequest, Result>
{
    private readonly UserManager<User> _manager = manager;
    private readonly TokenServices _tokenService = tokenServices;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<Result> Handle(LoginRequest request, CancellationToken cancellationToken)
    {
        try
        {
          
            var user = await _unitOfWork.Users.GetOneAsync(u => u.Email.ToLower().Equals(request.email.ToLower())).FirstOrDefaultAsync(cancellationToken);

            if (user is null)
                return new Result(null, Error.UserNotFound);
            if (user.IsBlocked)
                return new Result(null, Error.Blocked);

            var isPasswordMatch = await _manager.CheckPasswordAsync(user, request.password);

            if (!isPasswordMatch)
                return new Result(null, Error.WrongPassword);

            if (!user.EmailConfirmed)
                return new Result(null, Error.PhoneNumberConfirmation);

            var roles = await _manager.GetRolesAsync(user);
            var response = await _tokenService.GenerateToken(user, roles.ToList(), cancellationToken);
            user.FcmToken = request.fcmToken;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new Result(response, Error.None);

        }
        catch (Exception ex)
        {
            return new Result(null, new Error("500", ex.Message));
        }
    }
   
}