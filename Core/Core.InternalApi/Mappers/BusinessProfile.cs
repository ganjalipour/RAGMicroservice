using VatanAI.Core.Entity.Entities;
using VatanAI.Shared.Grpc.Core.Common.Messages;

namespace VatanAI.Core.InternalApi.Mappers;

public class BusinessProfile : Profile
{
    public BusinessProfile()
    {
        CreateMap<Business, BusinessMessage>();
        CreateMap<BusinessDataItem, BusinessDataItemMessage>();



        CreateMap<Business, BusinessMessage2>();
        CreateMap<BusinessSocialNetworks, BusinessSocialNetworksMessage>();
        CreateMap<BusinessLocation, BusinessLocationMessage>()
            .ForMember(x => x.Longitude, o => o.MapFrom(y => y.Coordinates!.X))
            .ForMember(x => x.Latitude, o => o.MapFrom(y => y.Coordinates!.Y));

        CreateMap<BusinessSchedule, BusinessScheduleMessage>();
        CreateMap<BusinessContacts, BusinessContactsMessage>();
    }
}

