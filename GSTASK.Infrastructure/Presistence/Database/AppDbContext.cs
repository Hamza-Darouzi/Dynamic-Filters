

using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Query;

namespace GSTASK.Infrastructure.Presistence.Database;

public class AppDbContext(DbContextOptions options) : IdentityDbContext<User, IdentityRole<Guid>, Guid>(options)
{
    public DbSet<Article> Article { get; set; }
    public DbSet<Comment> Comment { get; set; }
    public DbSet<Author> Authors { get; set; }
    public DbSet<Admin> Admins { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        var methodInfo = typeof(LanguagePropertyModelExtension)
         .GetMethod(nameof(LanguagePropertyModelExtension.SearchLanguageProperty), new[] { typeof(string), typeof(string) });

        modelBuilder.HasDbFunction(typeof(LanguagePropertyModelExtension)
                     .GetMethod(nameof(LanguagePropertyModelExtension.SearchLanguageProperty),
                                new[] { typeof(string), typeof(string) }))
                      .HasName("SearchLanguageProperty");
    }
}
