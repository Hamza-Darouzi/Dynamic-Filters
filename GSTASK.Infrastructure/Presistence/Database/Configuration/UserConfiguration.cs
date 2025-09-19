


namespace GSTASK.Infrastructure.Presistence.Database.Configuration;
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(u => u.Id);

        builder.Property(u => u.UserName).HasMaxLength(50);
        builder.Property(u => u.Email).HasMaxLength(200);

      
        builder.UseTptMappingStrategy();
        builder.HasIndex(u => u.Email).IsUnique();
        builder.ToTable(nameof(User));

    }
}
