using Integration.AI2.Service.Models;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Quartz.Util;
using System.ComponentModel;


namespace VatanAI.Integration.AI2.Service;

/// <summary>
/// RAG agent with microsoft.agent frame work
/// </summary>
///
[AutoRegister]
public class ConversationService
{
    private readonly AIAgent _agent;
    private readonly RetrievalService _retrievalService;
    private readonly IChatClient _chatClient;
    private readonly AI2DbContext _aI2DbContext;
    private readonly CompletionService _openAIConversationService;

    public ConversationService(
     IConfiguration config,
     RetrievalService retrievalService, AI2DbContext aI2DbContext, CompletionService openAIConversationService)
    {
        _retrievalService = retrievalService;
        _aI2DbContext = aI2DbContext;
        _openAIConversationService = openAIConversationService;

        var apiKey = config["OpenAI:ApiKey"];
        _chatClient =
            new OpenAI.Chat.ChatClient("gpt-4o-mini", apiKey)
            .AsIChatClient();


        //var apiKey = config["ArvanCloud:ApiKey"];
        //var endpointArvan = config["ArvanCloud:EndpointModel"];
        //_chatClient =
        //    new ChatClient(
        //        //model: "GPT-OSS-20B-vce0h",
        //        //model: "Xerxes-1",
        //        model: "Qwen3.5-35B-A3B",
        //        credential: new ApiKeyCredential(apiKey),
        //        options: new OpenAIClientOptions
        //        {
        //            Endpoint = new Uri(endpointArvan)
        //        }
        //    )
        //    .AsIChatClient();

    }

    public async IAsyncEnumerable<string> AskStreamAsync(string question, int businessid)
    {


        var searchTool = AIFunctionFactory.Create(
            async ([Description("سوال کاربر برای جستجو")] string query) =>
            {
                var docs =
                    await _retrievalService.SemanticSearchAsync(
                        query,
                        businessid);

                return string.Join(
                    "\n",
                    docs.Select(x => x.Content));
            });


        var agent = _chatClient.AsAIAgent(
                      instructions: """
                        تو یک سیستم RAG فارسی هستی.
                        جواب کوتاه بده
                        قوانین:
                        - فقط از searchTool استفاده کن
                        - اطلاعات نساز
                        - اگر اطلاعات کافی نبود بگو:
                          اطلاعات کافی ندارم
                        """,
                      tools: [searchTool]);

        await foreach (var message in agent.RunStreamingAsync(question))
        {
            if (!string.IsNullOrWhiteSpace(message.Text))
            {
                yield return message.Text;
            }
        }


    }

    public async Task<SearchResponse<ConversationResultModel>> SearchAsync(SearchRequestModel reqModel)
    {
        var query = _aI2DbContext.Conversations.Where(x => x.BusinessId == reqModel.BusinessId);
        if (reqModel.ConversationKey != null)
        {
            query = query.Where(x => x.ConversationId == reqModel.ConversationKey);
        }
        query = query.OrderByDescending(x => x.LastConversationDateTime)
                            .Skip((reqModel.PageNumber - 1) * reqModel.PageSize)
                            .Take(reqModel.PageSize);
        var items = query.Select(x => new ConversationResultModel
        {
            ConversationId = x.ConversationId,
            Summary = x.Summary,
            LastConversationDateTime = x.LastConversationDateTime,
            LastSummarizationDateTime = x.LastSummarizationDateTime
        }).ToList();

        foreach (var item in items)
        {
            if ((item.LastConversationDateTime - item.LastSummarizationDateTime).Duration() >= TimeSpan.FromMinutes(3)
                || item.Summary.IsNullOrWhiteSpace())
            {
                item.Summary = await _openAIConversationService.GenerateSummary(item.ConversationId);
            }
        }

        var result = new SearchResponse<ConversationResultModel>
        {
            TotalCount = await query.CountAsync(),
            PageNumber = reqModel.PageNumber,
            PageSize = reqModel.PageSize,
            Items = items
        };
        return result;
    }
}
