


namespace GSTASK.Application.Features.Users.Commands.SignUp;

public class UserSignUpRequestHandler(IUnitOfWork unitOfWork,IMailService mailService) : IRequestHandler<UserSignUpRequest, Result>
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IMailService _mailService = mailService;

    public async Task<Result> Handle(UserSignUpRequest request, CancellationToken cancellationToken)
    {
        try
        {

            var emailExist = await _unitOfWork.Users.Exist(u => u.Email.Equals(request.email.ToLower()));
            if (emailExist)
                return new Result(false, Error.EmailExist);


            var author = new Author(
                email: request.email,
                username: request.username,
                gender: request.gender,
                age: request.age);

            author.LanguageModel = request.langProperty.ToModel();
           

            var result = await _unitOfWork.Users.AddWithRole(author, Roles.User.ToString(), request.password);
            if (!result.Succeeded)
                return new Result(false, new Error("400", result.Errors.First().Description));

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            var token = Extensions.GenerateNumericCodes(6);
            //author.ResetToken = token;
            //author.EmailConfirmed = false;
            //await _mailService.SendEmail(new EmailDto(author.Email, "Email Confirmation !!", $"your confirmation code : {token} , please don't share this code"));
            return new Result(true, Error.None);
        }
        catch (Exception ex)
        {
            return new Result(false, new Error("500", ex.Message));
        }
    }
}
