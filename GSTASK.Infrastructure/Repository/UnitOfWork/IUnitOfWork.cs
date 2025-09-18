


using GSTASK.Infrastructure.Repository.Users;

namespace GSTASK.Infrastructure.Repository.UnitOfWork;

public interface IUnitOfWork : IDisposable
{
    IBaseRepository<Comment> Comments { get; }
    IBaseRepository<Article> Articles { get; }
    IUserRepository<User> Users { get; }
    IBaseRepository<Admin> Admins { get; }
    IBaseRepository<Author> Authors { get; }
    IBaseRepository<RefreshToken> RefreshTokens { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
