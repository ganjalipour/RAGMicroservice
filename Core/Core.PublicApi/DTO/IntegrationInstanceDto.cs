using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;

namespace VatanAI.Core.PublicApi.Dto;

public class IntegrationInstanceDto
{
    public IntegrationKey IntegrationKey { get; set; }
    public bool Enabled { get; set; }
}