namespace VatanAI.Core.Data.EntityConfigurations;

public class CountryConfiguration : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> builder)
    {
        builder.Property(x => x.EnglishName).HasMaxLength(100);
        builder.Property(x => x.IsoCode2).HasMaxLength(2);
        builder.Property(x => x.IsoCode3).HasMaxLength(3);
        builder.Property(x => x.Fips).HasMaxLength(3);
        builder.Property(x => x.Capital).HasMaxLength(50);
        builder.Property(x => x.Continent).HasMaxLength(2);
        builder.Property(x => x.TopLevelDomain).HasMaxLength(10);
        builder.Property(x => x.PhoneCode).HasMaxLength(20);
        builder.Property(x => x.PostalCodeFormat).HasMaxLength(60);
        builder.Property(x => x.PostalCodeRegex).HasMaxLength(500);
        builder.Property(x => x.EquivalentFipsCode).HasMaxLength(3);

        builder.HasIndex(x => x.EnglishName).IsUnique();
        // builder.HasIndex(x => x.Iso).IsUnique();
        // builder.HasIndex(x => x.Iso3).IsUnique();
        builder.HasIndex(x => x.PhoneCode);

        builder.HasMany(x => x.Cities)
            .WithOne(x => x.Country)
            .HasForeignKey(x => x.CountryId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}