using Google.Protobuf.WellKnownTypes;
using VatanAI.Core.Service.Services;
using VatanAI.Shared.Grpc.Core.Subscription;
namespace VatanAI.Core.InternalApi.Endpoints;

public class SubscriptionGrpcEndpoint(SubscriptionService subscriptionService) :
    SubscriptionGrpcService.SubscriptionGrpcServiceBase
{
    public override async Task<GetSubscriptionResponse> GetSubscription(
        GetSubscriptionRequest request,
        ServerCallContext context)
    {
        var subscription =
            await subscriptionService.GetSubscriptionAsync(request.BusinessId);

        if (subscription is null)
        {
            throw new RpcException(
                new Status(StatusCode.NotFound, "Subscription not found"));
        }

        return new GetSubscriptionResponse
        {
            BusinessId = subscription.BusinessId,
            SubscriptionId = subscription.Id,
            PlanKey = (int)subscription.PlanKey,

            CreatedAt = Timestamp.FromDateTime(
                subscription.CreatedAt.ToUniversalTime()),

            EndDate = subscription.EndAt == null ? null : Timestamp.FromDateTime(subscription.EndAt!.Value.ToUniversalTime()), //TODO: EndAt maybe null! 

            Tokens = (double)subscription.Tokens,
            UsedTokens = (double)subscription.UsedTokens,
            RemainedTokens = (double)subscription.RemainedTokens,
            RemainedPercentage = (double)subscription.RemainedPercentage,
            IsExpired = subscription.IsExpired()
        };
    }


}
