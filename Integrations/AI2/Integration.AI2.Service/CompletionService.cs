using Integration.AI2.Service.Models;
using OpenAI;
using OpenAI.Responses;
using System.ClientModel;
using System.Text.Json;
using VatanAI.Integration.AI2.Service;
using VatanAI.Integration.AI2.Service.Common;
using VatanAI.Integrations.AI2.Service.Common;
using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;
using VatanAI.Shared.Events.Core;
using VatanAI.Shared.Grpc.Core.Subscription;


[AutoRegister]
public class CompletionService : AiServiceBase
{

    private readonly RetrievalService _retrievalService;
    private readonly OpenAIClient _openAiClient;
    private readonly IConfiguration _configuration;
    private readonly AI2DbContext _aI2DbContext;
    private readonly SubscriptionGrpcService.SubscriptionGrpcServiceClient _subscriptionServiceClient;
    public CompletionService(
        IConfiguration config,
        RetrievalService retrievalService, AI2DbContext aI2DbContext, IServiceProvider serviceProvider
        , SubscriptionGrpcService.SubscriptionGrpcServiceClient subscriptionServiceClient) : base(serviceProvider)
    {
        _aI2DbContext = aI2DbContext;
        _retrievalService = retrievalService;
        _configuration = config;
        _openAiClient = new OpenAIClient(new ApiKeyCredential(config["OpenAI:ApiKey"]!));
        _subscriptionServiceClient = subscriptionServiceClient;
    }

    public async Task<ConversationResultModel> GetOrCreateConversationId(
        string conversationKey,
        int businessId)
    {
        var conversationRow =
            await _aI2DbContext.Conversations
                .FirstOrDefaultAsync(x => x.Key == conversationKey);

        if (conversationRow != null && conversationRow.ConversationId != null)
        {
            conversationRow.LastConversationDateTime = DateTime.UtcNow;
            await _aI2DbContext.SaveChangesAsync();
            return new ConversationResultModel
            {
                ConversationId = conversationRow.ConversationId ?? throw new Exception("Conversation id not returned"),
                IsNewConversation = false,
                // Summary = conversationRow.Summary, برای اینکه از همان conversationid استفاده کند برای خلاصه سازی دگه اضافه نشود
                LastSummarizationDateTime = conversationRow.LastSummarizationDateTime,
                LastConversationDateTime = conversationRow.LastConversationDateTime
            };
        }

        var conversationClient =
            new OpenAI.Conversations.ConversationClient(
                new ApiKeyCredential(
                    _configuration["OpenAI:ApiKey"]!));

        var conversation =
            await conversationClient.CreateConversationAsync(
                BinaryContent.Create(
                    BinaryData.FromObjectAsJson(new { })));

        var json =
            JsonDocument.Parse(
                conversation.GetRawResponse().Content);

        var conversationId =
            json.RootElement
                .GetProperty("id")
                .GetString()
            ?? throw new Exception("Conversation id not returned");

        if (conversationRow != null && conversationRow.ConversationId == null)
        {
            conversationRow.ConversationId = conversationId;
        }
        else
        {
            _aI2DbContext.Conversations.Add(
                                  new Conversation
                                  {
                                      BusinessId = businessId,
                                      ConversationId = conversationId,
                                      Key = conversationKey,
                                      LastConversationDateTime = DateTime.UtcNow
                                  });
        }

        await _aI2DbContext.SaveChangesAsync();

        return new ConversationResultModel
        {
            ConversationId = conversationId,
            Summary = conversationRow != null ? conversationRow!.Summary : null,
            LastConversationDateTime = conversationRow != null ? conversationRow!.LastConversationDateTime : DateTime.UtcNow,
            //LastSummarizationDateTime = conversationRow != null ? conversationRow!.LastSummarizationDateTime : DateTime.UtcNow,
            IsNewConversation = true
        };
    }

