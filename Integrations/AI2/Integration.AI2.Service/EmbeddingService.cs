using MassTransit;
using OpenAI.Embeddings;
using System.Text.Json;
using VatanAI.Integration.AI2.Service.Common;
using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;
using VatanAI.Shared.Events.Core;
using VatanAI.Shared.Grpc.Core.Subscription;
namespace VatanAI.Integration.AI2.Service;

[AutoRegister]
public class EmbeddingService
{
    private readonly EmbeddingClient _client;
    protected IPublishEndpoint PublishEndpoint => serviceProvider.GetService<IPublishEndpoint>();
    private readonly IServiceProvider serviceProvider;
    private readonly SubscriptionGrpcService.SubscriptionGrpcServiceClient _subscriptionServiceClient;

    public EmbeddingService(IConfiguration config, IServiceProvider serviceProvider,
        SubscriptionGrpcService.SubscriptionGrpcServiceClient subscriptionServiceClient)
    {
        this.serviceProvider = serviceProvider;
        var apiKey = config["OpenAI:ApiKey"];

        _client = new EmbeddingClient(
            "text-embedding-3-small",
            apiKey
        );
        _subscriptionServiceClient = subscriptionServiceClient;

        //var apiKeyArvan = config["ArvanCloud:ApiKey"];
        //var endpointArvan = config["ArvanCloud:EndpointEmbedding"];
        //_client = new EmbeddingClient(
        //    model: "Bge-m3",
        //    credential: new System.ClientModel.ApiKeyCredential(apiKeyArvan),
        //    options: new OpenAI.OpenAIClientOptions
        //    {
        //        Endpoint = new Uri(endpointArvan),

        //    }
        //);


    }

    public async Task<float[]> GenerateAsync(string text, int businessId)
    {
        var subcriptionRow = await _subscriptionServiceClient.GetSubscriptionAsync(new()
        {
            BusinessId = businessId
        });
        if (subcriptionRow != null && subcriptionRow.IsExpired)
        {
            throw new SubscriptionExpiredException("SUBSCRIPTION_EXPIRED", 1);
        }

        var response = await _client.GenerateEmbeddingAsync(text);

        var raw = response.GetRawResponse();

        using var reader = new StreamReader(raw.ContentStream);
        var json = await reader.ReadToEndAsync();

        var doc = JsonDocument.Parse(json);

        var promptTokens = doc.RootElement
            .GetProperty("usage")
            .GetProperty("prompt_tokens")
            .GetInt32();

        var totalTokens = doc.RootElement
            .GetProperty("usage")
            .GetProperty("total_tokens")
            .GetInt32();
        var message1 = new OperationCompletedEvent()
        {
            BusinessId = businessId,
            OperationType = OperationType.AI_TokenUsage_Embedding_OpenAI_Small,
            Quantity = totalTokens
        };

        await PublishEndpoint.Publish(message1);

        return response.Value.ToFloats().ToArray();
    }
}
