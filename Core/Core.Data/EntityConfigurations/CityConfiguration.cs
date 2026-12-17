namespace VatanAI.Core.Data.EntityConfigurations;

public class CityConfiguration : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> builder)
    {
        builder.Property(x => x.EnglishName).HasMaxLength(200);
        // builder.Property(x => x.GeoNameId);
        builder.Property(x => x.Admin1Code).HasMaxLength(20);
        // builder.Property(x => x.Latitude);
        builder.Property(x => x.Longitude);
        builder.Property(x => x.TimeZone).HasMaxLength(50);

        builder.HasIndex(x => x.EnglishName);
        builder.HasIndex(x => x.Latitude);
        builder.HasIndex(x => x.Longitude);

        //builder.HasMany(x => x.Businesses)
        //    .WithOne(x => x.City)
        //    .HasForeignKey(x => x.CityId)
        //    .OnDelete(DeleteBehavior.SetNull);
    }
}