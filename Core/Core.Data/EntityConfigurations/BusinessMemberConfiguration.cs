namespace VatanAI.Core.Data.EntityConfigurations;

public class BusinessMemberConfiguration : IEntityTypeConfiguration<BusinessMember>
{
    public void Configure(EntityTypeBuilder<BusinessMember> builder)
    {
        //builder.Property(x => x.Name);

        builder.HasOne(x => x.User)
            .WithOne()
            .HasForeignKey<BusinessMember>(x => x.UserId);
    }
}