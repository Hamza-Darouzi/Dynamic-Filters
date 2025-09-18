


namespace GSTASK.Application.Features.Articles.Commands.Create;

public class ArticlesCreateRequestHandler(IUnitOfWork unitOfWork):IRequestHandler<ArticlesCreateRequest, Result>
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<Result> Handle(ArticlesCreateRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var user = await _unitOfWork.Users.GetOneAsync(u=>u.Id == request.userId).FirstOrDefaultAsync(cancellationToken);
            if(user is null)
                return new Result(false , Error.NullValue);
            var article = new Article(
                title: request.title,
                content: request.content,
                userId: user.Id
            );
            await _unitOfWork.Articles.AddAsync(article);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new Result(true, Error.None);
        }
        catch (Exception ex)
        {
            return new Result(false, new Error("500", ex.Message));
        }
    }
}
