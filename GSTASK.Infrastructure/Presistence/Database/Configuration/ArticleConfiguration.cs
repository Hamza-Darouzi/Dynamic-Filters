


namespace GSTASK.Infrastructure.Presistence.Database.Configuration;

public class ArticleConfiguration : IEntityTypeConfiguration<Article>
{
    public void Configure(EntityTypeBuilder<Article> builder)
    {
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Content).HasMaxLength(1000);
        builder.ToTable(nameof(Article));

        builder.HasIndex(u => new
        {
            u.AuthorId
        });
    }
}
