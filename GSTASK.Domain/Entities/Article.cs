

namespace GSTASK.Domain.Entities;

public class Article
{
    public Guid Id{ get; set; }
    public virtual Author Author { get; set; }
    public Guid AuthorId { get; set; }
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
        AuthorId = userId;
        CreatedAt = DateTime.UtcNow;
    }
    public Article(Guid id , Guid userId, string title, string content)
    {
        Id = id ;
        Content = content;
        Title = title;
        AuthorId = userId;
        CreatedAt = DateTime.UtcNow;
    }

}
