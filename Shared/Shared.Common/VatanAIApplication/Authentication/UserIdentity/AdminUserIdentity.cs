namespace VatanAI.Shared.Common.VatanAIApplication.Authentication.UserIdentity;

public class AdminUserIdentity : UserIdentityBase
{
    public AdminUserIdentity(IEnumerable<string> roles): base(roles)
    {
    }
}