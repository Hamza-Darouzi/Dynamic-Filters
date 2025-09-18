


using GSTASK.Infrastructure.Repository.Users;

namespace GSTASK.Infrastructure.Repository.UnitOfWork;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context,
                     UserManager<User> userManager)

    {
        _context = context;
        Users = new UserRepository<User>(userManager,context);
        Articles = new BaseRepository<Article>(context);
        Comments = new BaseRepository<Comment>(context);
        Authors  = new BaseRepository<Author>(context);
        Admins  = new BaseRepository<Admin>(context);
        RefreshTokens = new BaseRepository<RefreshToken>(context);
    }
    public IBaseRepository<Article> Articles { get; }
    public IBaseRepository<Comment> Comments { get; }
    public IUserRepository<User> Users { get; }
    public IBaseRepository<Admin> Admins { get; }
    public IBaseRepository<Author> Authors { get; }
    public IBaseRepository<RefreshToken> RefreshTokens { get; }

   
    public async void Dispose()
    {
        await _context.DisposeAsync();
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}
