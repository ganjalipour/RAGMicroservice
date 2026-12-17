namespace VatanAI.Shared.Common.VatanAIApplication.Authentication.UserIdentity;

public class BusinessMemberUserIdentity : UserIdentityBase
{
    //public int UserId { get; set; }
    public int BusinessId { get; set; }
    public int BusinessMemberId { get; set; }

    public BusinessMemberUserIdentity(int businessId, int businessMemberId, IEnumerable<string> roles): base(roles)
    {
        //UserId = userId;
        BusinessId = businessId;
        BusinessMemberId = businessMemberId;
    }
}