using MassTransit;
using VatanAI.Integration.AI2.Entity.Entities;
using VatanAI.Integration.AI2.Service.Common;
using VatanAI.Integration.AI2.Service.Utils;
namespace VatanAI.Integration.AI2.Worker.EventConsumers.Business;

public class BusinessSocialNetworksUpdatedEventConsumer : IConsumer<BusinessSocialNetworksUpdatedEvent>
{
    private readonly DocumentService _documentService;
    public BusinessSocialNetworksUpdatedEventConsumer(DocumentService documentService)
    {
        _documentService = documentService;
    }
    public async Task Consume(ConsumeContext<BusinessSocialNetworksUpdatedEvent> context)
    {
        try
        {

            var message = context.Message;

            var doc = DocGenerator.BusinessSocialNetworksUpdatedGenerateDoc(new Service.Models.SocialNetworksModel
            {
                BaleChannel = message.BaleChannel,
                BaleSupport = message.BaleSupport,
                TelegramChannel = message.TelegramChannel,
                TelegramSupport = message.TelegramSupport,
                YouTube = message.YouTube,
                X = message.X,
                WhatsAppChannel = message.WhatsAppChannel,
                WhatsAppSupport = message.WhatsAppSupport,
                Instagram = message.Instagram,
                LinkedIn = message.LinkedIn,
            });

            await _documentService.UpdateVectorDBAsync(doc, SourceID.BusinessSocialNetworks, context.Message.BusinessId);

        }
        catch (SubscriptionExpiredException ex)
        {
            
        }
    }


}
