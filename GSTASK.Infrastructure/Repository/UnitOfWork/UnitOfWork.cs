


namespace GSTASK.Infrastructure.Repository.UnitOfWork;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)

    {
        _context = context;
        Users = new BaseRepository<User>(context);
        Articles = new BaseRepository<Article>(context);
        Comments = new BaseRepository<Comment>(context);
    }
    public IBaseRepository<Article> Articles { get; }
    public IBaseRepository<Comment> Comments { get; }
    public IBaseRepository<User> Users { get; }

   
    public async void Dispose()
    {
        await _context.DisposeAsync();
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}
