using MassTransit;
using VatanAI.Integration.AI2.Entity.Entities;
using VatanAI.Integration.AI2.Service.Common;
using VatanAI.Integration.AI2.Service.Utils;
using VatanAI.Shared.Common.VatanAIApplication.Enums;
using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;
namespace VatanAI.Integration.AI2.Worker.EventConsumers.Business;

public class BusinessDataItemUpdatedEventConsumer : IConsumer<BusinessDataItemUpdatedEvent>
{
    private readonly DocumentService _documentService;
    public BusinessDataItemUpdatedEventConsumer(DocumentService documentService)
    {
        _documentService = documentService;
    }
    public async Task Consume(ConsumeContext<BusinessDataItemUpdatedEvent> context)
    {
        try
        {
            var message = context.Message;
            if (string.IsNullOrWhiteSpace(message.Value)) return;
            string doc = string.Empty;
            var source = SourceID.AboutBusiness;

            switch (message.Type)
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
            doc = DocGenerator.BusinessDataItemUpdatedGenerateDoc(source, message.Value);
            await _documentService.UpdateVectorDBAsync(doc, source, context.Message.BusinessId);

        }
        catch (SubscriptionExpiredException ex)
        {
        }
    }


}



