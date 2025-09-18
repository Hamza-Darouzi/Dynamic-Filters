

namespace GSTASK.Domain.Entities;

public class Article
{
    public Guid Id{ get; set; }
    public virtual User User { get; set; }
    public Guid UserId{ get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public DateTime CreatedAt { get; set; }

    public virtual ICollection<Comment> Comments { get; set; }
    public Article()
    {
        
    }
    public Article(Guid userId,string title,string content)
    {
        Id = Guid.NewGuid();
        Content = content;
        Title = title;
        UserId = userId;
        CreatedAt = DateTime.UtcNow;
    }
    public Article(Guid id , Guid userId, string title, string content)
    {
        Id = id ;
        Content = content;
        Title = title;
        UserId = userId;
        CreatedAt = DateTime.UtcNow;
    }

}
