using Dot0.Common.ExceptionHandling;
using VatanAI.Core.Entity.Entities;
using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;
using VatanAI.Shared.Events.Core;
namespace VatanAI.Core.InternalApi.Endpoints;

public class SignUpGrpcEndpoint(CoreDbContext db, IPublishEndpoint publishEndpoint) : SignUpGrpcService.SignUpGrpcServiceBase
{
    public async override Task<SignUpAdminResponse> SignUpAdmin(SignUpAdminRequest request, ServerCallContext context)
    {
        var normalizedMobileNumber = request.MobileNumber.TrimStart('+');
        var adminRole = await db.Roles.SingleAsync(x => x.Code == RoleCode.SystemAdministrator);

        var user = await db.Users
            .Include(x => x.Roles)
            .SingleOrDefaultAsync(x => x.MobileNumber == normalizedMobileNumber);

        // A user can exist from before, so we should check
        if (user == null)
        {
            user = new User(normalizedMobileNumber, request.FirstName, request.LastName);
            user.Roles.Add(adminRole);
            db.Users.Add(user);
            await db.SaveChangesAsync();
        }
        else
        {
            var hasAdminRole = user.Roles.Any(x => x.Code == RoleCode.SystemAdministrator);
            if (!hasAdminRole)
            {
                user.Roles.Add(adminRole);
                await db.SaveChangesAsync();
            }
        }

        return new() { UserId = user.Id };
    }

    public async override Task<SignUpBusinessResponse> SignUpBusiness(SignUpBusinessRequest request, ServerCallContext context)
    {
        var normalizedMobileNumber = request.OwnerMobileNumber.TrimStart('+');

        // Idempotency
        var businessMember = await db.BusinessMembers.SingleOrDefaultAsync(x => x.User.MobileNumber == normalizedMobileNumber);
        if (businessMember != null)
        {
            if (businessMember.Role != BusinessMemberRole.Owner)
            {
                throw new BusinessException();
            }

            return new SignUpBusinessResponse()
            {
                BusinessId = businessMember.BusinessId,
                OwnerBusinessMemberId = businessMember.Id,
                OwnerUserId = businessMember.UserId
            };
        }

        // A user can exist from before, so we should check
        var user = await db.Users.SingleOrDefaultAsync(x => x.MobileNumber == normalizedMobileNumber);
        if (user == null)
        {
            user = new User(normalizedMobileNumber, request.OwnerFirstName, request.OwnerLastName)
            {
                BaleUserId = request.OwnerBaleUserId,
                GoogleUserId = request.OwnerGoogleUserId,
            };
        }

        // Create Business, BusinessMember, Subscription and Wallet
        var freePlan = await db.Plans.SingleAsync(x => x.Key == PlanKey.Free);
        businessMember = new BusinessMember(user, BusinessMemberRole.Owner);
        var subscription = new Subscription(freePlan, null);
        var wallet = new Wallet();
        var business = new Business(businessMember, subscription, wallet);

        db.Businesses.Add(business);
        await db.SaveChangesAsync();

        // Publish event
        var businessCreatedEvent = new BusinessCreatedEvent(businessMember.BusinessId, businessMember.UserId, businessMember.User.MobileNumber, businessMember.User.LastName, businessMember.User.FirstName);
        await publishEndpoint.Publish(businessCreatedEvent);

        return new SignUpBusinessResponse()
        {
            BusinessId = businessMember.BusinessId,
            OwnerBusinessMemberId = businessMember.Id,
            OwnerUserId = user.Id
        };
    }
}
