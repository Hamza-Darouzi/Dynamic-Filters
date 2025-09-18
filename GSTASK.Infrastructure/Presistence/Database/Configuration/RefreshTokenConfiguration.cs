


namespace GSTASK.Infrastructure.Presistence.Database.Configuration;

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.HasKey(b => b.Id);

        builder
           .HasOne(o => o.User)
           .WithMany(c => c.RefreshTokens)
           .HasForeignKey(o => o.UserId)
           .OnDelete(DeleteBehavior.Cascade);

        builder.ToTable(nameof(RefreshToken));
    }
}
