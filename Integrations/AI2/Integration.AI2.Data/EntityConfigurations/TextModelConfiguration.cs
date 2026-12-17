using VatanAI.Integration.AI2.Entity.Entites.AiModels;
using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;
using VatanAI.Shared.Common.VatanAIApplication.Enums.Integrations;

namespace VatanAI.Integration.AI2.RAG.Data;

public class TextModelConfiguration : IEntityTypeConfiguration<TextAiModel>
{
    public void Configure(EntityTypeBuilder<TextAiModel> builder)
    {
        // builder.Property(x => x.Embedding).HasColumnType("vector(1536)");
        builder.Property(x => x.Name).HasMaxLength(50);
        builder.Property(x => x.DisplayName).HasMaxLength(50);

        Seed(builder);
    }

    private void Seed(EntityTypeBuilder<TextAiModel> builder)
    {
        builder.HasData(

            // =========================
            // OpenAI (IDs: 1xxx)
            // =========================
            new TextAiModel(
                id: 1003,
                aiProviderId: (int)AiProviderKey.OpenAI,
                name: "gpt-4o",
                displayName: "GPT-4o",
                isActive: true,
                inputOperationType: OperationType.AI_TokenUsage_OpenAI_Gpt4o_Input,
                outputOperationType: OperationType.AI_TokenUsage_OpenAI_Gpt4o_Output,
                visionOperationType: OperationType.AI_TokenUsage_OpenAI_Gpt4o_Vision),

            new TextAiModel(
                id: 1004,
                aiProviderId: (int)AiProviderKey.OpenAI,
                name: "gpt-4.1-mini",
                displayName: "GPT-4.1 Mini",
                isActive: true,
                inputOperationType: OperationType.AI_TokenUsage_OpenAI_Gpt4_1Mini_Input,
                outputOperationType: OperationType.AI_TokenUsage_OpenAI_Gpt4_1Mini_Output,
                visionOperationType: OperationType.AI_TokenUsage_OpenAI_Gpt4oMini_Vision),

            new TextAiModel(
                id: 1005,
                aiProviderId: (int)AiProviderKey.OpenAI,
                name: "gpt-4-turbo",
                displayName: "GPT-4 Turbo",
                isActive: true,
                inputOperationType: OperationType.AI_TokenUsage_OpenAI_Gpt4Turbo_Input,
                outputOperationType: OperationType.AI_TokenUsage_OpenAI_Gpt4Turbo_Output,
                visionOperationType: null),

            new TextAiModel(
                id: 1006,
                aiProviderId: (int)AiProviderKey.OpenAI,
                name: "gpt-4",
                displayName: "GPT-4",
                isActive: true,
                inputOperationType: OperationType.AI_TokenUsage_OpenAI_Gpt4_Input,
                outputOperationType: OperationType.AI_TokenUsage_OpenAI_Gpt4_Output,
                visionOperationType: null),

            new TextAiModel(
                id: 1007,
                aiProviderId: (int)AiProviderKey.OpenAI,
                name: "gpt-3.5-turbo",
                displayName: "GPT-3.5 Turbo",
                isActive: true,
                inputOperationType: OperationType.AI_TokenUsage_OpenAI_Gpt35_Input,
                outputOperationType: OperationType.AI_TokenUsage_OpenAI_Gpt35_Output,
                visionOperationType: null),

            new TextAiModel(
                id: 1008,
                aiProviderId: (int)AiProviderKey.OpenAI,
                name: "o1",
                displayName: "o1",
                isActive: true,
                inputOperationType: OperationType.AI_TokenUsage_OpenAI_O1_Input,
                outputOperationType: OperationType.AI_TokenUsage_OpenAI_O1_Output,
                visionOperationType: null),

            new TextAiModel(
                id: 1009,
                aiProviderId: (int)AiProviderKey.OpenAI,
                name: "o1-mini",
                displayName: "o1 Mini",
                isActive: true,
                inputOperationType: OperationType.AI_TokenUsage_OpenAI_O1Mini_Input,
                outputOperationType: OperationType.AI_TokenUsage_OpenAI_O1Mini_Output,
                visionOperationType: null),

            // =========================
            // Google (IDs: 2xxx)
            // =========================

            new TextAiModel(
                id: 2000,
                aiProviderId: (int)AiProviderKey.Google,
                name: "gemini-2.5-flash",
                displayName: "Gemini 2.5 Flash",
                isActive: true,
                inputOperationType: OperationType.AI_TokenUsage_Google_GeminiFlash_Input,
                outputOperationType: OperationType.AI_TokenUsage_Google_GeminiFlash_Output,
                visionOperationType: null),

            new TextAiModel(
                id: 2001,
                aiProviderId: (int)AiProviderKey.Google,
                name: "gemini-2.5-pro",
                displayName: "Gemini 2.5 Pro",
                isActive: true,
                inputOperationType: OperationType.AI_TokenUsage_Google_GeminiPro_Input,
                outputOperationType: OperationType.AI_TokenUsage_Google_GeminiPro_Output,
                visionOperationType: null),

            // =========================
            // Anthropic (IDs: 3xxx)
            // =========================

            new TextAiModel(
                id: 3000,
                aiProviderId: (int)AiProviderKey.Anthropic,
                name: "claude-sonnet",
                displayName: "Claude Sonnet",
                isActive: true,
                inputOperationType: OperationType.AI_TokenUsage_Anthropic_Sonnet_Input,
                outputOperationType: OperationType.AI_TokenUsage_Anthropic_Sonnet_Output,
                visionOperationType: OperationType.AI_TokenUsage_Anthropic_Claude_Vision),

            new TextAiModel(
                id: 3001,
                aiProviderId: (int)AiProviderKey.Anthropic,
                name: "claude-opus",
                displayName: "Claude Opus",
                isActive: true,
                inputOperationType: OperationType.AI_TokenUsage_Anthropic_Opus_Input,
                outputOperationType: OperationType.AI_TokenUsage_Anthropic_Opus_Output,
                visionOperationType: OperationType.AI_TokenUsage_Anthropic_Claude_Vision),

            new TextAiModel(
                id: 3002,
                aiProviderId: (int)AiProviderKey.Anthropic,
                name: "claude-haiku",
                displayName: "Claude Haiku",
                isActive: true,
                inputOperationType: OperationType.AI_TokenUsage_Anthropic_Haiku_Input,
                outputOperationType: OperationType.AI_TokenUsage_Anthropic_Haiku_Output,
                visionOperationType: OperationType.AI_TokenUsage_Anthropic_Claude_Vision),

            // =========================
            // DeepSeek (IDs: 4xxx)
            // =========================

            new TextAiModel(
                id: 4000,
                aiProviderId: (int)AiProviderKey.DeepSeek,
                name: "deepseek-chat",
                displayName: "DeepSeek Chat",
                isActive: true,
                inputOperationType: OperationType.AI_TokenUsage_DeepSeek_Chat_Input,
                outputOperationType: OperationType.AI_TokenUsage_DeepSeek_Chat_Output,
                visionOperationType: null),

            new TextAiModel(
                id: 4001,
                aiProviderId: (int)AiProviderKey.DeepSeek,
                name: "deepseek-reasoner",
                displayName: "DeepSeek Reasoner",
                isActive: true,
                inputOperationType: OperationType.AI_TokenUsage_DeepSeek_Reasoner_Input,
                outputOperationType: OperationType.AI_TokenUsage_DeepSeek_Reasoner_Output,
                visionOperationType: null),

            // =========================
            // Grok (IDs: 5xxx)
            // =========================

            new TextAiModel(
                id: 5000,
                aiProviderId: (int)AiProviderKey.Grok,
                name: "grok-2",
                displayName: "Grok 2",
                isActive: true,
                inputOperationType: OperationType.AI_TokenUsage_Grok2_Input,
                outputOperationType: OperationType.AI_TokenUsage_Grok2_Output,
                visionOperationType: null),

            new TextAiModel(
                id: 5001,
                aiProviderId: (int)AiProviderKey.Grok,
                name: "grok-2-mini",
                displayName: "Grok 2 Mini",
                isActive: true,
                inputOperationType: OperationType.AI_TokenUsage_Grok2Mini_Input,
                outputOperationType: OperationType.AI_TokenUsage_Grok2Mini_Output,
                visionOperationType: null),

            // =========================
            // Mistral (IDs: 6xxx)
            // =========================

            new TextAiModel(
                id: 6000,
                aiProviderId: (int)AiProviderKey.Mistral,
                name: "mistral-large",
                displayName: "Mistral Large",
                isActive: true,
                inputOperationType: OperationType.AI_TokenUsage_Mistral_Large_Input,
                outputOperationType: OperationType.AI_TokenUsage_Mistral_Large_Output,
                visionOperationType: null),

            new TextAiModel(
                id: 2401,
                aiProviderId: (int)AiProviderKey.Mistral,
                name: "mistral-small",
                displayName: "Mistral Small",
                isActive: true,
                inputOperationType: OperationType.AI_TokenUsage_Mistral_Small_Input,
                outputOperationType: OperationType.AI_TokenUsage_Mistral_Small_Output,
                visionOperationType: null)
        );
    }
}
