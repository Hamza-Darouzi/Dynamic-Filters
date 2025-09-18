
namespace GSTASK.Application.Features.Users.DTOs;

public record UsersFilterDTO(Guid Id, string Username, string Email, int Age, bool Gender, DateTime CreatedAt);
