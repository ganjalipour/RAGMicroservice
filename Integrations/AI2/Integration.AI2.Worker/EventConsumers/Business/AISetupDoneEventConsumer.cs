using MassTransit;
using VatanAI.Integration.AI2.Entity.Entities;
using VatanAI.Integration.AI2.Service.Common;
using VatanAI.Integration.AI2.Service.Utils;
using VatanAI.Integrations.AI2.Data;
using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;
using VatanAI.Shared.Events.Integrations.AI2;
using VatanAI.Shared.Grpc.Core;
namespace VatanAI.Integration.AI2.Worker.EventConsumers.Business;

public class AISetupDoneEventConsumer : IConsumer<AISetupDoneEvent>
{
    private readonly DocumentService _documentService;
    private readonly AI2DbContext _aI2DbContext;
    private readonly BusinessGrpcService.BusinessGrpcServiceClient _businessGrpcService;
    public AISetupDoneEventConsumer(DocumentService documentService, AI2DbContext aI2DbContext,
        BusinessGrpcService.BusinessGrpcServiceClient businessGrpcService)
    {
        _documentService = documentService;
        _aI2DbContext = aI2DbContext;
        _businessGrpcService = businessGrpcService;
    }

    public async Task Consume(ConsumeContext<AISetupDoneEvent> context)
    {

        var message = context.Message;

        try
        {
            if (_aI2DbContext.Documents.Any(x => x.BusinessId == message.businessId)) return;

            var bizRow = await _businessGrpcService.GetBusinessWithDataItemsAsync(new GetBusinessRequest { BusinessId = message.businessId });
            if (bizRow != null)
            {
                foreach (var item in bizRow.BusinessDataItems)
                {
                    string doc = string.Empty;
                    var source = SourceID.AboutBusiness;

                    switch ((BusinessDataItemType)item.Type)
                    {
                        case BusinessDataItemType.About:
                            source = SourceID.AboutBusiness;
                            break;
                        case BusinessDataItemType.Products:
                            source = SourceID.Products;
                            break;
                        case BusinessDataItemType.Services:
                            source = SourceID.Services;
                            break;
                        case BusinessDataItemType.TermsAndConditions:
                            source = SourceID.TermsAndConditions;
                            break;
                        case BusinessDataItemType.PrivacyPolicy:
                            source = SourceID.PrivacyPolicy;
                            break;
                        case BusinessDataItemType.DeliveryPolicy:
                            source = SourceID.DeliveryPolicy;
                            break;
                        case BusinessDataItemType.CancellationPolicy:
                            source = SourceID.CancellationPolicy;
                            break;
                        default:
                            break;
                    }
                    var docBusinessDataItem = DocGenerator.BusinessDataItemUpdatedGenerateDoc(source, item.Value);
                    await _documentService.UpdateVectorDBAsync(docBusinessDataItem, source, message.businessId, saveChange: false);
                }


                var docBusinessLocation = DocGenerator.BusinessLocationUpdatedGenerateDoc(bizRow.Business.Address);
                await _documentService.UpdateVectorDBAsync(docBusinessLocation, SourceID.BusinessLocation, message.businessId, saveChange: false);

                if (bizRow.Business.BusinessLocation != null)
                {
                    var docBusinessLocationCoordinates = DocGenerator.BusinessLocationCoordinatesUpdatedGenerateDoc(bizRow.Business.BusinessLocation.Latitude, bizRow.Business.BusinessLocation.Longitude);
                    await _documentService.UpdateVectorDBAsync(docBusinessLocationCoordinates, SourceID.BusinessLocationCoordinates, message.businessId);
                }

                var docBusinessSocialNetworks = DocGenerator.BusinessSocialNetworksUpdatedGenerateDoc(
                    new Service.Models.SocialNetworksModel()
                    {
                        BaleChannel = bizRow.Business.BaleChannel,
                        BaleSupport = bizRow.Business.BaleSupport,
                        Instagram = bizRow.Business.Instagram,
                        TelegramChannel = bizRow.Business.TelegramChannel,
                        TelegramSupport = bizRow.Business.TelegramSupport,
                        WhatsAppChannel = bizRow.Business.WhatsAppChannel,
                        WhatsAppSupport = bizRow.Business.WhatsAppSupport,
                        LinkedIn = bizRow.Business.LinkedIn,
                        X = bizRow.Business.X,
                        YouTube = bizRow.Business.YouTube,
                    });
                await _documentService.UpdateVectorDBAsync(docBusinessSocialNetworks, SourceID.BusinessSocialNetworks, message.businessId, saveChange: false);

                var docBusinessContacts = DocGenerator.BusinessContactsUpdatedGenerateDoc(bizRow.Business.MobileNumber,
                                                                                            bizRow.Business.PrimaryPhone,
                                                                                            bizRow.Business.SecondaryPhone,
                                                                                            bizRow.Business.Email,
                                                                                            bizRow.Business.Website);
                await _documentService.UpdateVectorDBAsync(docBusinessContacts, SourceID.BusinessContacts, message.businessId, saveChange: false);

                var docBusinessSetupCompleted = DocGenerator.BusinessSetupCompletedGenerateDoc(bizRow.Business.Name, bizRow.Business.Headline);
                await _documentService.UpdateVectorDBAsync(docBusinessSetupCompleted, SourceID.BusinessBasicInfo, message.businessId, saveChange: true);

            }


        }
        catch (SubscriptionExpiredException ex)
        {
        }


    }
}
