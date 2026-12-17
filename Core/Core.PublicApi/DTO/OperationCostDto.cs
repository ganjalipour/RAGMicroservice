using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;

namespace VatanAI.Core.PublicApi.Dto;

public class OperationCostDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Tag { get; set; }
    public string Description { get; set; }
    public OperationType Type { get; set; }
    public IntegrationKey? IntegrationKey { get; set; }
    public decimal TokenUsage { get; set; }
}
