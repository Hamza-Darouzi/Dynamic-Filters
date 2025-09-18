

namespace GSTASK.Application.Features.Articles.DTOs;

public record ArticleCommentDTO(Guid Id, string Content, Guid UserId, string Username);
