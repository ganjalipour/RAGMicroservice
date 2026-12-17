using VatanAI.Integration.AI2.Entity.Entites.AiModels;
using VatanAI.Shared.Common.VatanAIApplication.Enums.Integrations;
namespace VatanAI.Integration.AI2.Entity.Entities;

/// <summary>
/// AiProvider
/// </summary>
public class AiProvider : AppEntity
{
    public string Name { get; set; }
    public bool IsActive { get; set; }
    public AiProviderKey Key { get; set; }

    public ICollection<AiModel> AiModels { get; set; }

    public AiProvider()
    {
    }

    public AiProvider(int id, AiProviderKey key, string name, bool isActive)
    {
        Id = id;
        Key = key;
        Name = name;
        IsActive = isActive;
    }
}
