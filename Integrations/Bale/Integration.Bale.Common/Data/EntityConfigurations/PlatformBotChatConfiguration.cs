using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VatanAI.Integration.Bale.Common.Entities;
namespace VatanAI.Integration.Bale.Common.Data.EntityConfigurations;

public class PlatformBotChatConfiguration : IEntityTypeConfiguration<PlatformBotChat>
{
    public void Configure(EntityTypeBuilder<PlatformBotChat> builder)
    {
        builder.Property(x => x.CreatedAt).HasPrecision(2);
        builder.Property(x => x.UserName).HasMaxLength(30);
        builder.Property(x => x.FirstName).HasMaxLength(30);
        builder.Property(x => x.MobileNumber).HasMaxLength(15);
        builder.OwnsOne(x => x.State, y =>
        {
            y.ToJson();
            y.OwnsOne(z => z.FileUpload, a =>
            {
                a.Property(z => z.FileId).HasMaxLength(50);
            });
        });

        builder.HasIndex(x => x.MobileNumber).IsUnique();
        builder.HasIndex(x => x.BaleUserId).IsUnique();
        builder.HasIndex(x => x.BusinessMemberId).IsUnique();
        
    }
}