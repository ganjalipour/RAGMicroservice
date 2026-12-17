namespace VatanAI.Integration.AI2.Entity.Entities;

/// <summary>
/// A permanent or temporary context that is sent to the AI model to generate a response. 
/// </summary>
public class BusinessAIContext : AppEntity
{
    public int BusinessId { get; set; }

    /// <summary>
    /// The content of the context that is sent to the AI model.
    /// This can be any text that provides additional information or instructions for generating a response.
    /// </summary>
    public string? Content { get; set; }

    /// <summary>
    /// The date and time when the context was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }


    /// <summary>
    /// The expiration date of the context. If null, the context is permanent and will not expire.
    /// </summary>
    public DateTime? ExpireAt { get; set; }

    public BusinessAIContext()
    {
    }

    public BusinessAIContext(int businessId) : this()
    {
        BusinessId = businessId;
    }
}

