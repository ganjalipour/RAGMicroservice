using Microsoft.AspNetCore.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace VatanAI.Core.Common.Network.Http;

public static class HttpContentExtensions
{
    public static async Task<TResponse> ReadAsJsonAsync<TResponse>(this HttpContent httpContent)
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
        return await httpContent.ReadFromJsonAsync<TResponse>(options);
    }

}
