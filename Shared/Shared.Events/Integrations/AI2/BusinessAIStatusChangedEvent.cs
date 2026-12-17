namespace VatanAI.Shared.Events.Integrations.AI2;

/// <summary>
/// Published when the status of the Business AI integration changes (active/inactive).
/// </summary>
public record BusinessAIStatusChangedEvent(int businessId, bool IsActive);
