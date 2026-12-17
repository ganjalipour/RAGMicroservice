using MassTransit;
using VatanAI.Integration.AI2.Entity.Entities;
using VatanAI.Integration.AI2.Service.Common;
using VatanAI.Integration.AI2.Service.Utils;
namespace VatanAI.Integration.AI2.Worker.EventConsumers.Business;

public class BusinessContactsUpdatedEventConsumer : IConsumer<BusinessContactsUpdatedEvent>
{
    private readonly DocumentService _documentService;
    public BusinessContactsUpdatedEventConsumer(DocumentService documentService)
    {
        _documentService = documentService;
    }
    public async Task Consume(ConsumeContext<BusinessContactsUpdatedEvent> context)
    {

        var message = context.Message;

        var doc = DocGenerator.BusinessContactsUpdatedGenerateDoc(message.MobileNumber,
            message.PrimaryPhone,
            message.SecondaryPhone,
            message.Email,
            message.Website);
        try
        {
            await _documentService.UpdateVectorDBAsync(doc, SourceID.BusinessContacts, context.Message.BusinessId);
        }
        catch (SubscriptionExpiredException ex)
        {
        }

    }
}
