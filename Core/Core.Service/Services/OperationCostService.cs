namespace VatanAI.Core.Service.Services;

[AutoRegister]
public class OperationCostService : CoreServiceBase<OperationCost>
{
    public OperationCostService(IServiceProvider serviceProvider) : base(serviceProvider)
    {
    }
}