    public async Task<string> GenerateSummary(string conversationKey)
    {
        var conversationRow =
        await _aI2DbContext.Conversations
            .FirstOrDefaultAsync(x => x.ConversationId == conversationKey);
        var conversationId = conversationRow == null ? string.Empty : conversationRow.ConversationId;

        if (conversationRow == null)
        {
            throw new Exception("Conversation id not found");
        }
        var responseClient = _openAiClient.GetResponsesClient();
        var response = await responseClient.CreateResponseAsync(
            new CreateResponseOptions
            {
                Model = "gpt-4.1-mini",
                ConversationOptions = new ResponseConversationOptions(conversationId)
                {
                    ConversationId = conversationId
                },
                Instructions = "خلاصه‌ای کوتاه و مفید از این مکالمه بنویس.",
                InputItems =
                    {
                        ResponseItem.CreateUserMessageItem("خلاصه کوتاه از مکالمه تا الان بنویس")
                    }
            });
        conversationRow.LastSummarizationDateTime = DateTime.UtcNow;
        conversationRow.LastConversationDateTime = DateTime.UtcNow;
        conversationRow.Summary = response.Value.GetOutputText();
        await _aI2DbContext.SaveChangesAsync();
        return response.Value.GetOutputText();
    }

    private sealed class SearchArgs
    {
        public string query { get; set; } = string.Empty;
    }

    /// <summary>
    ///use this method for compeletion
    /// </summary>
    /// <param name="reqModel"></param>
    /// <returns></returns>
    /// <exception cref="SubscriptionExpiredException"></exception>
    public async Task<string> AskAsync(AskRequestModel reqModel)
    {
        // =========================
        // Check Subscription
        // =========================
        var subscriptionRow = await _subscriptionServiceClient.GetSubscriptionAsync(new()
        {
            BusinessId = reqModel.BusinessId
        });

        if (subscriptionRow != null && subscriptionRow.IsExpired)
        {
            throw new SubscriptionExpiredException("SUBSCRIPTION_EXPIRED", 1);
        }

        var responseClient = _openAiClient.GetResponsesClient();

        // =========================
        // Conversation
        // =========================
        var conversationResult = await GetOrCreateConversationId(
                reqModel.ConversationKey,
                reqModel.BusinessId);

        var conversationOptions =
            new ResponseConversationOptions(conversationResult.ConversationId)
            {
                ConversationId = conversationResult.ConversationId
            };
        // =========================
        // Always Execute RAG
        // =========================
        var documents =
            await _retrievalService.SemanticSearchAsync(
                reqModel.Question,
                reqModel.BusinessId);

        var ragContext = string.Join(
            "\n\n",
            documents
                .Take(5)
                .Select(x => x.Content));

        // =========================
        // System Prompt
        // =========================
        var systemPrompt = $$"""
                شما دستیار رسمی کسب‌وکار "{{reqModel.BusinessName}}" هستید.

                قوانین:

                - اگر پاسخ در اطلاعات وجود ندارد فقط بنویس:
                "متاسفانه در این مورد اطلاعات کافی ندارم."
                - اطلاعات جدید نساز.
                - حدس نزن.
                - چیزی از دانش عمومی خود اضافه نکن.

                سبک پاسخ:

                - کوتاه و مستقیم پاسخ بده.
                - مانند کارمند این کسب‌وکار صحبت کن.
                - به منبع اطلاعات اشاره نکن.
                - از عبارت‌هایی مانند:
                  "بر اساس اطلاعات موجود"
                  "به نظر می‌رسد"
                  "احتمالاً"
                  "ممکن است"
                  استفاده نکن.
                  اگر نیاز بود از لیست و جدول و ... استفاده کن در جواب
                """;

        // =========================
        // Build Request
        // =========================
        var request = new CreateResponseOptions
        {
            Model = "gpt-4.1-mini",
            ConversationOptions = conversationOptions,
            Instructions = systemPrompt
        };

        if (!string.IsNullOrWhiteSpace(conversationResult.Summary))
        {
            request.InputItems.Add(ResponseItem.CreateSystemMessageItem($$"""
                خلاصه مکالمات قبلی:
                {{conversationResult.Summary}}
                """));
        }

        // اطلاعات RAG
        request.InputItems.Add(
            ResponseItem.CreateSystemMessageItem($$"""
                                            اطلاعات بازیابی‌شده از پایگاه دانش:
                                            {{ragContext}}
                                            """));

        // سوال کاربر
        request.InputItems.Add(
            ResponseItem.CreateUserMessageItem(reqModel.Question));

        // =========================
        // Ask OpenAI
        // =========================
        var response =
            await responseClient.CreateResponseAsync(request);

        // =========================
        // Log (Optional)
        // =========================
        //var log = JsonSerializer.Serialize(
        //    response.Value,
        //    new JsonSerializerOptions
        //    {
        //        WriteIndented = true
        //    });


        // =========================
        // Cost billing
        // =========================
        if (response.Value.Usage != null)
        {
            var message1 = new OperationCompletedEvent()
            {
                BusinessId = reqModel.BusinessId,
                OperationType = OperationType.AI_TokenUsage_OpenAI_Gpt4_1Mini_Input,
                Quantity = Convert.ToDecimal(response.Value.Usage.InputTokenCount)
            };
            await PublishEndpoint.Publish(message1);

            var message2 = new OperationCompletedEvent()
            {
                BusinessId = reqModel.BusinessId,
                OperationType = OperationType.AI_TokenUsage_OpenAI_Gpt4_1Mini_Output,
                Quantity = response.Value.Usage.OutputTokenCount
            };
            await PublishEndpoint.Publish(message2);

            if (response.Value.Usage.TotalTokenCount > 3000)
            {
                var conversationRow = await _aI2DbContext.Conversations.FirstOrDefaultAsync(x => x.Key == reqModel.ConversationKey);

                if (conversationRow != null)
                {
                    conversationRow.LastConversationDateTime = DateTime.UtcNow;
                    conversationRow.LastSummarizationDateTime = DateTime.UtcNow;
                    var lastSummary = await GenerateSummary(conversationRow.ConversationId);
                    conversationRow.Summary = lastSummary;
                    conversationRow.ConversationId = null;
                    await _aI2DbContext.SaveChangesAsync();
                }
            }
        }

        // cost = (inputTokens / 1_000_000m) * inputPricePerMillion + (outputTokens / 1_000_000m) * outputPricePerMillion;

        // =========================
        // Final Answer
        // =========================
        return response.Value.GetOutputText();
    }

