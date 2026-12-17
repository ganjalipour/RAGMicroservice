using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;

namespace VatanAI.Integration.AI2.Entity.Entites.AiModels;

public class SpeechAiModel : AiModel
{
    public OperationType? SpeechToTextOperationType { get; set; }

    public OperationType? TextToSpeechOperationType { get; set; }

    public SpeechAiModel()
    {
    }

    public SpeechAiModel(
        int id,
        int aiProviderId,
        string name,
        string displayName,
        bool isActive,
        OperationType? speechToTextOperationType,
        OperationType? textToSpeechOperationType)
        : base(id, aiProviderId, name, displayName, isActive)
    {
        SpeechToTextOperationType = speechToTextOperationType;
        TextToSpeechOperationType = textToSpeechOperationType;
    }
}
