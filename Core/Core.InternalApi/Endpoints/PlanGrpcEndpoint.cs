using VatanAI.Core.Service.Services;
using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;
using VatanAI.Shared.Grpc.Core.Plan;
namespace VatanAI.Core.InternalApi.Endpoints;

public class PlanGrpcEndpoint(PlanService planService) : PlanGrpcService.PlanGrpcServiceBase
{
    public override async Task<GetPlanResponse> GetPlan(GetPlanRequest request, ServerCallContext context)
    {
        var key = (PlanKey)request.PlanKey;
        var plan = await planService.DbSet.SingleAsync(x => x.Key == key);

        return new()
        {
            Name = plan.Name,
            PlanKey = request.PlanKey,
            Price = plan.Price,
        };
    }
}
