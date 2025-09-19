


namespace GSTASK.Domain.Entities;

public class User :IdentityUser<Guid>
{
    public string? FcmToken{ get; set; }
    public string? ResetToken{ get; set; }
   
    public bool IsBlocked{ get; set; }
    public DateTime CreatedAt { get; set; }
    
    public virtual ICollection<RefreshToken> RefreshTokens { get; set; }
    public User()
    {
        
    }
}
