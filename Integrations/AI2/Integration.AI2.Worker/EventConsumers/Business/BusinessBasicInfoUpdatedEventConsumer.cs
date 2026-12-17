using MassTransit;
using VatanAI.Integration.AI2.Entity.Entities;
using VatanAI.Integration.AI2.Service.Common;
using VatanAI.Integration.AI2.Service.Utils;
namespace VatanAI.Integration.AI2.Worker.EventConsumers.Business;

public class BusinessBasicInfoUpdatedEventConsumer : IConsumer<BusinessBasicInfoUpdatedEvent>
{
    private readonly DocumentService _documentService;
    public BusinessBasicInfoUpdatedEventConsumer(DocumentService documentService)
    {
        _documentService = documentService;
    }
    public async Task Consume(ConsumeContext<BusinessBasicInfoUpdatedEvent> context)
    {

        var message = context.Message;

        string doc = DocGenerator.BusinessSetupCompletedGenerateDoc(message.Name, message.Headline);
        try
        {
            await _documentService.UpdateVectorDBAsync(doc, SourceID.BusinessBasicInfo, context.Message.Id);
        }
        catch (SubscriptionExpiredException ex)
        {
        }

    }
}
