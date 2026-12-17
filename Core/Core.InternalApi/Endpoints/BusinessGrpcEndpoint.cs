using Google.Protobuf.WellKnownTypes;
using VatanAI.Core.Common.ObjectMapping;
using VatanAI.Core.Entity.Entities;
using VatanAI.Core.Service.Services;
using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;
using VatanAI.Shared.Grpc.Core;
using VatanAI.Shared.Grpc.Core.Common.Messages;
namespace VatanAI.Core.InternalApi.Endpoints;

public class BusinessGrpcEndpoint(BusinessService businessService, IMapper mapper, CoreDbContext db) : BusinessGrpcService.BusinessGrpcServiceBase
{
    //public override async Task<GetBusinessResponse> GetBusiness(GetBusinessRequest request, ServerCallContext context)
    //{
    //    return await businessService.SingleAsync<GetBusinessResponse>(x => x.Id == request.BusinessId);
    //}

    public override async Task<BusinessMessage> GetBusiness(GetBusinessRequest request, ServerCallContext context)
    {
        return await businessService.SingleAsync<BusinessMessage>(x => x.Id == request.BusinessId);
    }

    public override async Task<BusinessMessage2> GetBusinessWithAllDataItems(GetBusinessRequest request, ServerCallContext context)
    {
        var business = await db.Businesses
            .Include(x => x.BusinessDataItems)
            .Include(x => x.Subscription)
            .SingleAsync(x => x.Id == request.BusinessId);

        try
        {
            return mapper.Map<BusinessMessage2>(business);
        }
        catch (Exception e)
        {
            throw;
        }

    }

    public override async Task<GetBusinessWithDataItemsResponse> GetBusinessWithDataItems(GetBusinessRequest request, ServerCallContext context)
    {
        try
        {
            var biz = await businessService.SingleAsync(
                                  i => i.Id == request.BusinessId,
                                  x => x.Include(x => x.BusinessDataItems));

            var response = new GetBusinessWithDataItemsResponse
            {
                Business = new BusinessMessage()
                {
                    Id = biz.Id,
                    Headline = biz.Headline,
                    Name = biz.Name,
                    Address = biz.Location.Address,
                    BaleChannel = biz.SocialNetworks.BaleChannel,
                    BaleSupport = biz.SocialNetworks.BaleSupport,
                    TelegramChannel = biz.SocialNetworks.TelegramChannel,
                    TelegramSupport = biz.SocialNetworks.TelegramSupport,
                    Instagram = biz.SocialNetworks.Instagram,
                    X = biz.SocialNetworks.X,
                    YouTube = biz.SocialNetworks.YouTube,
                    LinkedIn = biz.SocialNetworks.LinkedIn,
                    WhatsAppChannel = biz.SocialNetworks.WhatsAppChannel,
                    WhatsAppSupport = biz.SocialNetworks.WhatsAppSupport,
                    PrimaryPhone = biz.Contacts.PrimaryPhone,
                    MobileNumber = biz.Contacts.MobileNumber,
                    Website = biz.Contacts.Website,
                    Email = biz.Contacts.Email,
                    SecondaryPhone = biz.Contacts.SecondaryPhone,
                    //BusinessLocation = new Location() { Latitude = biz.Location.Coordinates!.X, Longitude = biz.Location.Coordinates!.Y },
                }
            };
            if (biz.Location.Coordinates != null) response.Business.BusinessLocation = new Location() { Latitude = biz.Location.Coordinates!.X, Longitude = biz.Location.Coordinates!.Y };
            var mapresult = mapper.MapCollection<BusinessDataItem, BusinessDataItemMessage>(biz.BusinessDataItems);

            response.BusinessDataItems.AddRange(mapresult
                );
            return response;
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public override async Task<Empty> UpdateLocationCoordinates(UpdateLocationCoordinatesRequest request, ServerCallContext context)
    {
        await businessService.UpdateLocationCoordinatesAsync(request.BusinessId, request.Longitude, request.Latitude);
        return new Empty();
    }
}
