
namespace VatanAI.Core.Service.Services;

[AutoRegister]
public class PlanService : CoreServiceBase<Plan>
{
    public PlanService(IServiceProvider serviceProvider) : base(serviceProvider)
    {
    }
}