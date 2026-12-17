namespace VatanAI.Core.Data.EntityConfigurations;

public class BusinessDataItemConfiguration : IEntityTypeConfiguration<BusinessDataItem>
{
    public void Configure(EntityTypeBuilder<BusinessDataItem> builder)
    {
        builder.Property(x => x.Value).HasMaxLength(4000);
    }
}