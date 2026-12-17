using Integration.AI2.Service.Models;
using VatanAI.Shared.Grpc.Core;
namespace VatanAI.Integrations.AI2.InternalApi.GrpcServices;

/// <summary>
/// ConversationGrpcService
/// </summary>
/// 
// Do not process anything in this grpc service. put the logic inside business services.
// This GRPC service is only an endpoint for receving requests (It's like an MVC Controller)


public class ConversationGrpcService : Conversation.ConversationBase
{
    private readonly ConversationService _conversationService;
    private readonly CompletionService _openAIConversationService;
    private readonly BusinessGrpcService.BusinessGrpcServiceClient _businessGrpcService;

    public ConversationGrpcService(ConversationService conversationService, CompletionService openAIConversationService,
        BusinessGrpcService.BusinessGrpcServiceClient businessGrpcService)
    {
        _conversationService = conversationService;
        _openAIConversationService = openAIConversationService;
        _businessGrpcService = businessGrpcService;
    }

    public override async Task<AskResponse> AskMultiTool(AskRequestMultiTool request, ServerCallContext context)
    {
        try
        {
            var biz = await _businessGrpcService.GetBusinessAsync(new() { BusinessId = request.BusinessId });

            var result = await _openAIConversationService.AskAsync(new AskRequestModel()
            {
                Question = request.Question,
                ConversationKey = request.ConversationKey,
                BusinessId = request.BusinessId,
                BusinessHeadline = biz.Headline,
                BusinessName = biz.Name,
            });
            return new AskResponse() { Answer = result };
        }
        catch (Exception ex)
        {

            throw new RpcException(
            new Status(StatusCode.Internal, ex.Message),
            new Metadata
            {
                     { "error-code", ex.Message },
            });
        }
    }
    public override async Task Ask(AskRequest request, IServerStreamWriter<AskResponse> responseStream, ServerCallContext context)
    {

        await foreach (var chunk in _conversationService.AskStreamAsync(request.Prompt, request.BusinessId))
        {
            await responseStream.WriteAsync(
                new AskResponse
                {
                    Answer = chunk ?? ""
                });
        }
    }
}
