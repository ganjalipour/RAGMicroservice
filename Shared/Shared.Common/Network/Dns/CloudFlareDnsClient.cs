using VatanAI.Core.Common.Network.Http;

namespace VatanAI.Core.Common.Network.Dns;

public class CloudFlareDnsClient : IDnsClient
{
    public string Email { get; }
    public string ApiKey { get; }
    public string ZoneId { get; }
    readonly string basePath;


    public CloudFlareDnsClient(string email, string apiKey, string zoneId)
    {
        Email = email;
        ApiKey = apiKey;
        ZoneId = zoneId;

        basePath = $"https://api.cloudflare.com/client/v4/zones/{ZoneId}";
    }

    public async Task CreateSubdomain(string subdomain)
    {
        using (var http = new HttpClient())
        {
            http.DefaultRequestHeaders.Add("X-Auth-Email", Email);
            http.DefaultRequestHeaders.Add("X-Auth-Key", ApiKey);
            var result = await http.SendPostAsync<CloudFlareCreateDnsRecordResponse>($"{basePath}/dns_records", new
            {

                comment = "",

                // DNS record name(or @ for the zone apex) in Punycode.
                name = subdomain,

                proxied = true,

                // Time To Live (TTL) of the DNS record in seconds. Setting to 1 means 'automatic'.
                // Value must be between 60 and 86400, with the minimum
                ttl = 1,

                // Record type.
                type = "A"
            });
        }
    }
}


public class CloudFlareCreateDnsRecordResponse
{
    string Id { get; set; }
}