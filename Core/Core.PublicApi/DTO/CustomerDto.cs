using VatanAI.Shared.Common.VatanAIApplication.Enums;

namespace VatanAI.Core.PublicApi.Dto;

public class CustomerDto
{
    public int BusinessId { get; set; }
    public int? UserId { get; set; }
    public DateTime CreateDate { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public DateTime? Birthday { get; set; }
    public Sexuality? Sexuality { get; set; }
}
