namespace VatanAI.Core.Service.Mappers;

using VatanAI.Core.Entity.Entities;
using VatanAI.Core.Service.Models;
using VatanAI.Shared.Events.Core;

public class BusinessProfile : Profile
{
    public BusinessProfile()
    {
        // Model to Entity mappings

        CreateMap<BusinessSetupModel, Business>();
        //.AfterMap((source, destination) =>
        //{
        //    destination.BusinessDataItems.Single(x => x.Type == BusinessDataItemType.Description).Value = source.Description;
        //});

        CreateMap<BusinessBasicInfoUpdateModel, Business>();
        CreateMap<BusinessSocialNetworksUpdateModel, BusinessSocialNetworks>();
        CreateMap<BusinessContactsUpdateModel, BusinessContacts>();
        CreateMap<BusinessLocationUpdateModel, BusinessLocation>();
        CreateMap<BusinessWorkingHoursUpdateModel, Business>();
        CreateMap<BusinessUpdateModelForAdmin, Business>();

        // Entity to Event mappings
        CreateMap<Business, BusinessSetupCompletedEvent>();
        CreateMap<Business, BusinessBasicInfoUpdatedEvent>();
        CreateMap<BusinessLocation, BusinessLocationUpdatedEvent>();
        CreateMap<BusinessSocialNetworks, BusinessSocialNetworksUpdatedEvent>();
        CreateMap<BusinessContacts, BusinessContactsUpdatedEvent>();
    }
}

