namespace VatanAI.Shared.Common.VatanAIApplication.Authentication.UserIdentity;

public class CustomerUserIdentity: UserIdentityBase
{
    public int BusinessId { get; set; }

    public CustomerUserIdentity(int businessId, IEnumerable<string> roles): base(roles)
    {
        BusinessId = businessId;
    }
}