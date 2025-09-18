

namespace GSTASK.Application.Features.Users.Commands.Update;

public record UsersUpdateRequest(Guid userId  , string username, bool gender, int age) : IRequest<Result>;
