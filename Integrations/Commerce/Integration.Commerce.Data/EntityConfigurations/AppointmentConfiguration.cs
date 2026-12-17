namespace VatanAI.Integrations.Commerce.Data.EntityConfigurations;

public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.BusinessId).IsRequired();
        builder.Property(x => x.CustomerId).IsRequired();
        builder.Property(x => x.ServiceId).IsRequired();
        builder.Property(x => x.AssignedUserId);
        builder.Property(x => x.AssignedUsername).HasMaxLength(100);

        builder.Property(x => x.ScheduledAt).IsRequired();
        builder.Property(x => x.EndAt).IsRequired();

        builder.Property(x => x.Status).IsRequired();

        builder.Property(x => x.CustomerNote).HasMaxLength(500);
        builder.Property(x => x.BusinessNote).HasMaxLength(500);
        builder.Property(x => x.CancellationReason).HasMaxLength(500);
        builder.Property(x => x.Channel).HasMaxLength(20).IsRequired();

        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.ConfirmedAt);
        builder.Property(x => x.CanceledAt);

        // Reminder tracking
        builder.Property(x => x.ConfirmationSentAt);
        builder.Property(x => x.Reminder24hSentAt);
        builder.Property(x => x.Reminder2hSentAt);

        // AI-generated summary of the booking conversation
        builder.Property(x => x.AiSummary).HasMaxLength(200);

        // Indexes for common queries
        builder.HasIndex(x => x.BusinessId);
        builder.HasIndex(x => x.CustomerId);
        builder.HasIndex(x => new { x.BusinessId, x.Status });
        builder.HasIndex(x => new { x.BusinessId, x.ScheduledAt });
        builder.HasIndex(x => new { x.BusinessId, x.ServiceId, x.ScheduledAt });
        builder.HasIndex(x => new { x.CustomerId, x.Status });
        builder.HasIndex(x => new { x.BusinessId, x.AssignedUserId, x.ScheduledAt });
    }
}
