// Billing domain enums
namespace VatanAI.Shared.Common.VatanAIApplication.Enums.Core;

/// <summary>
/// A billable operation type
/// Should be renamed to ===> BillableOperationType
/// </summary>
public enum OperationType
{
    #region AI operations start from 10000

    // =========================
    // OpenAI (Start from 10100)
    // =========================

    // Embedding
    AI_TokenUsage_Embedding_OpenAI_Small = 10100,
    AI_TokenUsage_Embedding_OpenAI_Large = 10101,
    AI_TokenUsage_Embedding_OpenAI_Ada = 10102,

    // Text
    AI_TokenUsage_OpenAI_Gpt4o_Input = 10110,
    AI_TokenUsage_OpenAI_Gpt4o_Output = 10111,
    AI_TokenUsage_OpenAI_Gpt4_1Mini_Input = 10112,
    AI_TokenUsage_OpenAI_Gpt4_1Mini_Output = 10113,
    AI_TokenUsage_OpenAI_Gpt4Turbo_Input = 10114,
    AI_TokenUsage_OpenAI_Gpt4Turbo_Output = 10115,
    AI_TokenUsage_OpenAI_Gpt4_Input = 10116,
    AI_TokenUsage_OpenAI_Gpt4_Output = 10117,
    AI_TokenUsage_OpenAI_Gpt35_Input = 10118,
    AI_TokenUsage_OpenAI_Gpt35_Output = 10119,
    AI_TokenUsage_OpenAI_O1_Input = 10120,
    AI_TokenUsage_OpenAI_O1_Output = 10121,
    AI_TokenUsage_OpenAI_O1Mini_Input = 10122,
    AI_TokenUsage_OpenAI_O1Mini_Output = 10123,

    // Audio
    AI_TokenUsage_OpenAI_Whisper_Stt = 10140,

    // Vision
    AI_TokenUsage_OpenAI_Gpt4o_Vision = 10150,
    AI_TokenUsage_OpenAI_Gpt4oMini_Vision = 10151,


    // =========================
    // Google Gemini (Start from 10200)
    // =========================

    AI_TokenUsage_Google_GeminiFlash_Input = 10200,
    AI_TokenUsage_Google_GeminiFlash_Output = 10201,
    AI_TokenUsage_Google_GeminiPro_Input = 10202,
    AI_TokenUsage_Google_GeminiPro_Output = 10203,


    // =========================
    // Anthropic Claude (Start from 10300)
    // =========================

    AI_TokenUsage_Anthropic_Sonnet_Input = 10300,
    AI_TokenUsage_Anthropic_Sonnet_Output = 10301,
    AI_TokenUsage_Anthropic_Opus_Input = 10302,
    AI_TokenUsage_Anthropic_Opus_Output = 10303,
    AI_TokenUsage_Anthropic_Haiku_Input = 10304,
    AI_TokenUsage_Anthropic_Haiku_Output = 10305,
    AI_TokenUsage_Anthropic_Claude_Vision = 10350,


    // =========================
    // DeepSeek (Start from 10400)
    // =========================

    AI_TokenUsage_DeepSeek_Chat_Input = 10400,
    AI_TokenUsage_DeepSeek_Chat_Output = 10401,
    AI_TokenUsage_DeepSeek_Reasoner_Input = 10402,
    AI_TokenUsage_DeepSeek_Reasoner_Output = 10403,


    // =========================
    // Grok (Start from 10500)
    // =========================

    AI_TokenUsage_Grok2_Input = 10500,
    AI_TokenUsage_Grok2_Output = 10501,
    AI_TokenUsage_Grok2Mini_Input = 10502,
    AI_TokenUsage_Grok2Mini_Output = 10503,


    // =========================
    // Mistral (Start from 10600)
    // =========================
    AI_TokenUsage_Mistral_Large_Input = 10600,
    AI_TokenUsage_Mistral_Large_Output = 10601,
    AI_TokenUsage_Mistral_Small_Input = 10602,
    AI_TokenUsage_Mistral_Small_Output = 10603,

    #endregion

    #region Commerce operations start from 20000
    #endregion

    #region Booking operations start from 30000
    #endregion

    #region Crm operations start from 40000

    #endregion

    #region ImageGallery operations start from 50000
    #endregion

    #region Call operations start from 60000
    Call_AnswerCall = 60000,

    #endregion

    #region Sms operations start from 70000
    Sms_SendSms = 70000,
    #endregion

    #region Email operations start from 80000
    Email_SendEmail = 80000,
    #endregion

    #region Telegram operations start from 90000
    Telegram_SendMessage_Text = 90000,
    Telegram_SendMessage_Media = 90001,
    #endregion

    #region WhatsApp operations start from 100000
    WhatsApp_SendMessage_Text = 100000,
    WhatsApp_SendMessage_Media = 100001,
    #endregion

    #region Instagram operations start from 110000
    #endregion

    #region GoogleCalendar operations start from 120000
    #endregion
}