using VatanAI.Integration.AI2.Entity.Entities;
namespace VatanAI.Integration.AI2.Entity.Entites.AiModels;

/// <summary>
/// Base class for all AI models
/// </summary>
public class AiModel : AppEntity
{
    public int AiProviderId { get; set; }

    /// <summary>
    /// System name of the model
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Display name (English) of the model
    /// </summary>
    public string DisplayName { get; set; }

    public bool IsActive { get; set; }

    /// <summary>
    /// Is This is a Text, voice or video model
    /// For future, for now we only work with text models
    /// </summary>
    //public LargeLanguageModelCategory Category { get; set; }

    public AiProvider AiProvider { get; set; }


    public AiModel()
    {
    }

    public AiModel(int id, int aiProviderId, string name, string displayName, bool isActive)
    {
        Id = id;
        AiProviderId = aiProviderId;
        Name = name;
        DisplayName = displayName;
        IsActive = isActive;
    }
}
