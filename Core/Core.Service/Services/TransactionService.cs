namespace VatanAI.Core.Service.Services;

[AutoRegister]
public class TransactionService : CoreServiceBase<WalletTransaction>
{
    public TransactionService(IServiceProvider serviceProvider) : base(serviceProvider)
    {
    }
}