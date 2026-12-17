using File = System.IO.File;
namespace VatanAI.Core.Common.Network.Dns;

public class LocalhostDnsClient : IDnsClient
{
    public async Task CreateSubdomain(string subdomain)
    {
        string hostsFilePath = Environment.GetEnvironmentVariable("SystemRoot") + "\\system32\\drivers\\etc\\hosts";
        string recordName = $"{subdomain}.localhost";
        string ipAddress = "127.0.0.1";

        await File.AppendAllLinesAsync(hostsFilePath, [$"{ipAddress} {recordName}"]);
    }
}
