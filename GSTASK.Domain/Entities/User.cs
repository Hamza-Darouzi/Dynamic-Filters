

namespace GSTASK.Domain.Entities;

public class User
{
    public Guid Id{ get; set; }
    public string Email{ get; set; }
    public string Username{ get; set; }
    public string? FcmToken{ get; set; }
    public bool Gender { get; set; }
    public int Age { get; set; }
    public DateTime CreatedAt { get; set; }
    public virtual ICollection<Comment> Comments { get; set; }
    public virtual ICollection<Article> Articles { get; set; }
    public User()
    {
        
    }
    public User(Guid id , string email, string username, bool gender, int age)
    {
        Id = id ;
        Email = email;
        Username = username;
        Gender = gender;
        Age = age;
        CreatedAt = DateTime.UtcNow;
    }
    public User(string email,string username,bool gender, int age)
    {
        Id = Guid.NewGuid();
        Email = email;
        Username = username;
        Gender = gender;
        Age = age;
        CreatedAt = DateTime.UtcNow;
    }

}
