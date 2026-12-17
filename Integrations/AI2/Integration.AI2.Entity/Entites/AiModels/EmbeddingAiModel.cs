using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;

namespace VatanAI.Integration.AI2.Entity.Entites.AiModels;

public class EmbeddingAiModel : AiModel
{
    public OperationType OperationType { get; set; }

    public EmbeddingAiModel()
    {
    }

    public EmbeddingAiModel(
        int id,
        int aiProviderId,
        string name,
        string displayName,
        bool isActive,
        OperationType operationType)
        : base(id, aiProviderId, name, displayName, isActive)
    {
        OperationType = operationType;
    }
}
