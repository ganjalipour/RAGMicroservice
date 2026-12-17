//using System.Security.Cryptography;
//namespace VatanAI.Common.ObjectStorage;

///// <summary>
///// Direct HTTP client for Cloudflare R2 that bypasses AWS SDK signature issues
///// </summary>
//[Obsolete("Use ObjectStorageService and R2 services")]
//public class R2DirectClient
//{
//    private readonly HttpClient httpClient;
//    private readonly string accessKey;
//    private readonly string secretKey;
//    private readonly string endpoint;
//    private readonly string bucketName;

//    public R2DirectClient(string endpoint, string accessKey, string secretKey, string bucketName)
//    {
//        this.httpClient = new HttpClient();
//        this.accessKey = accessKey;
//        this.secretKey = secretKey;
//        this.endpoint = endpoint.TrimEnd('/');
//        this.bucketName = bucketName;
//    }

//    public async Task<string> UploadFileAsync(Stream fileStream, string key, string contentType = "application/octet-stream")
//    {
//        var url = $"{endpoint}/{bucketName}/{key}";
//        var dateTime = DateTime.UtcNow;
//        var dateStamp = dateTime.ToString("yyyyMMdd");
//        var amzDate = dateTime.ToString("yyyyMMddTHHmmssZ");

//        // Read stream content
//        fileStream.Position = 0;
//        var content = new byte[fileStream.Length];
//        await fileStream.ReadAsync(content, 0, content.Length);

//        var payload = Convert.ToHexString(SHA256.HashData(content)).ToLowerInvariant();
//        var region = "auto";

//        // Create canonical request
//        var canonicalUri = $"/{bucketName}/{key}";
//        var canonicalQueryString = "";
//        var canonicalHeaders = $"host:{GetHostFromUrl(url)}\nx-amz-content-sha256:{payload}\nx-amz-date:{amzDate}\n";
//        var signedHeaders = "host;x-amz-content-sha256;x-amz-date";

//        var canonicalRequest = $"PUT\n{canonicalUri}\n{canonicalQueryString}\n{canonicalHeaders}\n{signedHeaders}\n{payload}";

//        // Create string to sign
//        var algorithm = "AWS4-HMAC-SHA256";
//        var credentialScope = $"{dateStamp}/{region}/s3/aws4_request";
//        var stringToSign = $"{algorithm}\n{amzDate}\n{credentialScope}\n{Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(canonicalRequest))).ToLowerInvariant()}";

//        // Calculate signature
//        var signingKey = GetSignatureKey(secretKey, dateStamp, region, "s3");
//        var signature = Convert.ToHexString(HMACSHA256.HashData(signingKey, Encoding.UTF8.GetBytes(stringToSign))).ToLowerInvariant();

//        // Create authorization header
//        var authorization = $"{algorithm} Credential={accessKey}/{credentialScope}, SignedHeaders={signedHeaders}, Signature={signature}";

//        // Make request
//        using var request = new HttpRequestMessage(HttpMethod.Put, url);
//        request.Content = new ByteArrayContent(content);
//        request.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(contentType);

//        request.Headers.TryAddWithoutValidation("Authorization", authorization);
//        request.Headers.TryAddWithoutValidation("x-amz-date", amzDate);
//        request.Headers.TryAddWithoutValidation("x-amz-content-sha256", payload);

//        var response = await httpClient.SendAsync(request);

//        if (!response.IsSuccessStatusCode)
//        {
//            var errorContent = await response.Content.ReadAsStringAsync();
//            throw new InvalidOperationException($"R2 upload failed: {response.StatusCode} - {errorContent}");
//        }

//        return $"{endpoint}/{bucketName}/{key}";
//    }

//    private string GetHostFromUrl(string url)
//    {
//        var uri = new Uri(url);
//        return uri.Host;
//    }

//    private byte[] GetSignatureKey(string key, string dateStamp, string regionName, string serviceName)
//    {
//        var kDate = HMACSHA256.HashData(Encoding.UTF8.GetBytes($"AWS4{key}"), Encoding.UTF8.GetBytes(dateStamp));
//        var kRegion = HMACSHA256.HashData(kDate, Encoding.UTF8.GetBytes(regionName));
//        var kService = HMACSHA256.HashData(kRegion, Encoding.UTF8.GetBytes(serviceName));
//        var kSigning = HMACSHA256.HashData(kService, Encoding.UTF8.GetBytes("aws4_request"));
//        return kSigning;
//    }

//    public void Dispose()
//    {
//        httpClient?.Dispose();
//    }
//}
