namespace VatanAI.Core.Data.EntityConfigurations;

public class BusinessConfiguration : IEntityTypeConfiguration<Business>
{
    public void Configure(EntityTypeBuilder<Business> builder)
    {
        builder.Property(x => x.Name).HasMaxLength(50);
        builder.Property(x => x.Headline).HasMaxLength(100);
        //builder.Property(x => x.CreatedAt);

        builder.OwnsOne(x => x.Schedule, o =>
        {
            o.Property(y => y.ShowToCustomers);
            o.Property(y => y.MondayFrom).HasColumnType("time(0)");
            o.Property(y => y.MondayTo).HasColumnType("time(0)");
            o.Property(y => y.TuesdayFrom).HasColumnType("time(0)");
            o.Property(y => y.TuesdayTo).HasColumnType("time(0)");
            o.Property(y => y.ThursdayFrom).HasColumnType("time(0)");
            o.Property(y => y.ThursdayTo).HasColumnType("time(0)");
            o.Property(y => y.WednesdayFrom).HasColumnType("time(0)");
            o.Property(y => y.WednesdayTo).HasColumnType("time(0)");
            o.Property(y => y.FridayFrom).HasColumnType("time(0)");
            o.Property(y => y.FridayTo).HasColumnType("time(0)");
            o.Property(y => y.SaturdayFrom).HasColumnType("time(0)");
            o.Property(y => y.SaturdayTo).HasColumnType("time(0)");
            o.Property(y => y.SundayFrom).HasColumnType("time(0)");
            o.Property(y => y.SundayTo).HasColumnType("time(0)");
        });

        builder.OwnsOne(x => x.Contacts, o =>
        {
            o.Property(y => y.PrimaryPhone).HasMaxLength(30);
            o.Property(y => y.SecondaryPhone).HasMaxLength(30);
            o.Property(y => y.MobileNumber).HasMaxLength(30);
            o.Property(y => y.Website).HasMaxLength(30);
            o.Property(y => y.Email).HasMaxLength(30);
        });

        builder.OwnsOne(x => x.SocialNetworks, o =>
        {
            o.Property(y => y.Instagram).HasMaxLength(50);
            o.Property(y => y.YouTube).HasMaxLength(50);
            o.Property(y => y.LinkedIn).HasMaxLength(50);
            o.Property(y => y.X).HasMaxLength(50);
            o.Property(y => y.TelegramChannel).HasMaxLength(50);
            o.Property(y => y.TelegramSupport).HasMaxLength(50);
            o.Property(y => y.WhatsAppSupport).HasMaxLength(50);
            o.Property(y => y.WhatsAppChannel).HasMaxLength(50);
            o.Property(y => y.BaleChannel).HasMaxLength(50);
            o.Property(y => y.BaleSupport).HasMaxLength(50);
        });

        builder.OwnsOne(x => x.Location, o =>
        {
            o.Property(y => y.Address).HasMaxLength(200);
            o.Property(x => x.Coordinates).HasColumnType("geometry (point)");
        });

        builder.HasMany(x => x.BusinessMembers)
            .WithOne(x => x.Business)
            .HasForeignKey(x => x.BusinessId);

        builder.HasMany(x => x.BusinessDataItems)
            .WithOne(x => x.Business)
            .HasForeignKey(x => x.BusinessId);

        builder.HasMany(x => x.IntegrationInstances)
            .WithOne(x => x.Business)
            .HasForeignKey(x => x.BusinessId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Subscription)
            .WithOne(x => x.Business)
            .HasForeignKey<Subscription>(x => x.BusinessId);

        builder.HasIndex(x => x.Name);
    }
}