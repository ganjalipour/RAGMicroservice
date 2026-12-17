using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;

namespace VatanAI.Integration.AI2.Entity.Entites.AiModels;

public class VideoGenerationAiModel : AiModel
{
    public OperationType VideoGenerationOperationType { get; set; }

    public VideoGenerationAiModel()
    {
    }

    public VideoGenerationAiModel(
        int id,
        int aiProviderId,
        string name,
        string displayName,
        bool isActive,
        OperationType videoGenerationOperationType)
        : base(id, aiProviderId, name, displayName, isActive)
    {
        VideoGenerationOperationType = videoGenerationOperationType;
    }
}