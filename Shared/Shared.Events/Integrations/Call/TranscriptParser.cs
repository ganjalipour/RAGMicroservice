using System.Text.Json;

namespace VatanAI.Shared.Events.Integrations.Call;

/// <summary>
/// Parsed transcript message.
/// </summary>
public sealed record TranscriptMessage(string Role, string Content, DateTime Timestamp, double? DurationSeconds = null);

/// <summary>
/// Parses call transcripts from both structured JSON and plain text formats.
/// </summary>
public static class TranscriptParser
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    /// <summary>
    /// Parse structured transcript JSON array.
    /// Format: [{ "role": "assistant", "message": "...", "time": 0.5 }, ...]
    /// </summary>
    public static List<TranscriptMessage> ParseStructured(string json, DateTime baseTime)
    {
        var messages = new List<TranscriptMessage>();

        try
        {
            var items = JsonSerializer.Deserialize<List<TranscriptItem>>(json, JsonOptions);
            if (items == null) return messages;

            foreach (var item in items)
            {
                if (item.Role is not ("user" or "assistant"))
                    continue;

                var content = item.Message ?? item.Content;
                if (string.IsNullOrWhiteSpace(content))
                    continue;

                messages.Add(new TranscriptMessage(
                    item.Role,
                    content,
                    baseTime.AddSeconds(item.Time ?? 0),
                    item.Duration));
            }
        }
        catch (JsonException)
        {
            // Return empty list on parse failure
        }

        return messages;
    }

    /// <summary>
    /// Parse plain text transcript.
    /// Format: "AI: Hello...\nUser: Hi..."
    /// </summary>
    public static List<TranscriptMessage> ParsePlainText(string transcript, DateTime baseTime)
    {
        var messages = new List<TranscriptMessage>();
        var lines = transcript.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        var interval = TimeSpan.FromSeconds(5);
        var timestamp = baseTime;

        foreach (var line in lines)
        {
            var (role, content) = ParseLine(line.Trim());

            if (!string.IsNullOrWhiteSpace(role) && !string.IsNullOrWhiteSpace(content))
            {
                messages.Add(new TranscriptMessage(role, content, timestamp));
                timestamp = timestamp.Add(interval);
            }
        }

        return messages;
    }

    /// <summary>
    /// Build human-readable transcript text from structured messages.
    /// </summary>
    public static string ToPlainText(IEnumerable<TranscriptItem> items)
    {
        var lines = items
            .Where(m => m.Role is "assistant" or "user" && !string.IsNullOrWhiteSpace(m.Message ?? m.Content))
            .Select(m => $"{(m.Role == "assistant" ? "AI" : "User")}: {m.Message ?? m.Content}");

        return string.Join("\n", lines);
    }

    private static (string? Role, string? Content) ParseLine(string line)
    {
        // Check for AI/Assistant prefix
        if (line.StartsWith("AI:", StringComparison.OrdinalIgnoreCase) ||
            line.StartsWith("Assistant:", StringComparison.OrdinalIgnoreCase))
        {
            return ("assistant", ExtractContent(line));
        }

        // Check for User/Customer/Caller prefix
        if (line.StartsWith("User:", StringComparison.OrdinalIgnoreCase) ||
            line.StartsWith("Customer:", StringComparison.OrdinalIgnoreCase) ||
            line.StartsWith("Caller:", StringComparison.OrdinalIgnoreCase))
        {
            return ("user", ExtractContent(line));
        }

        return (null, null);
    }

    private static string ExtractContent(string line) =>
        line[(line.IndexOf(':') + 1)..].Trim();

    /// <summary>
    /// DTO for transcript items from call providers.
    /// </summary>
    public sealed class TranscriptItem
    {
        public string? Role { get; set; }
        public string? Message { get; set; }
        public string? Content { get; set; }
        public double? Time { get; set; }
        public double? Duration { get; set; }
    }
}
