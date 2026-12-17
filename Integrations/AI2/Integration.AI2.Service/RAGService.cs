using OpenAI.Chat;

namespace VatanAI.Integration.AI2.Service;

[AutoRegister]
public class RAGService
{
    private readonly RetrievalService _retrieval;
    private readonly ChatClient _chat;

    public RAGService(
        RetrievalService retrieval,
        IConfiguration config)
    {
        _retrieval = retrieval;

        _chat = new ChatClient(
            "gpt-4.1-mini",
            config["OpenAI:ApiKey"]);
    }

    public async IAsyncEnumerable<string> AskStreamAsync(
        string question, int businessId)
    {
        var docs =
            await _retrieval.SemanticSearchAsync(question, businessId);

        var context =
            string.Join("\n", docs.Select(x => x.Content));

        var prompt =
            $"""
            تو یک دستیار فارسی هستی.

            فقط بر اساس context پاسخ بده.

            اگر پاسخ پیدا نشد بگو:
            "اطلاعات کافی ندارم."

            Context:
            {context}

            Question:
            {question}
            """;

        var updates = _chat.CompleteChatStreamingAsync(prompt);

        await foreach (var update in updates)
        {
            foreach (var part in update.ContentUpdate)
            {
                yield return part.Text;
            }
        }
    }

}


