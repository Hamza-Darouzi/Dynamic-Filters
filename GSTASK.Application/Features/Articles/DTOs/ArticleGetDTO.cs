

namespace GSTASK.Application.Features.Articles.DTOs;

public record ArticleGetDTO(Guid Id, string Title, string Content, DateTime CreatedAt, Guid UserId, string Username, List<ArticleCommentDTO> Comments);
