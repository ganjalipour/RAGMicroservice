using OpenAI;
using OpenAI.Files;
using OpenAI.Responses;
using System.ClientModel;
using VatanAI.Shared.Grpc.Core.Subscription;

namespace VatanAI.Integration.AI2.Service.DocumentParser;

[AutoRegister(Lifetime = ServiceLifetime.Scoped)]
public class AIModelBasedParser
{
    private readonly OpenAIClient _openAiClient;
    private readonly OpenAIFileClient _fileClient;
    private readonly IConfiguration _configuration;


    public AIModelBasedParser(
        SubscriptionGrpcService.SubscriptionGrpcServiceClient subscriptionServiceClient,
        IConfiguration configuration)
    {
        _configuration = configuration;

        var credential = new ApiKeyCredential(configuration["OpenAI:ApiKey"]!);

        _openAiClient = new OpenAIClient(credential);
        _fileClient = new OpenAIFileClient(credential);
    }

    public async Task<ParsedDocument> ParseAsync(
        Stream stream,
        string fileName,
        CancellationToken cancellationToken = default)
    {
        // 1- Upload file
        OpenAIFile uploadedFile = await _fileClient.UploadFileAsync(
            stream,
            fileName,
            FileUploadPurpose.UserData,
            cancellationToken);

        // 2- Responses API
        var responseClient = _openAiClient.GetResponsesClient();
        var prompt = DocGenerator.GetPrompt(fileName);
        var response = await responseClient.CreateResponseAsync(
            new CreateResponseOptions
            {
                Model = "gpt-4.1-mini",
                InputItems =
                {
                    ResponseItem.CreateUserMessageItem(
                    [
                        ResponseContentPart.CreateInputTextPart(prompt),

                        ResponseContentPart.CreateInputFilePart(uploadedFile.Id)
                    ])
                }
            },
            cancellationToken);

        string markdown = response.Value.GetOutputText();

        return new ParsedDocument
        {
            Sections =
            [
                new DocumentSection
                {
                    Title = "Document",
                    Text = markdown
                }
            ]
        };
    }
}