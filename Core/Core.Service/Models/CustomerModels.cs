using VatanAI.Shared.Common.VatanAIApplication.Enums;

namespace VatanAI.Core.Service.Models;

public class CustomerCreateModel
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public DateTime? Birthday { get; set; }
    public Sexuality? Sexuality { get; set; }
}

public class CustomerUpdateModel
{
    public int Id { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public DateTime? Birthday { get; set; }
    public Sexuality? Sexuality { get; set; }
}
