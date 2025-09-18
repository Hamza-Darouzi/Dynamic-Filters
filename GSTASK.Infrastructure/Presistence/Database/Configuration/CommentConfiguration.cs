


namespace GSTASK.Infrastructure.Presistence.Database.Configuration;

public class CommentConfiguration : IEntityTypeConfiguration<Comment>
{
    public void Configure(EntityTypeBuilder<Comment> builder)
    {
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Content).HasMaxLength(200);
        builder.ToTable(nameof(Comment));
        builder.HasIndex(u => new
        {
            u.AuthorId
        });
    }
}
