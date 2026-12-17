using VatanAI.Integration.AI2.Entity.Entites.AiModels;
using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;
using VatanAI.Shared.Common.VatanAIApplication.Enums.Integrations;

namespace VatanAI.Integration.AI2.RAG.Data;

public class EmbeddingModelConfiguration : IEntityTypeConfiguration<EmbeddingAiModel>
{
    public void Configure(EntityTypeBuilder<EmbeddingAiModel> builder)
    {
        // builder.Property(x => x.Embedding).HasColumnType("vector(1536)");
        builder.Property(x => x.Name).HasMaxLength(50);
        builder.Property(x => x.DisplayName).HasMaxLength(50);

        Seed(builder);
    }

    private void Seed(EntityTypeBuilder<EmbeddingAiModel> builder)
    {
        // =========================
        // OpenAI (IDs: 1xxx)
        // =========================
        builder.HasData(
            new EmbeddingAiModel(
                id: 1000,
                aiProviderId: (int)AiProviderKey.OpenAI,
                name: "text-embedding-3-small",
                displayName: "Text Embedding 3 Small",
                isActive: true,
                operationType: OperationType.AI_TokenUsage_Embedding_OpenAI_Small),

            new EmbeddingAiModel(
                id: 1001,
                aiProviderId: (int)AiProviderKey.OpenAI,
                name: "text-embedding-3-large",
                displayName: "Text Embedding 3 Large",
                isActive: true,
                operationType: OperationType.AI_TokenUsage_Embedding_OpenAI_Large),

            new EmbeddingAiModel(
                id: 1002,
                aiProviderId: (int)AiProviderKey.OpenAI,
                name: "text-embedding-ada-002",
                displayName: "Text Embedding Ada 002",
                isActive: true,
                operationType: OperationType.AI_TokenUsage_Embedding_OpenAI_Ada)
        );
    }
}
