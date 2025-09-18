
namespace GSTASK.Application.Features.Comments.Commands.Delete;

public class CommentsDeleteRequestHandler(IUnitOfWork unitOfWork):IRequestHandler<CommentsDeleteRequest, Result>
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<Result> Handle(CommentsDeleteRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var comment = await _unitOfWork.Comments.GetOneAsync(u => u.Id == request.commentId).FirstOrDefaultAsync(cancellationToken);
            if (comment is null)
                return new Result(false, Error.NullValue);

            _unitOfWork.Comments.Remove(comment);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new Result(true, Error.None);
        }
        catch (Exception ex)
        {
            return new Result(false, new Error("500", ex.Message));
        }
    }
}
