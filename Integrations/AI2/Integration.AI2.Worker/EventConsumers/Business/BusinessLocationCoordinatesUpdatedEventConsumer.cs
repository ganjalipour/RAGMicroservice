using MassTransit;
using VatanAI.Integration.AI2.Entity.Entities;
using VatanAI.Integration.AI2.Service.Common;
using VatanAI.Integration.AI2.Service.Utils;
namespace VatanAI.Integration.AI2.Worker.EventConsumers.Business;

public class BusinessLocationCoordinatesUpdatedEventConsumer : IConsumer<BusinessLocationCoordinatesUpdatedEvent>
{
    private readonly DocumentService _documentService;
    public BusinessLocationCoordinatesUpdatedEventConsumer(DocumentService documentService)
    {
        _documentService = documentService;
    }
    public async Task Consume(ConsumeContext<BusinessLocationCoordinatesUpdatedEvent> context)
    {
        try
        {
            var message = context.Message;

            string doc = DocGenerator.BusinessLocationCoordinatesUpdatedGenerateDoc(message.Latitude, message.Longitude);
            await _documentService.UpdateVectorDBAsync(doc, SourceID.BusinessLocationCoordinates, context.Message.BusinessId);
        }
        catch (SubscriptionExpiredException ex)
        {
        }
    }


}
