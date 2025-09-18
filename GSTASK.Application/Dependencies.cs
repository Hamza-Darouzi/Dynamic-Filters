

using GSTASK.Application.Features.Users.Commands.SignUp;

namespace GSTASK.Application;


public static class Dependencies
{
    public static IServiceCollection AddApplication(this IServiceCollection services )
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(UserSignUpRequest).Assembly));
        return services;


    }
}
