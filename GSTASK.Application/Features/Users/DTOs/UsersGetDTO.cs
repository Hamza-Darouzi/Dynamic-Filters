
namespace GSTASK.Application.Features.Users.DTOs;

public record UsersGetDTO(Guid Id, string Email, string Username, int Age, bool Gender, DateTime CreatedAt);
