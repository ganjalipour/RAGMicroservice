using Microsoft.AspNetCore.DataProtection;
namespace VatanAI.Integration.Bale.Common.App;

/// <summary>
/// A DataProtector for using in Bale integration
/// </summary>
[AutoRegister(Lifetime = ServiceLifetime.Singleton)]
public class BaleDataProtector
{
    private IDataProtector DataProtector { get; }

    public BaleDataProtector(IDataProtectionProvider provider)
    {
        DataProtector = provider.CreateProtector(purpose: "BusinessBotToken");
    }

    public string GetBusinessEncryptedSecretToken(int businessId, string BusinessBotToken)
    {
        var secretToken = $"{businessId}@{BusinessBotToken}";
        return DataProtector.Protect(secretToken);
    }

    public (int businessId, string BusinessBotToken) DecryptBusinessSecretToken(string encryptedSecretToken)
    {
        var secretToken = DataProtector.Unprotect(encryptedSecretToken);
        var parts = secretToken.Split('@');
        var businessId = int.Parse(parts[0]);
        var botToken = parts[1];
        return (businessId, botToken);
    }

}
