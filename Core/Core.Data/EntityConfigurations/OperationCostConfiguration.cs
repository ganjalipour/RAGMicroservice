using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;

namespace VatanAI.Core.Data.EntityConfigurations;

public class OperationCostConfiguration : IEntityTypeConfiguration<OperationCost>
{
    private static decimal UsdToInternalTokens(decimal usd) => usd * 1000m;

    public void Configure(EntityTypeBuilder<OperationCost> builder)
    {
        builder.Property(x => x.Name).HasMaxLength(120);
        builder.Property(x => x.Description).HasMaxLength(300);
        builder.Property(x => x.Tag).HasMaxLength(30);

        builder.HasIndex(x => x.Type).IsUnique();
        builder.HasIndex(x => x.Tag);

        var operationCosts = new List<OperationCost>();

        SeedAi(operationCosts);
        //SeedEmail(operationCosts);
        //SeedSms(operationCosts);
        //SeedCall(operationCosts);
        //SeedTelegram(operationCosts);
        //SeedWhatsApp(operationCosts);
        //SeedCrm(operationCosts);
        //SeedCommerce(operationCosts);

        builder.HasData(operationCosts);
    }

    private void SeedCommerce(List<OperationCost> operationCosts)
    {
    }

    private void SeedCrm(List<OperationCost> operationCosts)
    {
    }

    private void SeedWhatsApp(List<OperationCost> operationCosts)
    {
        operationCosts.AddRange([
            new()
            {
                Id = (int)OperationType.WhatsApp_SendMessage_Text,
                Name = "Send text message",
                Description = "Send a text message in WhatsApp. Other costs (like AI) are excluded.",
                Tag = "whatsapp.send.message.text",
                Type = OperationType.WhatsApp_SendMessage_Text,
                IntegrationKey = IntegrationKey.WhatsApp,
                TokenUsage = UsdToInternalTokens(0.0001m) // 0.0001 USD per message
            },
            new()
            {
                Id = (int)OperationType.WhatsApp_SendMessage_Media,
                Name = "Send media message",
                Description = "The cost of sending media messages (image, voice, video, file) in WhatsApp per MegaByte. Other costs (like AI) are excluded.",
                Tag = "whatsapp.send.message.media",
                Type = OperationType.WhatsApp_SendMessage_Media,
                IntegrationKey = IntegrationKey.WhatsApp,
                TokenUsage = UsdToInternalTokens(0.01m) // 0.01 USD for sending 1 MegaByte of data
            },
        ]);
    }

    private void SeedTelegram(List<OperationCost> operationCosts)
    {
        operationCosts.AddRange([
            new()
            {
                Id = (int)OperationType.Telegram_SendMessage_Text,
                Name = "Send text message",
                Description = "Send a text message in Telegram. Other costs (like AI) are excluded.",
                Tag = "telegram.send.message.text",
                Type = OperationType.Telegram_SendMessage_Text,
                IntegrationKey = IntegrationKey.Telegram,
                TokenUsage = UsdToInternalTokens(0.0001m) // 0.0001 USD per message
            },
            new()
            {
                Id = (int)OperationType.Telegram_SendMessage_Media,
                Name = "Send media message",
                Description = "The cost of sending media messages (image, voice, video, file) in Telegram per MegaByte. Other costs (like AI) are excluded.",
                Tag = "telegram.send.message.media",
                Type = OperationType.Telegram_SendMessage_Media,
                IntegrationKey = IntegrationKey.Telegram,
                TokenUsage = UsdToInternalTokens(0.01m) // 0.01 USD for sending 1 MegaByte of data
            },
        ]);
    }

    private void SeedCall(List<OperationCost> operationCosts)
    {
        operationCosts.AddRange([
            new()
            {
                Id = (int)OperationType.Call_AnswerCall,
                Name = "Answer calls",
                Description = "Answer calls per minute. This includes VOIP operator cost. Other costs (like AI) are excluded.",
                Tag = "call.answer",
                Type = OperationType.Call_AnswerCall,
                IntegrationKey = IntegrationKey.Call,
                TokenUsage = UsdToInternalTokens(0.3m) // 0.3 USD per minute
            }
         ]);
    }

