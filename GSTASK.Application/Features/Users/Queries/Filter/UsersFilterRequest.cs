

namespace GSTASK.Application.Features.Users.Queries.Filter;

public record UsersFilterRequest(DateTime? after,
                                 DateTime? before,
                                 string? key,
                                 int page=1,
                                 int size=10
                                ) :IRequest<Result>;
