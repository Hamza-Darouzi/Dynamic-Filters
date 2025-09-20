



namespace GSTASK.Infrastructure.Presistence.Database.Configuration;

public class AuthorConfiguration : IEntityTypeConfiguration<Author>
{
    public void Configure(EntityTypeBuilder<Author> builder)
    {

        builder.Property(u => u.Age);
        builder.Property(u => u.Gender);

        builder.HasMany(u => u.Comments)
            .WithOne(c => c.Author)
            .HasForeignKey(c => c.AuthorId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(u => u.Articles)
                .WithOne(c => c.Author)
                .HasForeignKey(c => c.AuthorId)
                .OnDelete(DeleteBehavior.Cascade);

        builder.Property(e => e.LanguageModel).JsonConverter();

        builder.ToTable(nameof(Author));

    }
}
