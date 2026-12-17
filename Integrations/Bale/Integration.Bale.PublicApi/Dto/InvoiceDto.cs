using System.Text.Json.Serialization;
using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;
namespace Integration.Bale.PublicApi.Dto;

public class SendInvoiceDto
{
    public PlanKey PlanKey { get; set; }
}


public class SendInvoiceResultDto
{
    public string? Url { get; set; }
}

