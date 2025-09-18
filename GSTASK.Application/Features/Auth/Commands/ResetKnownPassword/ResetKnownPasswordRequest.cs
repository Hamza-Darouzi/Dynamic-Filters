

namespace GSTASK.Application.Features.Auth.Commands.ResetKnownPassword;

public record ResetKnownPasswordRequest(Guid userId,string currentPassword,string newPassword):IRequest<Result>;


