using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VatanAI.Integration.Bale.Common.Entities;
namespace VatanAI.Integration.Bale.Common.Data.EntityConfigurations;

public class AdminBotChatConfiguration : IEntityTypeConfiguration<AdminBotChat>
{
    public void Configure(EntityTypeBuilder<AdminBotChat> builder)
    {
        builder.Property(x => x.CreatedAt).HasPrecision(2);
        builder.Property(x => x.UserName).HasMaxLength(30);
        builder.Property(x => x.FirstName).HasMaxLength(30);
        builder.Property(x => x.MobileNumber).HasMaxLength(15);


        builder.HasIndex(x => x.BaleUserId).IsUnique();
        builder.HasIndex(x => x.CoreUserId).IsUnique();
        builder.HasIndex(x => x.MobileNumber).IsUnique();

    }
}