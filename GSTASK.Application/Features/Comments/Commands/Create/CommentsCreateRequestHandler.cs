

namespace GSTASK.Application.Features.Comments.Commands.Create;

public class CommentsCreateRequestHandler(IUnitOfWork unitOfWork) : IRequestHandler<CommentsCreateRequest, Result>
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<Result> Handle(CommentsCreateRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var user = await _unitOfWork.Authors.GetOneAsync(u => u.Id == request.userId).FirstOrDefaultAsync(cancellationToken);
            if (user is null)
                return new Result(false, Error.NullValue);

            var article = await _unitOfWork.Articles.GetOneAsync(u => u.Id == request.articleId).FirstOrDefaultAsync(cancellationToken);
            if (user is null)
                return new Result(false, Error.NullValue);

            var comment = new Comment(request.userId, request.articleId, request.content);

            await _unitOfWork.Comments.AddAsync(comment);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new Result(true, Error.None);
        }
        catch (Exception ex)
        {
            return new Result(false, new Error("500", ex.Message));
        }
    }
}
