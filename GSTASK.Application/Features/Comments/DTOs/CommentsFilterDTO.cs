

namespace GSTASK.Application.Features.Comments.DTOs;

public record CommentsFilterDTO(Guid Id, Guid UserId, string Username, string Content, DateTime CreatedAt);
