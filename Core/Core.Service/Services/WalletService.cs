namespace VatanAI.Core.Service.Services;

[AutoRegister]
public class WalletService : CoreServiceBase<Wallet>
{
    public WalletService(IServiceProvider serviceProvider) : base(serviceProvider)
    {
    }
}