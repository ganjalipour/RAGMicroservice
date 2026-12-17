
using MassTransit;
using VatanAI.Integration.AI2.Entity.Entities;
using VatanAI.Integration.AI2.Service.Common;
using VatanAI.Integration.AI2.Service.Utils;
using VatanAI.Shared.Common.VatanAIApplication.Enums;
using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;
namespace VatanAI.Integration.AI2.Worker.EventConsumers.Business;

public class BusinessDocumentDeletedEventConsumer : IConsumer<BusinessDocumentDeletedEvent>
{
    private readonly DocumentService _documentService;
    public BusinessDocumentDeletedEventConsumer(DocumentService documentService)
    {
        _documentService = documentService;
    }
    public async Task Consume(ConsumeContext<BusinessDocumentDeletedEvent> context)
    {

        var message = context.Message;

        await _documentService.DeleteFileVectorDBAsync(message.ObjectKey, context.Message.BusinessId);

    }

}
