namespace VatanAI.Integrations.Commerce.Data.EntityConfigurations;

public class TimeSlotConfiguration : IEntityTypeConfiguration<TimeSlot>
{
    public void Configure(EntityTypeBuilder<TimeSlot> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.BusinessId).IsRequired();
        builder.Property(x => x.DayOfWeek).IsRequired();
        builder.Property(x => x.StartTime).HasColumnType("time(0)").IsRequired();
        builder.Property(x => x.EndTime).HasColumnType("time(0)").IsRequired();
        builder.Property(x => x.SlotDurationMinutes).IsRequired();
        builder.Property(x => x.MaxConcurrentBookings).HasDefaultValue(1);
        builder.Property(x => x.IsActive).HasDefaultValue(true);

        // Index for querying availability
        builder.HasIndex(x => x.BusinessId);
        builder.HasIndex(x => new { x.BusinessId, x.DayOfWeek, x.IsActive });
        builder.HasIndex(x => new { x.BusinessId, x.ServiceId, x.DayOfWeek, x.IsActive });
        // Index for staff-specific availability queries
        builder.HasIndex(x => new { x.BusinessId, x.UserId, x.DayOfWeek, x.IsActive });
        builder.HasIndex(x => new { x.BusinessId, x.ServiceId, x.UserId, x.DayOfWeek, x.IsActive });
    }
}
