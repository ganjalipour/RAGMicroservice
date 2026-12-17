using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;

namespace VatanAI.Core.Data.EntityConfigurations;

public class PlanConfiguration : IEntityTypeConfiguration<Plan>
{
    public void Configure(EntityTypeBuilder<Plan> builder)
    {
        builder.Property(x => x.Name).HasMaxLength(20);
        //builder.Property(x => x.Tag).HasMaxLength(20);

        //builder.OwnsOne(x => x.Data, o =>
        //{
        //    o.ToJson();
        //});

        builder
            .HasMany(x => x.Subscriptions)
            .WithOne(x => x.Plan)
            .HasForeignKey(x => x.PlanId);

        Seed(builder);
    }

    private void Seed(EntityTypeBuilder<Plan> builder)
    {
        var plans = new List<Plan>()
        {
            new Plan
            {
                Id = 1,
                IsActive = true,
                Key = PlanKey.Free,
                Name = "رایگان",
                Price = 0,
                BaseTokens = 0,
                BonusPercent = 0,
                ObjectStorageItemsQuota = 3, // 3 Files
                ObjectStorageBytesQuota = 30 * 1024 * 1024, // 30 MB,
                DisplayOrder = 4 // Last
            },
            new Plan
            {
                Id = 2,
                IsActive = true,
                Key = PlanKey.Eco,
                Name = "اکو",
                Price = 10_000_000, // IRR
                BaseTokens = 1_000_000,
                BonusPercent = 0,
                ObjectStorageItemsQuota = 20, // 20 Files
                ObjectStorageBytesQuota = 200 * 1024 * 1024, // 200 MB
                DisplayOrder = 1,
            },
            new Plan
            {
                Id = 3,
                IsActive = false,
                Key = PlanKey.Pro,
                Name = "حرفه‌ای",
                Price = 48_000_000, // IRR
                BaseTokens = 48_800_000,
                BonusPercent = 10,
                ObjectStorageItemsQuota = 50, // 20 Files
                ObjectStorageBytesQuota = 500 * 1024 * 1024, // 500 MB
                DisplayOrder = 2,
            },
            new Plan
            {
                Id = 4,
                IsActive = false,
                Key = PlanKey.Enterprise,
                Name = "سازمانی",
                Price = 95_000_000, // IRR
                BaseTokens = 9_500_000,
                BonusPercent = 25,
                ObjectStorageItemsQuota = 50, // 20 Files
                ObjectStorageBytesQuota = 500 * 1024 * 1024, // 500 MB
                DisplayOrder = 3,
            }
        };

        builder.HasData(plans);
    }
}