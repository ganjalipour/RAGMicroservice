namespace VatanAI.Core.Data.EntityConfigurations;

public class WalletConfiguration : IEntityTypeConfiguration<Wallet>
{
    public void Configure(EntityTypeBuilder<Wallet> builder)
    {
        builder.HasMany(x => x.WalletTransactions)
            .WithOne(x => x.Wallet)
            .HasForeignKey(x => x.WalletId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Business)
            .WithOne(x => x.Wallet)
            .HasForeignKey<Wallet>(x => x.BusinessId);

        Seed(builder);
    }

    private void Seed(EntityTypeBuilder<Wallet> builder)
    {
        //var accounts = new List<Wallet>()
        //{
        //    new Wallet()
        //    {
        //        Id = 1,
        //    },
        //};

        //builder.HasData(accounts);
    }
}

