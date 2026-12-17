namespace VatanAI.Core.PublicApi.Mappers;

internal class WalletMapper : Profile
{
    public WalletMapper()
    {
        CreateMap<Wallet, WalletDto>();
    }
}
