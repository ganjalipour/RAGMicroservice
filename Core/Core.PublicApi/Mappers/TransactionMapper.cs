namespace VatanAI.Core.PublicApi.Mappers;

internal class TransactionMapper : Profile
{
    public TransactionMapper()
    {
        CreateMap<WalletTransaction, TransactionDto>();
    }
}
