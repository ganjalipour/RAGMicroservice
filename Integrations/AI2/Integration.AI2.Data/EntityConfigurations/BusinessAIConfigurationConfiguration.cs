namespace VatanAI.Integration.AI2.RAG.Data;

public class BusinessAIConfigurationConfiguration : IEntityTypeConfiguration<BusinessAIConfiguration>
{
    public void Configure(EntityTypeBuilder<BusinessAIConfiguration> builder)
    {
        builder.HasIndex(x => x.BusinessId).IsUnique();

        builder.HasOne(x => x.TextAiModel)
            .WithMany()
            .HasForeignKey(x => x.TextAiModelId);
    }
}
