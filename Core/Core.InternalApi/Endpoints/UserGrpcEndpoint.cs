using VatanAI.Core.Service.Services;
using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;
using VatanAI.Shared.Grpc.Core;
namespace VatanAI.Core.InternalApi.Endpoints;

public class UserGrpcEndpoint(UserService userService, IMapper mapper) : UserGrpcService.UserGrpcServiceBase
{
    public async override Task<FindUserResponse> Find(FindRequest request, ServerCallContext context)
    {
        return await userService.FindAsync<FindUserResponse>(request.Id);
    }

    public async override Task<FindUserResponse> FindByMobileNumber(FindByMobileNumberRequest request, ServerCallContext context)
    {
        var user = await userService.FindByMobileNumberAsync(request.MobileNumber);
        return mapper.Map<FindUserResponse>(user);
    }
}
