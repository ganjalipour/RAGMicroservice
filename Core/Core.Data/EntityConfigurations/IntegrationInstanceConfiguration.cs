namespace VatanAI.Core.Data.EntityConfigurations;

public class IntegrationInstanceConfiguration : IEntityTypeConfiguration<IntegrationInstance>
{
    public void Configure(EntityTypeBuilder<IntegrationInstance> builder)
    {

        builder.HasIndex(x => new { x.BusinessId, x.IntegrationId }).IsUnique();
        builder.HasKey(x => x.Id);

        builder.Property(x => x.BusinessId).IsRequired();
        builder.Property(x => x.IntegrationId).IsRequired();
        builder.Property(x => x.IntegrationKey).IsRequired();
        builder.Property(x => x.IsActive).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.Data).IsRequired();

        // Indexed lookup fields for fast queries (denormalized from Configuration)


        // Each business has at most ONE instance per integration type
        builder.HasIndex(x => new { x.BusinessId, x.IntegrationKey }).IsUnique();
    }
}