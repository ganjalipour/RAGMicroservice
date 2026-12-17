namespace VatanAI.Core.PublicApi.Mappers;

internal class InvoiceMapper : Profile
{
    public InvoiceMapper()
    {
        //profile.CreateMap<Entity.Entities.Income, InvoiceDto>()
        //    .BeforeMap((src, dest) => { src.Subscriptions.ForEach(s => s.Invoices = null!); }); // Prevent loops
        //.ForMember(model => model.PurchaseSubscription, opt => opt.MapFrom(x => x is PurchaseSubscriptionInvoice ? x : null));
        //profile.CreateMap<PurchaseSubscriptionInvoice, PurchaseSubscriptionInvoiceDto>();
    }
}
