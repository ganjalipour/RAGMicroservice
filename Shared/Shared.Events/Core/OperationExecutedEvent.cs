using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;

namespace VatanAI.Shared.Events.Core;

/// <summary>
/// Fires when a billable operation is completed.
/// </summary>
public class OperationCompletedEvent
{
    public int BusinessId { get; set; }
    public OperationType OperationType { get; set; }
    public decimal Quantity { get; set; }
}
