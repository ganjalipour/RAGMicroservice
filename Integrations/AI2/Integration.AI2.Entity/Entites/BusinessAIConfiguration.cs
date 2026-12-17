using VatanAI.Integration.AI2.Entity.Entites.AiModels;
namespace VatanAI.Integration.AI2.Entity.Entities;

/// <summary>
/// AI configurations for each business
/// </summary>
public class BusinessAIConfiguration : AppEntity
{
    public int BusinessId { get; set; }
    public int TextAiModelId { get; set; }

    /// <summary>
    /// Is AI services active for the business
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Indicates whether the AI should summarize conversations for the business.
    /// </summary>
    public bool SummarizeConversations { get; set; }

    //public bool IsBaleMessangerActive { get; set; }
    //public bool IsTelegramMessangerActive { get; set; }

    public TextAiModel TextAiModel { get; set; }

    public BusinessAIConfiguration()
    {
    }

    public BusinessAIConfiguration(int businessId, int textAiModelId) : this()
    {
        BusinessId = businessId;
        TextAiModelId = textAiModelId;
        SummarizeConversations = false;
        IsActive = true;
    }
}

