using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;
namespace VatanAI.Core.Entity.Entities;

/// <summary>
/// Role
/// </summary>
public class Role : AppEntity
{
    public RoleCode Code { get; set; }
    public string Name { get; set; }
    public string ClaimName { get; set; }

    public IEnumerable<User> Users { get; set; }

}
