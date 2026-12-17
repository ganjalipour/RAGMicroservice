namespace VatanAI.Shared.Events.Integrations.AI2;

/// <summary>
/// Published when the configuration of the Business AI integration changes.
/// </summary>
public record BusinessAIConfigurationChangedEvent(int businessId, bool SummarizeConversations);
