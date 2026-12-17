using Integration.AI2.Service.Models;

namespace Integration.AI2.PublicApi.Controllers;

[ApiController]
[Route("integrations/ai2/Conversation")]
public class ConversationController : ControllerBase
{
    private readonly ConversationService _conversationService;
    public ConversationController(ConversationService conversationService)
    {
        _conversationService = conversationService;
    }
    [HttpPost("SearchAsync")]
    public async Task<SearchResponse<ConversationResultModel>> SearchAsync(SearchRequestModel request)
    {

        var result = await _conversationService.SearchAsync(new SearchRequestModel()
        {
            BusinessId = request.BusinessId,
            ConversationKey = request.ConversationKey
        });

        return new() { Items = result.Items, TotalCount = result.TotalCount };
    }
}
