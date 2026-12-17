namespace VatanAI.Core.Service.Models;

public class OperationCostUpdateModel
{
    public int Id { get; set; }

    [MaxLength(120)]
    public string Name { get; set; }

    [MaxLength(300)]
    public string Description { get; set; }

    [MaxLength(30)]
    public string Tag { get; set; }

    public decimal TokenUsage { get; set; }
}

