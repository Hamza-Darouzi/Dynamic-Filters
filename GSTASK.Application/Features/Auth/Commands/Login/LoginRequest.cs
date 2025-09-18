namespace GSTASK.Application.Features.Auth.Commands.Login;

public record LoginRequest(string email, string password, string? fcmToken) : IRequest<Result>;
