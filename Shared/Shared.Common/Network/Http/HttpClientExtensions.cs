using System.Net.Http.Json;
using System.Text.Json;
namespace VatanAI.Core.Common.Network.Http;

public static class HttpClientExtensions
{
    public static async Task<TResponse> SendGetAsync<TResponse>(this HttpClient client, string? requestUri)
    {
        var response = await client.GetAsync(requestUri);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsJsonAsync<TResponse>();
    }

    public static async Task<TResponse> SendPostAsync<TResponse>(this HttpClient client, string? requestUri, object body, JsonSerializerOptions? jsonSerializerOptions = null)
    {
        var response = await client.PostAsJsonAsync(requestUri, body, jsonSerializerOptions);
        var respString = await response.Content.ReadAsStringAsync();
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsJsonAsync<TResponse>();
    }

    public static async Task<TResponse> SendPutAsync<TResponse>(this HttpClient client, string? requestUri, object body)
    {
        var response = await client.PutAsJsonAsync(requestUri, body);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsJsonAsync<TResponse>();
    }

    public static async Task<TResponse> SendDeleteAsync<TResponse>(this HttpClient client, string? requestUri)
    {
        var response = await client.DeleteAsync(requestUri);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsJsonAsync<TResponse>();
    }
}
