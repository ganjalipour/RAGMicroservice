using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VatanAI.Integration.Bale.Common.Entities;
namespace VatanAI.Integration.Bale.Common.Data.EntityConfigurations;

public class BusinessBotChatConfiguration : IEntityTypeConfiguration<BusinessBotChat>
{
    public void Configure(EntityTypeBuilder<BusinessBotChat> builder)
    {
        builder.Property(x => x.CreatedAt).HasPrecision(2);
        builder.Property(x => x.UserName).HasMaxLength(30);
        builder.Property(x => x.FirstName).HasMaxLength(30);

        builder.HasIndex(x => x.BaleUserId).IsUnique();
    }
}