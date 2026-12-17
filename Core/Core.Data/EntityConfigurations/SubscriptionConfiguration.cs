namespace VatanAI.Core.Data.EntityConfigurations;

public class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
{
    public void Configure(EntityTypeBuilder<Subscription> builder)
    {
        // Every business can have at most 1 subscription
        builder.HasIndex(x => x.BusinessId).IsUnique();
    }
}