    private void SeedSms(List<OperationCost> operationCosts)
    {
        operationCosts.AddRange([
            new()
            {
                Id = (int)OperationType.Sms_SendSms,
                Name = "Send SMS",
                Description = "Send 1 SMS",
                Tag = "sms.send",
                Type = OperationType.Sms_SendSms,
                IntegrationKey = IntegrationKey.Sms,
                TokenUsage = UsdToInternalTokens(0.1m)
            }
        ]);
    }

    private void SeedEmail(List<OperationCost> operationCosts)
    {
        operationCosts.AddRange([
            new()
            {
                Id = (int)OperationType.Email_SendEmail,
                Name = "Send email",
                Description = "Send 1 email",
                Tag = "email.send",
                Type = OperationType.Email_SendEmail,
                IntegrationKey = IntegrationKey.Email,
                TokenUsage = UsdToInternalTokens(0.01m)
            }
        ]);
    }

    private void SeedAi(List<OperationCost> operationCosts)
    {

        List<OperationCost> costs = new()
{
    #region OpenAI Embedding
    new()
    {
        Id = (int)OperationType.AI_TokenUsage_Embedding_OpenAI_Small,
        Name = "OpenAI text-embedding-3-smal ",
        Description = "Token usage for OpenAI embedding small model per token",
        Tag = "ai.openai.embedding",
        Type = OperationType.AI_TokenUsage_Embedding_OpenAI_Small,
        IntegrationKey = IntegrationKey.AI,
        TokenUsage = 1 // 10,000 toman baraye har token
    },
    new()
    {
        Id = (int)OperationType.AI_TokenUsage_Embedding_OpenAI_Large,
        Name = "OpenAI Embedding Large",
        Description = "Token usage for OpenAI embedding large model (per 1000 AI tokens)",
        Tag = "ai.openai.embedding",
        Type = OperationType.AI_TokenUsage_Embedding_OpenAI_Large,
        IntegrationKey = IntegrationKey.AI,
        TokenUsage = UsdToInternalTokens(0.13m)
    },
    new()
    {
        Id = (int)OperationType.AI_TokenUsage_Embedding_OpenAI_Ada,
        Name = "OpenAI Embedding Ada",
        Description = "Token usage for OpenAI embedding Ada model (per 1000 AI tokens)",
        Tag = "ai.openai.embedding",
        Type = OperationType.AI_TokenUsage_Embedding_OpenAI_Ada,
        IntegrationKey = IntegrationKey.AI,
        TokenUsage = UsdToInternalTokens(0.1m)
    },
    #endregion

    #region OpenAI Text
    new()
    {
        Id = (int)OperationType.AI_TokenUsage_OpenAI_Gpt4o_Input,
        Name = "OpenAI GPT-4o Input",
        Description = "Input token usage for OpenAI GPT-4o (per 1000 AI tokens)",
        Tag = "ai.openai.input",
        Type = OperationType.AI_TokenUsage_OpenAI_Gpt4o_Input,
        IntegrationKey = IntegrationKey.AI,
        TokenUsage = UsdToInternalTokens(0.0025m)
    },
    new()
    {
        Id = (int)OperationType.AI_TokenUsage_OpenAI_Gpt4o_Output,
        Name = "OpenAI GPT-4o Output",
        Description = "Output token usage for OpenAI GPT-4o (per 1000 AI tokens)",
        Tag = "ai.openai.output",
        Type = OperationType.AI_TokenUsage_OpenAI_Gpt4o_Output,
        IntegrationKey = IntegrationKey.AI,
        TokenUsage = UsdToInternalTokens(0.01m)
    },
    new()
    {
        Id = (int)OperationType.AI_TokenUsage_OpenAI_Gpt4_1Mini_Input,
        Name = "OpenAI GPT-4.1 Mini Input",
        Description = "Input token usage for OpenAI GPT-4.1 mini Mini (per  tokens) toman",
        Tag = "ai.openai.input",
        Type = OperationType.AI_TokenUsage_OpenAI_Gpt4_1Mini_Input,
        IntegrationKey = IntegrationKey.AI,
        TokenUsage = 1 // toman
    },
    new()
    {
        Id = (int)OperationType.AI_TokenUsage_OpenAI_Gpt4_1Mini_Output,
        Name = "OpenAI GPT-4.1 Mini Output",
        Description = "Output token usage for OpenAI GPT-4o Mini (per tokens) toman",
        Tag = "ai.openai.output",
        Type = OperationType.AI_TokenUsage_OpenAI_Gpt4_1Mini_Output,
        IntegrationKey = IntegrationKey.AI,
        TokenUsage = 2 // toman
    },
    new()
    {
        Id = (int)OperationType.AI_TokenUsage_OpenAI_Gpt4Turbo_Input,
        Name = "OpenAI GPT-4 Turbo Input",
        Description = "Input token usage for OpenAI GPT-4 Turbo (per 1000 AI tokens)",
        Tag = "ai.openai.input",
        Type = OperationType.AI_TokenUsage_OpenAI_Gpt4Turbo_Input,
        IntegrationKey = IntegrationKey.AI,
        TokenUsage = UsdToInternalTokens(0.01m)
    },
    new()
    {
        Id = (int)OperationType.AI_TokenUsage_OpenAI_Gpt4Turbo_Output,
        Name = "OpenAI GPT-4 Turbo Output",
        Description = "Output token usage for OpenAI GPT-4 Turbo (per 1000 AI tokens)",
        Tag = "ai.openai.output",
        Type = OperationType.AI_TokenUsage_OpenAI_Gpt4Turbo_Output,
        IntegrationKey = IntegrationKey.AI,
        TokenUsage = UsdToInternalTokens(0.03m)
    },
    new()
    {
        Id = (int)OperationType.AI_TokenUsage_OpenAI_Gpt4_Input,
        Name = "OpenAI GPT-4 Input",
        Description = "Input token usage for OpenAI GPT-4 (per 1000 AI tokens)",
        Tag = "ai.openai.input",
        Type = OperationType.AI_TokenUsage_OpenAI_Gpt4_Input,
        IntegrationKey = IntegrationKey.AI,
        TokenUsage = UsdToInternalTokens(0.03m)
    },
    new()
    {
        Id = (int)OperationType.AI_TokenUsage_OpenAI_Gpt4_Output,
        Name = "OpenAI GPT-4 Output",
        Description = "Output token usage for OpenAI GPT-4 (per 1000 AI tokens)",
        Tag = "ai.openai.output",
        Type = OperationType.AI_TokenUsage_OpenAI_Gpt4_Output,
        IntegrationKey = IntegrationKey.AI,
        TokenUsage = UsdToInternalTokens(0.06m)
    },
    new()
    {
        Id = (int)OperationType.AI_TokenUsage_OpenAI_Gpt35_Input,
        Name = "OpenAI GPT-3.5 Turbo Input",
        Description = "Input token usage for OpenAI GPT-3.5 Turbo (per 1000 AI tokens)",
        Tag = "ai.openai.input",
        Type = OperationType.AI_TokenUsage_OpenAI_Gpt35_Input,
        IntegrationKey = IntegrationKey.AI,
        TokenUsage = UsdToInternalTokens(0.0005m)
    },
    new()
    {
        Id = (int)OperationType.AI_TokenUsage_OpenAI_Gpt35_Output,
        Name = "OpenAI GPT-3.5 Turbo Output",
        Description = "Output token usage for OpenAI GPT-3.5 Turbo (per 1000 AI tokens)",
        Tag = "ai.openai.output",
        Type = OperationType.AI_TokenUsage_OpenAI_Gpt35_Output,
        IntegrationKey = IntegrationKey.AI,
        TokenUsage = UsdToInternalTokens(0.0015m)
    },
    new()
    {
        Id = (int)OperationType.AI_TokenUsage_OpenAI_O1_Input,
        Name = "OpenAI O1 Input",
        Description = "Input token usage for OpenAI O1 model (per 1000 AI tokens)",
        Tag = "ai.openai.input",
        Type = OperationType.AI_TokenUsage_OpenAI_O1_Input,
        IntegrationKey = IntegrationKey.AI,
        TokenUsage = UsdToInternalTokens(0.015m)
    },
    new()
    {
        Id = (int)OperationType.AI_TokenUsage_OpenAI_O1_Output,
        Name = "OpenAI O1 Output",
        Description = "Output token usage for OpenAI O1 model (per 1000 AI tokens)",
        Tag = "ai.openai.output",
        Type = OperationType.AI_TokenUsage_OpenAI_O1_Output,
        IntegrationKey = IntegrationKey.AI,
        TokenUsage = UsdToInternalTokens(0.06m)
    },
    new()
    {
        Id = (int)OperationType.AI_TokenUsage_OpenAI_O1Mini_Input,
        Name = "OpenAI O1 Mini Input",
        Description = "Input token usage for OpenAI O1 Mini model (per 1000 AI tokens)",
        Tag = "ai.openai.input",
        Type = OperationType.AI_TokenUsage_OpenAI_O1Mini_Input,
        IntegrationKey = IntegrationKey.AI,
        TokenUsage = UsdToInternalTokens(0.003m)
    },
    new()
    {
        Id = (int)OperationType.AI_TokenUsage_OpenAI_O1Mini_Output,
        Name = "OpenAI O1 Mini Output",
        Description = "Output token usage for OpenAI O1 Mini model (per 1000 AI tokens)",
        Tag = "ai.openai.output",
        Type = OperationType.AI_TokenUsage_OpenAI_O1Mini_Output,
        IntegrationKey = IntegrationKey.AI,
        TokenUsage = UsdToInternalTokens(0.012m)
    },
    #endregion

    //#region OpenAI Audio
    //new()
    //{
    //    Id = (int)OperationType.AI_TokenUsage_OpenAI_Whisper_Stt,
    //    Name = "OpenAI Whisper STT",
    //    Description = "Audio transcription token usage for OpenAI Whisper (per 1000 AI tokens)",
    //    Tag = "ai.openai.audio",
    //    Type = OperationType.AI_TokenUsage_OpenAI_Whisper_Stt,
    //    IntegrationKey = IntegrationKey.AI,
    //    TokenUsage = UsdToInternalTokens(0.006m)
    //},
    //#endregion

    //#region OpenAI Vision
    //new()
    //{
    //    Id = (int)OperationType.AI_TokenUsage_OpenAI_Gpt4o_Vision,
    //    Name = "OpenAI GPT-4o Vision",
    //    Description = "Vision token usage for OpenAI GPT-4o (per 1000 AI tokens)",
    //    Tag = "ai.openai.vision",
    //    Type = OperationType.AI_TokenUsage_OpenAI_Gpt4o_Vision,
    //    IntegrationKey = IntegrationKey.AI,
    //    TokenUsage = UsdToInternalTokens(0.00255m)
    //},
    //new()
    //{
    //    Id = (int)OperationType.AI_TokenUsage_OpenAI_Gpt4oMini_Vision,
    //    Name = "OpenAI GPT-4o Mini Vision",
    //    Description = "Vision token usage for OpenAI GPT-4o Mini (per 1000 AI tokens)",
    //    Tag = "ai.openai.vision",
    //    Type = OperationType.AI_TokenUsage_OpenAI_Gpt4oMini_Vision,
    //    IntegrationKey = IntegrationKey.AI,
    //    TokenUsage = UsdToInternalTokens(0.000213m)
    //},
    //#endregion

    //#region Google Gemini
    //new()
    //{
    //    Id = (int)OperationType.AI_TokenUsage_Google_GeminiFlash_Input,
    //    Name = "Google Gemini Flash Input",
    //    Description = "Input token usage for Google Gemini Flash (per 1000 AI tokens)",
    //    Tag = "ai.google.input",
    //    Type = OperationType.AI_TokenUsage_Google_GeminiFlash_Input,
    //    IntegrationKey = IntegrationKey.AI,
    //    TokenUsage = UsdToInternalTokens(0.00007m)
    //},
    //new()
    //{
    //    Id = (int)OperationType.AI_TokenUsage_Google_GeminiFlash_Output,
    //    Name = "Google Gemini Flash Output",
    //    Description = "Output token usage for Google Gemini Flash (per 1000 AI tokens)",
    //    Tag = "ai.google.output",
    //    Type = OperationType.AI_TokenUsage_Google_GeminiFlash_Output,
    //    IntegrationKey = IntegrationKey.AI,
    //    TokenUsage = UsdToInternalTokens(0.0003m)
    //},
    //new()
    //{
    //    Id = (int)OperationType.AI_TokenUsage_Google_GeminiPro_Input,
    //    Name = "Google Gemini Pro Input",
    //    Description = "Input token usage for Google Gemini Pro (per 1000 AI tokens)",
    //    Tag = "ai.google.input",
    //    Type = OperationType.AI_TokenUsage_Google_GeminiPro_Input,
    //    IntegrationKey = IntegrationKey.AI,
    //    TokenUsage = UsdToInternalTokens(0.00025m)
    //},
    //new()
    //{
    //    Id = (int)OperationType.AI_TokenUsage_Google_GeminiPro_Output,
    //    Name = "Google Gemini Pro Output",
    //    Description = "Output token usage for Google Gemini Pro (per 1000 AI tokens)",
    //    Tag = "ai.google.output",
    //    Type = OperationType.AI_TokenUsage_Google_GeminiPro_Output,
    //    IntegrationKey = IntegrationKey.AI,
    //    TokenUsage = UsdToInternalTokens(0.0005m)
    //},
    //#endregion

    //#region Anthropic Claude
    //new()
    //{
    //    Id = (int)OperationType.AI_TokenUsage_Anthropic_Sonnet_Input,
    //    Name = "Anthropic Claude Sonnet Input",
    //    Description = "Input token usage for Anthropic Claude Sonnet (per 1000 AI tokens)",
    //    Tag = "ai.anthropic.input",
    //    Type = OperationType.AI_TokenUsage_Anthropic_Sonnet_Input,
    //    IntegrationKey = IntegrationKey.AI,
    //    TokenUsage = UsdToInternalTokens(0.003m)
    //},
    //new()
    //{
    //    Id = (int)OperationType.AI_TokenUsage_Anthropic_Sonnet_Output,
    //    Name = "Anthropic Claude Sonnet Output",
    //    Description = "Output token usage for Anthropic Claude Sonnet (per 1000 AI tokens)",
    //    Tag = "ai.anthropic.output",
    //    Type = OperationType.AI_TokenUsage_Anthropic_Sonnet_Output,
    //    IntegrationKey = IntegrationKey.AI,
    //    TokenUsage = UsdToInternalTokens(0.015m)
    //},
    //new()
    //{
    //    Id = (int)OperationType.AI_TokenUsage_Anthropic_Opus_Input,
    //    Name = "Anthropic Claude Opus Input",
    //    Description = "Input token usage for Anthropic Claude Opus (per 1000 AI tokens)",
    //    Tag = "ai.anthropic.input",
    //    Type = OperationType.AI_TokenUsage_Anthropic_Opus_Input,
    //    IntegrationKey = IntegrationKey.AI,
    //    TokenUsage = UsdToInternalTokens(0.015m)
    //},
    //new()
    //{
    //    Id = (int)OperationType.AI_TokenUsage_Anthropic_Opus_Output,
    //    Name = "Anthropic Claude Opus Output",
    //    Description = "Output token usage for Anthropic Claude Opus (per 1000 AI tokens)",
    //    Tag = "ai.anthropic.output",
    //    Type = OperationType.AI_TokenUsage_Anthropic_Opus_Output,
    //    IntegrationKey = IntegrationKey.AI,
    //    TokenUsage = UsdToInternalTokens(0.075m)
    //},
    //new()
    //{
    //    Id = (int)OperationType.AI_TokenUsage_Anthropic_Haiku_Input,
    //    Name = "Anthropic Claude Haiku Input",
    //    Description = "Input token usage for Anthropic Claude Haiku (per 1000 AI tokens)",
    //    Tag = "ai.anthropic.input",
    //    Type = OperationType.AI_TokenUsage_Anthropic_Haiku_Input,
    //    IntegrationKey = IntegrationKey.AI,
    //    TokenUsage = UsdToInternalTokens(0.00025m)
    //},
    //new()
    //{
    //    Id = (int)OperationType.AI_TokenUsage_Anthropic_Haiku_Output,
    //    Name = "Anthropic Claude Haiku Output",
    //    Description = "Output token usage for Anthropic Claude Haiku (per 1000 AI tokens)",
    //    Tag = "ai.anthropic.output",
    //    Type = OperationType.AI_TokenUsage_Anthropic_Haiku_Output,
    //    IntegrationKey = IntegrationKey.AI,
    //    TokenUsage = UsdToInternalTokens(0.00125m)
    //},
    //new()
    //{
    //    Id = (int)OperationType.AI_TokenUsage_Anthropic_Claude_Vision,
    //    Name = "Anthropic Claude Vision",
    //    Description = "Vision token usage for Anthropic Claude (per 1000 AI tokens)",
    //    Tag = "ai.anthropic.vision",
    //    Type = OperationType.AI_TokenUsage_Anthropic_Claude_Vision,
    //    IntegrationKey = IntegrationKey.AI,
    //    TokenUsage = UsdToInternalTokens(0.0024m)
    //},
    //#endregion

    //#region DeepSeek
    //new()
    //{
    //    Id = (int)OperationType.AI_TokenUsage_DeepSeek_Chat_Input,
    //    Name = "DeepSeek Chat Input",
    //    Description = "Input token usage for DeepSeek Chat model (per 1000 AI tokens)",
    //    Tag = "ai.deepseek.input",
    //    Type = OperationType.AI_TokenUsage_DeepSeek_Chat_Input,
    //    IntegrationKey = IntegrationKey.AI,
    //    TokenUsage = UsdToInternalTokens(0.00014m)
    //},
    //new()
    //{
    //    Id = (int)OperationType.AI_TokenUsage_DeepSeek_Chat_Output,
    //    Name = "DeepSeek Chat Output",
    //    Description = "Output token usage for DeepSeek Chat model (per 1000 AI tokens)",
    //    Tag = "ai.deepseek.output",
    //    Type = OperationType.AI_TokenUsage_DeepSeek_Chat_Output,
    //    IntegrationKey = IntegrationKey.AI,
    //    TokenUsage = UsdToInternalTokens(0.00028m)
    //},
    //new()
    //{
    //    Id = (int)OperationType.AI_TokenUsage_DeepSeek_Reasoner_Input,
    //    Name = "DeepSeek Reasoner Input",
    //    Description = "Input token usage for DeepSeek Reasoner model (per 1000 AI tokens)",
    //    Tag = "ai.deepseek.input",
    //    Type = OperationType.AI_TokenUsage_DeepSeek_Reasoner_Input,
    //    IntegrationKey = IntegrationKey.AI,
    //    TokenUsage = UsdToInternalTokens(0.00016m)
    //},
    //new()
    //{
    //    Id = (int)OperationType.AI_TokenUsage_DeepSeek_Reasoner_Output,
    //    Name = "DeepSeek Reasoner Output",
    //    Description = "Output token usage for DeepSeek Reasoner model (per 1000 AI tokens)",
    //    Tag = "ai.deepseek.output",
    //    Type = OperationType.AI_TokenUsage_DeepSeek_Reasoner_Output,
    //    IntegrationKey = IntegrationKey.AI,
    //    TokenUsage = UsdToInternalTokens(0.00032m)
    //},
    //#endregion

    //#region Grok
    //new()
    //{
    //    Id = (int)OperationType.AI_TokenUsage_Grok2_Input,
    //    Name = "Grok2 Input",
    //    Description = "Input token usage for Grok2 model (per 1000 AI tokens)",
    //    Tag = "ai.grok.input",
    //    Type = OperationType.AI_TokenUsage_Grok2_Input,
    //    IntegrationKey = IntegrationKey.AI,
    //    TokenUsage = UsdToInternalTokens(0.0002m)
    //},
    //new()
    //{
    //    Id = (int)OperationType.AI_TokenUsage_Grok2_Output,
    //    Name = "Grok2 Output",
    //    Description = "Output token usage for Grok2 model (per 1000 AI tokens)",
    //    Tag = "ai.grok.output",
    //    Type = OperationType.AI_TokenUsage_Grok2_Output,
    //    IntegrationKey = IntegrationKey.AI,
    //    TokenUsage = UsdToInternalTokens(0.001m)
    //},
    //new()
    //{
    //    Id = (int)OperationType.AI_TokenUsage_Grok2Mini_Input,
    //    Name = "Grok2 Mini Input",
    //    Description = "Input token usage for Grok2 Mini model (per 1000 AI tokens)",
    //    Tag = "ai.grok.input",
    //    Type = OperationType.AI_TokenUsage_Grok2Mini_Input,
    //    IntegrationKey = IntegrationKey.AI,
    //    TokenUsage = UsdToInternalTokens(0.0001m)
    //},
    //new()
    //{
    //    Id = (int)OperationType.AI_TokenUsage_Grok2Mini_Output,
    //    Name = "Grok2 Mini Output",
    //    Description = "Output token usage for Grok2 Mini model (per 1000 AI tokens)",
    //    Tag = "ai.grok.output",
    //    Type = OperationType.AI_TokenUsage_Grok2Mini_Output,
    //    IntegrationKey = IntegrationKey.AI,
    //    TokenUsage = UsdToInternalTokens(0.0005m)
    //},
    //#endregion

    //#region Mistral
    //new()
    //{
    //    Id = (int)OperationType.AI_TokenUsage_Mistral_Large_Input,
    //    Name = "Mistral Large Input",
    //    Description = "Input token usage for Mistral Large model (per 1000 AI tokens)",
    //    Tag = "ai.mistral.input",
    //    Type = OperationType.AI_TokenUsage_Mistral_Large_Input,
    //    IntegrationKey = IntegrationKey.AI,
    //    TokenUsage = UsdToInternalTokens(0.00025m)
    //},
    //new()
    //{
    //    Id = (int)OperationType.AI_TokenUsage_Mistral_Large_Output,
    //    Name = "Mistral Large Output",
    //    Description = "Output token usage for Mistral Large model (per 1000 AI tokens)",
    //    Tag = "ai.mistral.output",
    //    Type = OperationType.AI_TokenUsage_Mistral_Large_Output,
    //    IntegrationKey = IntegrationKey.AI,
    //    TokenUsage = UsdToInternalTokens(0.00125m)
    //},
    //new()
    //{
    //    Id = (int)OperationType.AI_TokenUsage_Mistral_Small_Input,
    //    Name = "Mistral Small Input",
    //    Description = "Input token usage for Mistral Small model (per 1000 AI tokens)",
    //    Tag = "ai.mistral.input",
    //    Type = OperationType.AI_TokenUsage_Mistral_Small_Input,
    //    IntegrationKey = IntegrationKey.AI,
    //    TokenUsage = UsdToInternalTokens(0.0001m)
    //},
    //new()
    //{
    //    Id = (int)OperationType.AI_TokenUsage_Mistral_Small_Output,
    //    Name = "Mistral Small Output",
    //    Description = "Output token usage for Mistral Small model (per 1000 AI tokens)",
    //    Tag = "ai.mistral.output",
    //    Type = OperationType.AI_TokenUsage_Mistral_Small_Output,
    //    IntegrationKey = IntegrationKey.AI,
    //    TokenUsage = UsdToInternalTokens(0.0005m)
    //}
    //#endregion
        };

        operationCosts.AddRange(costs);
    }
}