namespace Integration.Bale.BusinessBot.UpdateHandlers;

using Dot0.Common.Network.Http;
using System.Text.Json.Serialization;
using Telegram.Bot;
using Telegram.Bot.Types.Enums;
using VatanAI.Integration.Bale.Common.Data;
using VatanAI.Shared.Grpc.Core;
using VatanAI.Shared.Grpc.Integrations.AI2;

/// <summary>
/// Is called when user sends a plain text that is not a command.
/// We pass the text to AI microservice.
/// </summary>
[AutoRegister("UpdateHandler[Text]", ServiceInterface = typeof(UpdateHandler))]
public class TextHandler(
    BaleDbContext dbContext,
    Conversation.ConversationClient conversationClient,
    IHttpClientFactory httpClientFactory,
    BusinessGrpcService.BusinessGrpcServiceClient businessGrpcService)
    : BusinessBotUpdateHandler
{
    public override async Task HandleAsync()
    {
        //var biz = await businessGrpcService.GetBusinessAsync(new() { BusinessId = BusinessId!.Value });
        //await Context.BusinessBot.SendChatAction(Context.ChatId!.Value.ToString(), ChatAction.Typing); // Not works!
        await SendChatAction();
        var text = Context.Update.Message!.Text;
        var result = conversationClient.AskMultiTool(new AskRequestMultiTool()
        {
            BusinessId = Context.BusinessId,
            ConversationKey = "Bale-" + Context.ChatId,
            Question = text
        });

        await Context.BusinessBot.SendMessage(Context.ChatId, result.Answer);
    }

    private async Task SendChatAction()
    {
        using var httpClient = httpClientFactory.CreateClient();
        var body = new SendChatActionRequest(Context.ChatId!.Value.ToString(), "typing");
        var url = $"https://tapi.bale.ai/bot{Context.BusinessBot.Token}/sendChatAction";
        var response = await httpClient.PostAsJsonAsync<object>(url, body);
        response.EnsureSuccessStatusCode();
    }

}


public class SendChatActionRequest
{
    [JsonPropertyName("chat_id")]
    public string ChatId { get; set; }


    [JsonPropertyName("action")]
    public string Action { get; set; }

    public SendChatActionRequest(string chatId, string action)
    {
        ChatId = chatId;
        Action = action;
    }
}
