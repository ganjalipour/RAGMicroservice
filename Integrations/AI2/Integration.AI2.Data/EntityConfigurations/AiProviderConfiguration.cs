using VatanAI.Shared.Common.VatanAIApplication.Enums.Integrations;

namespace VatanAI.Integration.AI2.RAG.Data;

public class AiProviderConfiguration : IEntityTypeConfiguration<AiProvider>
{
    public void Configure(EntityTypeBuilder<AiProvider> builder)
    {
        builder.Property(x => x.Name).HasMaxLength(30);

        builder.HasMany(x => x.AiModels)
            .WithOne(x => x.AiProvider)
            .HasForeignKey(x => x.AiProviderId);

        Seed(builder);
    }

    private void Seed(EntityTypeBuilder<AiProvider> builder)
    {
        builder.HasData(
            new AiProvider(1, AiProviderKey.OpenAI, "OpenAI", true),
            new AiProvider(2, AiProviderKey.Anthropic, "Anthropic", true),
            new AiProvider(3, AiProviderKey.Google, "Google", true),
            new AiProvider(4, AiProviderKey.Mistral, "Mistral", true),
            new AiProvider(5, AiProviderKey.Grok, "Groq", true),
            new AiProvider(6, AiProviderKey.DeepSeek, "DeepSeek", true)
        );

    }
}
