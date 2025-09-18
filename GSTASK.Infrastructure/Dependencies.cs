
namespace GSTASK.Infrastructure;

public static class Dependencies
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));


        services.AddDbContext<AppDbContext>(o =>
        {
            o.UseLazyLoadingProxies();
            o.UseNpgsql(configuration.GetConnectionString("Postgres"));

        });


        return services;
    }
}
