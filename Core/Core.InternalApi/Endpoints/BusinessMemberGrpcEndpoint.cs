using VatanAI.Core.Service.Services;
using VatanAI.Shared.Grpc.Core;
using VatanAI.Shared.Grpc.Core.Common.Messages;
namespace VatanAI.Core.InternalApi.Endpoints;

public class BusinessMemberGrpcEndpoint(BusinessMemberService businessMemberService, IMapper mapper) : BusinessMemberGrpcService.BusinessMemberGrpcServiceBase
{
    public override async Task<BusinessMemberMessage> FindBusinessMember(FindBusinessMemberRequest request, ServerCallContext context)
    {
        return await businessMemberService.SingleOrDefaultAsync<BusinessMemberMessage>(x => x.Id == request.Id);
    }

    public async override Task<FindBusinessMemberByMobileResponse> FindBusinessMemberByMobile(FindBusinessMemberByMobileRequest request, ServerCallContext context)
    {
        var result = await businessMemberService.SingleOrDefaultAsync<BusinessMemberMessage>(x => x.User.MobileNumber == request.MobileNumber);
        return new()
        {
            BusinessMember = result,
        };
    }
}
