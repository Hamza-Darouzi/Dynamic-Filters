


namespace GSTASK.Application.Features.Admins.Commands.Update;

public record AdminsUpdateRequest(Guid adminId,string username):IRequest<Result>;
