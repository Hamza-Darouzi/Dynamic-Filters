

namespace GSTASK.Application.Features.Comments.Commands.Update;

public class CommentsUpdateRequestHandler(IUnitOfWork unitOfWork) : IRequestHandler<CommentsUpdateRequest, Result>
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<Result> Handle(CommentsUpdateRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var comment = await _unitOfWork.Comments.GetOneAsync(u => u.Id == request.commentId).FirstOrDefaultAsync(cancellationToken);
            if (comment is null)
                return new Result(false, Error.NullValue);

            comment.Content = request.content;

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new Result(true, Error.None);
        }
        catch (Exception ex)
        {
            return new Result(false, new Error("500", ex.Message));
        }
    }
}
