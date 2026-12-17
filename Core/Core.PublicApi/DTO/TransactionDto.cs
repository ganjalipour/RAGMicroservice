namespace VatanAI.Core.PublicApi.Dto;

public class TransactionDto
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public long Amount { get; set; }
    public bool IsDebit { get; set; }
    public string Description { get; set; }
}


