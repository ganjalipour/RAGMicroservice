using NetTopologySuite.Geometries;
using VatanAI.Core.Service.Models;

namespace VatanAI.Core.Service.Services;

[AutoRegister]
public class BusinessService(IServiceProvider serviceProvider) : CoreServiceBase<Business>(serviceProvider)
{
    public async Task SetupBusinessAsync(int businessId, BusinessSetupModel model)
    {
        var business = await DbContext.Businesses.SingleAsync(x => x.Id == businessId);
        Mapper.Map(model, business);
        await DbContext.SaveChangesAsync();

        // Publish event
        var message = Mapper.Map<BusinessSetupCompletedEvent>(business);
        await PublishEndpoint.Publish(message);
    }


    public async Task UpdateBasicInfoAsync(int businessId, BusinessBasicInfoUpdateModel model)
    {
        var business = await DbContext.Businesses.SingleAsync(x => x.Id == businessId);
        Mapper.Map(model, business);
        await DbContext.SaveChangesAsync();

        // Publish event
        var message = Mapper.Map<BusinessBasicInfoUpdatedEvent>(business);
        await PublishEndpoint.Publish(message);
    }

    public async Task UpdateLocationAsync(int businessId, BusinessLocationUpdateModel model)
    {
        var business = await DbContext.Businesses.SingleAsync(x => x.Id == businessId);
        Mapper.Map(model, business.Location);
        await DbContext.SaveChangesAsync();

        // Publish event
        //var message = Mapper.Map(business.Location, new BusinessLocationUpdatedEvent(businessId));
        var message = new BusinessLocationUpdatedEvent() { Address = business.Location.Address!, Id = businessId };
        await PublishEndpoint.Publish(message);
    }


    public async Task UpdateWebPageAsync(int businessId, BusinessProfileUpdateModel model)
    {
        var business = await DbContext.Businesses.SingleAsync(x => x.Id == businessId);
        //Mapper.Map(model, business.BusinessWebSite);
        await DbContext.SaveChangesAsync();
    }

    public async Task UpdateBusinessByAdminAsync(BusinessUpdateModelForAdmin model)
    {
        var business = await DbContext.Businesses.SingleAsync(x => x.Id == model.Id);
        Mapper.Map(model, business);
        await DbContext.SaveChangesAsync();

        // Publish event
        var message = Mapper.Map<BusinessBasicInfoUpdatedEvent>(business);
        await PublishEndpoint.Publish(message);
    }

    public async Task UpdateLocationCoordinatesAsync(int businessId, double longitude, double latitude)
    {
        var business = await DbContext.Businesses.SingleAsync(x => x.Id == businessId);
        business.Location.Coordinates = new Point(longitude, latitude);
        await DbContext.SaveChangesAsync();

        // Publish event
        var message = new BusinessLocationCoordinatesUpdatedEvent(businessId, longitude, latitude);
        await PublishEndpoint.Publish(message);
    }

    public async Task UpdateSocialNetworksAsync(int businessId, BusinessSocialNetworksUpdateModel model)
    {
        var business = await DbContext.Businesses.SingleAsync(x => x.Id == businessId);
        Mapper.Map(model, business.SocialNetworks);
        await DbContext.SaveChangesAsync();

        // Publish event
        var message = new BusinessSocialNetworksUpdatedEvent(businessId);
        Mapper.Map(business.SocialNetworks, message);
        await PublishEndpoint.Publish(message);
    }

    public async Task UpdateContactsAsync(int businessId, BusinessContactsUpdateModel model)
    {
        var business = await DbContext.Businesses.SingleAsync(x => x.Id == businessId);
        Mapper.Map(model, business.Contacts);
        await DbContext.SaveChangesAsync();

        // Publish event
        var message = new BusinessContactsUpdatedEvent(businessId);
        Mapper.Map(business.Contacts, message);
        await PublishEndpoint.Publish(message);
    }
}
