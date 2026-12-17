[ApiController]
[Route("rag")]
public class RagController : ControllerBase
{
    private readonly RAGService _rag;
    private readonly DocumentService _documentService;
    private readonly EmbeddingService _embeddingService;
    private readonly RetrievalService _retrievalService;
    private readonly ConversationService _conversationService;
    private readonly CompletionService _openAIConversationService;
    public RagController(RAGService rag, DocumentService documentService, EmbeddingService embeddingService, RetrievalService retrievalService
        , ConversationService conversationService,
        CompletionService openAIConversationService)
    {
        _rag = rag;
        _documentService = documentService;
        _embeddingService = embeddingService;
        _retrievalService = retrievalService;
        _conversationService = conversationService;
        _openAIConversationService = openAIConversationService;
    }



    [HttpGet("ask")]
    public async Task TestAsk(string question)
    {
        Response.ContentType =
            "text/plain; charset=utf-8";

        await foreach (var chunk in _rag.AskStreamAsync(question, 1))
        {
            await Response.WriteAsync(chunk);

            await Response.Body.FlushAsync();
        }
    }

    [HttpGet("AgentAsk")]
    [AllowAnonymous]
    public async Task AgentAskTest(string question)
    {
        Response.ContentType =
            "text/plain; charset=utf-8";

        await foreach (var chunk in
            _conversationService.AskStreamAsync(question, 1))
        {
            await Response.WriteAsync(chunk);

            await Response.Body.FlushAsync();
        }
    }


    [HttpGet("GetConversationSummary")]
    public async Task<string> ConversationSummary(string conversationKey)
    {
        var result = await _openAIConversationService.GenerateSummary(conversationKey);
        return result;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> Upload(
       IFormFile file,
       [FromForm] int businessId,
       [FromForm] SourceID source)
    {
        if (file == null || file.Length == 0)
            return BadRequest("File is required.");

        await using var stream = file.OpenReadStream();

        await _documentService.UpdateFileVectorDBAsync(
            stream,
            file.FileName,
            source,
            businessId);

        return Ok(new
        {
            Message = "File processed successfully.",
            FileName = file.FileName,
            Size = file.Length
        });
    }
}
