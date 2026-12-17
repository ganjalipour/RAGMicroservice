namespace VatanAI.Shared.Common.Utilities;

/// <summary>
/// Estimates token count for text content.
/// Uses a simple heuristic that works well for most models.
/// For production, consider using tiktoken or model-specific tokenizers.
/// </summary>
public static class TokenEstimator
{
    /// <summary>
    /// Average characters per token for English text.
    /// GPT models average ~4 characters per token.
    /// </summary>
    private const double CharsPerToken = 4.0;

    /// <summary>
    /// Overhead tokens per message (role, formatting, etc.)
    /// </summary>
    private const int MessageOverhead = 4;

    /// <summary>
    /// Estimates token count for a given text.
    /// </summary>
    public static int EstimateTokens(string? text)
    {
        if (string.IsNullOrEmpty(text))
            return 0;

        // Simple estimation: characters / 4 + overhead
        return (int)Math.Ceiling(text.Length / CharsPerToken) + MessageOverhead;
    }

    /// <summary>
    /// Estimates token count for a chat message (role + content).
    /// </summary>
    public static int EstimateMessageTokens(string role, string content)
    {
        var roleTokens = EstimateTokens(role);
        var contentTokens = EstimateTokens(content);
        return roleTokens + contentTokens + MessageOverhead;
    }

    /// <summary>
    /// Calculates how many messages can fit in a token budget.
    /// Returns messages in chronological order (oldest first).
    /// </summary>
    public static List<T> FitToTokenBudget<T>(
        IEnumerable<T> messages,
        Func<T, int> getTokenCount,
        int maxTokens,
        int reserveTokens = 0)
    {
        var availableTokens = maxTokens - reserveTokens;
        var result = new List<T>();
        var currentTokens = 0;

        // Messages come in reverse chronological order (newest first)
        // We want to keep the most recent ones that fit
        foreach (var message in messages)
        {
            var tokens = getTokenCount(message);
            if (currentTokens + tokens <= availableTokens)
            {
                result.Add(message);
                currentTokens += tokens;
            }
            else
            {
                break; // Can't fit more
            }
        }

        // Reverse to get chronological order
        result.Reverse();
        return result;
    }
}
