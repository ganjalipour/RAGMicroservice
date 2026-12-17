using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VatanAI.Integration.Bale.Common.Entities;
namespace VatanAI.Integration.Bale.Common.Data.EntityConfigurations;

public class BusinessConfigurationConfiguration : IEntityTypeConfiguration<BusinessConfiguration>
{
    public void Configure(EntityTypeBuilder<BusinessConfiguration> builder)
    {
        builder.Property(x => x.BotToken).HasMaxLength(64);
        builder.Property(x => x.CustomerWelcomeMessage).HasMaxLength(200);

        builder.HasIndex(x => x.BusinessId).IsUnique();
        builder.HasIndex(x => x.BotToken).IsUnique();
    }
}