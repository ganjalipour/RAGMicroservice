namespace VatanAI.Integration.AI2.Entity.Entities;

/// <summary>
/// Business knowledgeBase
/// </summary>
public class KnowledgeBase : AppEntity
{
    public int BusinessId { get; set; }

    /// <summary>
    /// AI agent instrctions
    /// </summary>
    public string? AgentInstruction { get; set; }

    public string? BusinessDescription { get; set; }

    /// <summary>
    /// AI agent temporary intructions
    /// </summary>
    public ICollection<KnowledgeBaseTemporaryInstruction> TemporaryInstructions { get; set; }


    public KnowledgeBase()
    {
        TemporaryInstructions = new List<KnowledgeBaseTemporaryInstruction>();
    }

    public KnowledgeBase(int businessId) : this()
    {
        BusinessId = businessId;
    }
}

/// <summary>
/// (Owned property)
/// </summary>
public class KnowledgeBaseTemporaryInstruction
{
    public string Instruction { get; set; }
    public DateTime ExpireAt { get; set; }

    public KnowledgeBaseTemporaryInstruction()
    {
    }

    public KnowledgeBaseTemporaryInstruction(string instruction, DateTime expireAt)
    {
        Instruction = instruction;
        ExpireAt = expireAt;
    }
}
