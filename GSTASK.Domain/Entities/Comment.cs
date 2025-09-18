

namespace GSTASK.Domain.Entities;

public class Comment
{
    public Guid Id{ get; set; }
    public Guid UserId{ get; set; }
    public virtual User User { get; set; }
    public Guid ArticleId { get; set; }
    public virtual Article Article { get; set; }
    public string Content { get; set; }
    public DateTime CreatedAt { get; set; }

    public Comment()
    {
        
    }
    public Comment(Guid userId,Guid articleId,string content)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        ArticleId = articleId;
        Content = content;
        CreatedAt = DateTime.UtcNow;
    }

}