using VatanAI.Core.Entity.Entities;
using VatanAI.Shared.Grpc.Core;
namespace VatanAI.Core.InternalApi.Mappers;

public class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<User, FindUserResponse>();
        //CreateMap<User, SignUpBusinessOwnerResponse>()
        //    .ForMember(x => x.BusinessId, o => o.MapFrom(y => y.Id)); // BUG
    }
}

