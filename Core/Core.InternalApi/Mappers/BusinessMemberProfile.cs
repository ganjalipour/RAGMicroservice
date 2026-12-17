using VatanAI.Core.Entity.Entities;
using VatanAI.Shared.Grpc.Core.Common.Messages;
namespace VatanAI.Core.InternalApi.Mappers;

public class BusinessMemberProfile : Profile
{
    public BusinessMemberProfile()
    {
        CreateMap<BusinessMember, BusinessMemberMessage>();
    }
}

