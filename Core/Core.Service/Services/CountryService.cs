namespace VatanAI.Core.Service.Services;

[AutoRegister]
public class CountryService(IServiceProvider serviceProvider) : CoreServiceBase<Country>(serviceProvider)
{

}