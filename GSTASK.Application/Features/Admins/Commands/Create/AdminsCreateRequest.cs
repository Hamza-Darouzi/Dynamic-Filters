


namespace GSTASK.Application.Features.Admins.Commands.Create;

public record AdminsCreateRequest(string email , string userName , string password):IRequest<Result>;
