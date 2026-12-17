namespace VatanAI.Core.PublicApi.Mappers;

internal class OnlinePaymentMapper : Profile
{
    public OnlinePaymentMapper()
    {
        CreateMap<Payment, OnlinePaymentDto>();
        //.ForMember(model => model.BusinessName, opt => opt.MapFrom(x => x.bu))
        //.ForMember(model => model.CryptoPayment, opt => opt.MapFrom(x => x is OnlinePayment ? x : null));
    }
}
