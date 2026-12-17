using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;
namespace VatanAI.Core.Entity.Entities;

/// <summary>
/// Represents the cost of a specific operation in terms of tokens.
/// </summary>
public class OperationCost : AppEntity
{
    public string Name { get; set; }
    public string Description { get; set; }
    public string Tag { get; set; }

    /// <summary>
    /// Gets or sets the type of operation.
    /// </summary>
    public OperationType Type { get; set; }

    public IntegrationKey? IntegrationKey { get; set; }

    /// <summary>
    /// Gets or sets the total number of tokens consumed during the operation type.
    /// </summary>
    public decimal TokenUsage { get; set; }
}
