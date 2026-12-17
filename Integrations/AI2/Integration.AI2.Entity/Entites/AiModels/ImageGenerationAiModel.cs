using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;

namespace VatanAI.Integration.AI2.Entity.Entites.AiModels;

public class ImageGenerationAiModel : AiModel
{
    public OperationType ImageGenerationOperationType { get; set; }

    public ImageGenerationAiModel()
    {
    }

    public ImageGenerationAiModel(
        int id,
        int aiProviderId,
        string name,
        string displayName,
        bool isActive,
        OperationType imageGenerationOperationType)
        : base(id, aiProviderId, name, displayName, isActive)
    {
        ImageGenerationOperationType = imageGenerationOperationType;
    }
}
