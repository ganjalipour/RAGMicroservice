namespace VatanAI.Core.Common.Network.Dns;

public interface IDnsClient
{
    Task CreateSubdomain(string subdomain);
}
