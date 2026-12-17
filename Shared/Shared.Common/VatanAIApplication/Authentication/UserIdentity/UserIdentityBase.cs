namespace VatanAI.Shared.Common.VatanAIApplication.Authentication.UserIdentity;

public class UserIdentityBase
{
    public IEnumerable<string> Roles { get; set; }

    public UserIdentityBase(IEnumerable<string> roles)
    {
        Roles = roles;
    }
}