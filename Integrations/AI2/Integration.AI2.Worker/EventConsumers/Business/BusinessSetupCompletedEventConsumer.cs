using MassTransit;
using VatanAI.Integration.AI2.Entity.Entities;
using VatanAI.Integration.AI2.Service.Common;
using VatanAI.Integration.AI2.Service.Utils;
namespace VatanAI.Integration.AI2.Worker.EventConsumers.Business;

public class BusinessSetupCompletedEventConsumer : IConsumer<BusinessSetupCompletedEvent>
{
    private readonly DocumentService _documentService;
    public BusinessSetupCompletedEventConsumer(DocumentService documentService)
    {
        _documentService = documentService;
    }

    public async Task Consume(ConsumeContext<BusinessSetupCompletedEvent> context)
    {

        var message = context.Message;

        var doc = DocGenerator.BusinessSetupCompletedGenerateDoc(message.Name, message.Headline);
        try
        {
            await _documentService.InsertContentToVectorDBAsync(doc, SourceID.BusinessBasicInfo, context.Message.Id);
        }
        catch (SubscriptionExpiredException ex)
        {
        }


    }
}
