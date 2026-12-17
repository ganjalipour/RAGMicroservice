namespace VatanAI.Core.Data.EntityConfigurations;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.Property(x => x.TrackingCode).HasMaxLength(50);
        builder.Property(x => x.IpgTrackingCode).HasMaxLength(50);
        builder.Property(x => x.SecurityToken).HasMaxLength(50);

        //builder.HasIndex(x => x.SecurityToken).IsUnique();
        builder.HasIndex(x => x.TrackingCode).IsUnique();

        //builder.OwnsOne(a => a.Data, b =>
        //{
        //    b.ToJson();

        //    b.OwnsOne(c => c.Stripe, d =>
        //    {
        //        d.Property(x => x.SessionId).HasMaxLength(25);
        //    });

        //    //b.OwnsOne(c => c.Paypal, d =>
        //    //{
        //    //    d.Property(x => x.OrderId).HasMaxLength(25);
        //    //    d.Property(x => x.TransactionId).HasMaxLength(128);
        //    //});
        //});
    }
}