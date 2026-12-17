using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;

namespace VatanAI.Integration.AI2.Entity.Entites.AiModels;

public class TextAiModel : AiModel
{
    public OperationType InputOperationType { get; set; }

    public OperationType OutputOperationType { get; set; }

    /// <summary>
    /// Some AI models have vision capabilities.
    /// </summary>
    public OperationType? VisionOperationType { get; set; }

    public TextAiModel()
    {
    }

    public TextAiModel(
        int id,
        int aiProviderId,
        string name,
        string displayName,
        bool isActive,
        OperationType inputOperationType,
        OperationType outputOperationType,
        OperationType? visionOperationType = null)
        : base(id, aiProviderId, name, displayName, isActive)
    {
        InputOperationType = inputOperationType;
        OutputOperationType = outputOperationType;
        VisionOperationType = visionOperationType;
    }

}
