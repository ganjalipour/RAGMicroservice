namespace VatanAI.Core.Data.EntityConfigurations;

public class WalletTransactionConfiguration : IEntityTypeConfiguration<WalletTransaction>
{
    public void Configure(EntityTypeBuilder<WalletTransaction> builder)
    {
        builder.Property(x => x.Description).HasMaxLength(150);
    }
}