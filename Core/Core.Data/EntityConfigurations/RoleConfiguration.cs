using VatanAI.Shared.Common.VatanAIApplication;
using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;

namespace VatanAI.Core.Data.EntityConfigurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.Property(x => x.Name).HasMaxLength(50);

        Seed(builder);
    }

    private void Seed(EntityTypeBuilder<Role> builder)
    {
        var items = new List<Role>
        {
            new() { Id = 1, Code =  RoleCode.SystemAdministrator, Name = "مدیر سامانه", ClaimName = AppClaimNames.SystemAdministrator},
            new() { Id = 2, Code =  RoleCode.SystemReporter, Name = "گزارشگر", ClaimName = AppClaimNames.SystemReporter },
        };

        builder.HasData(items);
    }
}