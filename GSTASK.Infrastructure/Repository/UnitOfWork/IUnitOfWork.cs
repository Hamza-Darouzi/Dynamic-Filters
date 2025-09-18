


namespace GSTASK.Infrastructure.Repository.UnitOfWork;

public interface IUnitOfWork : IDisposable
{
    IBaseRepository<Comment> Comments { get; }
    IBaseRepository<Article> Articles { get; }
    IBaseRepository<User> Users { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
