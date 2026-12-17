using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;
namespace VatanAI.Integration.Email.Services;

[AutoRegister]
public class EmailSetupService(VatanAI.Shared.Grpc.Core.IntegrationInstance.IntegrationInstanceClient integrationInstanceClient)
{
    public async Task SetupAsync(int businessId, SetupEmailIntegrationDto dto)
    {
        await integrationInstanceClient.CreateInstanceAsync(new()
        {
            BusinessId = businessId,
            IntegrationKey = (int)IntegrationKey.Email,
            Configuration = ""
        });
    }
}