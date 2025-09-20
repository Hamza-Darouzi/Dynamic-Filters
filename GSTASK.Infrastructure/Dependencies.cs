

using GSTASK.Infrastructure.Services.Filter;
using Microsoft.EntityFrameworkCore.Query;

namespace GSTASK.Infrastructure;

public static class Dependencies
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<UserManager<User>>();
        services.AddScoped<RoleManager<IdentityRole<Guid>>>();

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(typeof(IUserRepository<>), typeof(UserRepository<>));
        services.AddScoped(typeof(IUserRepository<>), typeof(UserRepository<>));

        services.AddTransient<IMailService, MailService>();
        services.AddTransient<IJwtProvider, JwtProvider>();
        services.AddTransient<IFilteringService, FilteringService>();
        services.AddSingleton<TokenValidationParameters>();
        services.AddTransient<TokenServices>();
        services.AddDbContext<AppDbContext>(o =>
        {
            o.UseLazyLoadingProxies();
            o.UseSqlServer(configuration.GetConnectionString("local"));

        })
        .AddIdentity<User, IdentityRole<Guid>>(options =>
        {
            options.Password.RequiredLength = 8;
            options.Password.RequireUppercase = false;
            options.Password.RequireLowercase = false;
            options.Password.RequireDigit = false;
            options.Password.RequireNonAlphanumeric = false;
            options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ _أاإآلىئبتثجحخعغرزقفصضسشدذرزؤطظهكمنوية";
        })
         .AddEntityFrameworkStores<AppDbContext>()
         .AddDefaultTokenProviders();

        services.Configure<DataProtectionTokenProviderOptions>(op =>
          op.TokenLifespan = TimeSpan.FromHours(1)); ;


        return services;
    }
}
