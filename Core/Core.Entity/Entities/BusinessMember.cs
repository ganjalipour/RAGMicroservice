namespace VatanAI.Core.Entity.Entities;

using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;


/// <summary>
/// BusinessMember
/// </summary>
public class BusinessMember : AppEntity
{
    public int BusinessId { get; set; }
    public int UserId { get; set; }

    // A business member may be or may not be a user of the system.
    // If the member is a user, this property will be set to the user's ID.
    public BusinessMemberRole Role { get; set; }


    #region Navigation Properties
    public Business Business { get; set; }
    public List<Payment> Payments { get; set; } = new();
    public User User { get; set; }
    #endregion


    public BusinessMember()
    {
    }

    public BusinessMember(User user, BusinessMemberRole role)
    {
        User = user;
        Role = role;
    }
}
