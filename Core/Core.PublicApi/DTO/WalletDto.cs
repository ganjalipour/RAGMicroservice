namespace VatanAI.Core.PublicApi.Dto;

public class WalletDto
{
    public int? BusinessId { get; set; }
    public int? UserId { get; set; }
    public long Balance { get; set; }
    public long Blocked { get; set; }
    //public long AvailableBalane { get; set; }

}
