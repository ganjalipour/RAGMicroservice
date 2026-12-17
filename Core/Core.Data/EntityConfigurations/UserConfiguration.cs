namespace VatanAI.Core.Data.EntityConfigurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        //builder.Property(x => x.CustomerNumber).HasDefaultValueSql("nextval('\"UserCustomerNumber\"')");

        builder.Property(x => x.GoogleUserId).HasMaxLength(50);
        builder.Property(x => x.LinkedinUserId).HasMaxLength(50);
        builder.Property(x => x.FacebookUserId).HasMaxLength(50);

        builder.Property(x => x.CreatedAt);
        builder.Property(x => x.MobileNumber).HasMaxLength(16);
        builder.Property(x => x.FirstName).HasMaxLength(40);
        builder.Property(x => x.LastName).HasMaxLength(40);
        builder.Property(x => x.Email).HasMaxLength(50);
        builder.Property(x => x.LastLoginDate).HasPrecision(2);
        builder.Property(x => x.LockoutEnd).HasPrecision(2);

        builder.Property(x => x.AvatarObjectKey).HasMaxLength(50);

        builder.HasMany(x => x.Roles)
            .WithMany(x => x.Users);

        builder.HasIndex(x => x.MobileNumber).IsUnique();
        builder.HasIndex(x => x.BaleUserId).IsUnique();
        builder.HasIndex(x => x.GoogleUserId).IsUnique();
        builder.HasIndex(x => x.LinkedinUserId).IsUnique();
        builder.HasIndex(x => x.FacebookUserId).IsUnique();

        // Email is not unique.
        // It's possible that same user login with different social networks.
        // We should create different accounts with the same email.
        builder.HasIndex(x => x.Email);
    }
}