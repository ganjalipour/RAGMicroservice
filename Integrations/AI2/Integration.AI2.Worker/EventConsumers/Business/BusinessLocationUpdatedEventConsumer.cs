using MassTransit;
using VatanAI.Integration.AI2.Entity.Entities;
using VatanAI.Integration.AI2.Service.Common;
using VatanAI.Integration.AI2.Service.Utils;
namespace VatanAI.Integration.AI2.Worker.EventConsumers.Business;

public class BusinessLocationUpdatedEventConsumer : IConsumer<BusinessLocationUpdatedEvent>
{
    private readonly DocumentService _documentService;
    public BusinessLocationUpdatedEventConsumer(DocumentService documentService)
    {
        _documentService = documentService;
    }
    public async Task Consume(ConsumeContext<BusinessLocationUpdatedEvent> context)
    {
        try
        {
            var message = context.Message;

            string doc = DocGenerator.BusinessLocationUpdatedGenerateDoc(message.Address);

            await _documentService.UpdateVectorDBAsync(doc, SourceID.BusinessLocation, context.Message.Id);
        }
        catch (SubscriptionExpiredException ex)
        {
        }
    }


}
