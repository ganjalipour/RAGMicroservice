namespace VatanAI.Core.PublicApi.Mappers;

public class BusinessMemberProfile : Profile
{
    public BusinessMemberProfile()
    {
        CreateMap<BusinessMember, BusinessMemberDto>();
    }
}