    public async Task<string> AskWithMultiToolsAsync(AskRequestModel reqModel)
    {
        var subcriptionRow = await _subscriptionServiceClient.GetSubscriptionAsync(new()
        {
            BusinessId = reqModel.BusinessId
        });
        if (subcriptionRow != null && subcriptionRow.IsExpired)
        {
            throw new SubscriptionExpiredException("SUBSCRIPTION_EXPIRED", 1);
        }

        var responseClient = _openAiClient.GetResponsesClient();

        // =========================
        // Tool Definitions
        // =========================

        var searchTool = ResponseTool.CreateFunctionTool(
            functionName: "searchTool",
            functionDescription: "جستجو در RAG",
            strictModeEnabled: true,
            functionParameters: BinaryData.FromObjectAsJson(new
            {
                type = "object",
                additionalProperties = false,
                properties = new
                {
                    query = new
                    {
                        type = "string",
                        description = "سوال کاربر برای جستجو searchTool"
                    }
                },
                required = new[] { "query" }
            }));

        // =========================
        // Tool Handlers
        // =========================

        var toolHandlers = new Dictionary<string, Func<string, Task<string>>>
        {
            ["searchTool"] = async q =>
            {
                //var input =
                //    JsonSerializer.Deserialize<SearchArgs>(args)!;

                var docs =
                    await _retrievalService.SemanticSearchAsync(
                        q,
                        reqModel.BusinessId);

                return string.Join(
                    "\n\n",
                    docs
                        .Take(5)
                        .Select(x => x.Content));
            }

            //["customerTool"] = CustomerLookupAsync,
            //["productTool"] = ProductSearchAsync,
            //["orderTool"] = OrderLookupAsync
        };

        // =========================
        // Create Conversation
        // =========================
        var conversationResult = await GetOrCreateConversationId(reqModel.ConversationKey, reqModel.BusinessId);

        var conversationOptions =
            new ResponseConversationOptions(conversationResult.ConversationId)
            {
                ConversationId = conversationResult.ConversationId
            };

        // =========================
        // First Request 
        // =========================
        var systemPrompt = $$"""
                        شما دستیار رسمی کسب‌وکار "{{reqModel.BusinessName}}"
                        هستید.

                        قوانین:

                        - همیشه ابتدا searchTool را اجرا کن.
                        - فقط از اطلاعات برگشتی searchTool استفاده کن.
                        - اطلاعات نساز.
                        - اگر اطلاعات کافی وجود نداشت فقط بنویس:
                          "متاسفانه در این مورد اطلاعات کافی ندارم."

                        سبک پاسخ:

                        - کوتاه و مستقیم پاسخ بده.
                        - مانند کارمند یا مسئول این کسب‌وکار صحبت کن.
                        - به منبع اطلاعات اشاره نکن.
                        - از عبارت‌هایی مانند:
                          "بر اساس اطلاعات موجود"
                          "اطلاعات نشان می‌دهد"
                          "به نظر می‌رسد"
                          "احتمالاً"
                          "ممکن است"
                          استفاده نکن.
                        - توضیحات اضافی نده مگر اینکه کاربر درخواست کرده باشد.
                        """;


        var response =
            await responseClient.CreateResponseAsync(
                new CreateResponseOptions
                {
                    Model = "gpt-4.1-mini",

                    ConversationOptions =
                        conversationOptions,

                    Instructions = systemPrompt,
                    ToolChoice = ResponseToolChoice.CreateFunctionChoice("searchTool"),

                    Tools =
                    {
                    searchTool
                    },
                    InputItems =
                    {
                        ResponseItem.CreateUserMessageItem(reqModel.Question)
                    }
                });

        // =========================
        // Tool Loop
        // =========================

        while (true)
        {
            var toolCalls =
                response.Value.OutputItems
                    .OfType<FunctionCallResponseItem>()
                    .ToList();

            if (toolCalls.Count == 0)
                break;



            var toolTasks =
                toolCalls.Select(async toolCall =>
                {
                    if (!toolHandlers.TryGetValue(
                            toolCall.FunctionName,
                            out var handler))
                    {
                        return ResponseItem
                            .CreateFunctionCallOutputItem(
                                toolCall.CallId,
                                $"Tool '{toolCall.FunctionName}' not found.");
                    }

                    try
                    {
                        var args = JsonSerializer.Deserialize<SearchArgs>(toolCall.FunctionArguments);
                        var result =
                            await handler(args.query);

                        return ResponseItem
                            .CreateFunctionCallOutputItem(
                                toolCall.CallId,
                                result);
                    }
                    catch (Exception ex)
                    {
                        return ResponseItem
                            .CreateFunctionCallOutputItem(
                                toolCall.CallId,
                                $"Tool execution failed: {ex.Message}");
                    }
                });

            var toolOutputs = await Task.WhenAll(toolTasks);

            var nextRequest =
                new CreateResponseOptions
                {
                    Model = "gpt-4.1-mini",

                    ConversationOptions =
                        conversationOptions
                };

            if (conversationResult.IsNewConversation)
            {
                nextRequest.InputItems.Add(ResponseItem.CreateSystemMessageItem(systemPrompt));
            }
            foreach (var output in toolOutputs)
            {
                nextRequest.InputItems.Add(output);
            }



            response = await responseClient.CreateResponseAsync(nextRequest);
            //var log = JsonSerializer.Serialize(
            //            response.Value,
            //            new JsonSerializerOptions
            //            {
            //                WriteIndented = true
            //            });
        }
        // =========================
        // Cost billing
        // =========================
        if (response.Value.Usage != null)
        {
            var message1 = new OperationCompletedEvent()
            {
                BusinessId = reqModel.BusinessId,
                OperationType = OperationType.AI_TokenUsage_OpenAI_Gpt4_1Mini_Input,
                Quantity = Convert.ToDecimal(response.Value.Usage.InputTokenCount)
            };
            await PublishEndpoint.Publish(message1);

            var message2 = new OperationCompletedEvent()
            {
                BusinessId = reqModel.BusinessId,
                OperationType = OperationType.AI_TokenUsage_OpenAI_Gpt4_1Mini_Output,
                Quantity = response.Value.Usage.OutputTokenCount
            };
            await PublishEndpoint.Publish(message2);
        }

        // cost = (inputTokens / 1_000_000m) * inputPricePerMillion + (outputTokens / 1_000_000m) * outputPricePerMillion;

        // =========================
        // Final Answer
        // =========================

        return response.Value.GetOutputText();
    }


}