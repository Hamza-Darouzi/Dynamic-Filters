


namespace GSTASK.Application.Features.Admins.Commands.Create;

public class AdminsCreateRequestHandler(IUnitOfWork unitOfWork) : IRequestHandler<AdminsCreateRequest, Result>
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<Result> Handle(AdminsCreateRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var admin = new Admin
            {
                Email = request.email.ToLower(),
                UserName = request.userName,
            };
               
            var result = await _unitOfWork.Users.AddWithRole(admin, Roles.Admin.ToString(), request.password);
            if (!result.Succeeded)
                return new Result(false, new Error("400", result.Errors.First().Description));

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            // var token = await _manager.GenerateChangePhoneNumberTokenAsync(customer, phoneNumber);
            // await _SMSService.Send(customer.PhoneNumber, $"your confirmation code : {token} , please don't share this code", 1);
            // await _mailService.SendEmail(new EmailDto(customer.Email,"Email Confirmation !!" ,$"your confirmation code : {token} , please don't share this code"));
            return new Result(true, Error.None);
        }
        catch (Exception ex)
        {
            return new Result(false, new Error("500", ex.Message));
        }
    }
}
