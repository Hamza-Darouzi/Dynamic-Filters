


namespace GSTASK.Domain.Entities;

public class Author : User
{
    public bool Gender { get; set; }
    public int Age { get; set; }
    public LanguagePropertyModel LanguageModel { get; set; } 
    public virtual ICollection<Comment> Comments { get; set; }
    public virtual ICollection<Article> Articles { get; set; }
    public Author()
    {

    }
    public Author(Guid id, string email, string username, bool gender, int age)
    {
        Id = id;
        Email = email;
        UserName = username;
        Gender = gender;
        Age = age;
        CreatedAt = DateTime.UtcNow;
    }
    public Author(string email, string username, bool gender, int age)
    {
        Id = Guid.NewGuid();
        Email = email;
        UserName = UserName;
        Gender = gender;
        Age = age;
        CreatedAt = DateTime.UtcNow;
    }

}
