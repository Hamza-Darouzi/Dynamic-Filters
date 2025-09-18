

namespace GSTASK.Application.Features.Articles.DTOs;

public record ArticlesFilterDTO(Guid Id, Guid UserId, string Title, string Username, DateTime CreatedAt);
