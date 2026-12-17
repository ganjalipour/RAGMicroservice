using Telegram.Bot.Types.ReplyMarkups;
using VatanAI.Integration.Bale.Common.Data;
using VatanAI.Integration.Bale.Common.Entities;
using VatanAI.Integration.Bale.PlatformBot.Common;
using VatanAI.Shared.Grpc.Core;
namespace VatanAI.Integration.Bale.PlatformBot.UpdateHandlers;


[AutoRegister("UpdateHandler[Message.Contact]", ServiceInterface = typeof(UpdateHandler))]
public class ContactHandler(
    BaleDbContext dbContext,
    BusinessMemberGrpcService.BusinessMemberGrpcServiceClient businessMemberGrpcService,
    SignUpGrpcService.SignUpGrpcServiceClient signUpGrpcService)
    : PlatformBotUpdateHandler
{
    public override async Task HandleAsync()
    {
        string message;
        var contact = Context.Update.Message!.Contact!;
        var from = Context.Update.Message!.From!;

        var chat = await dbContext.PlatformBotChats.SingleOrDefaultAsync(x => x.BaleUserId == from.Id);

        if (chat != null)
        {
            // User is already signed up, no actions is needed.
            message = "خوش آمدید";
            await Context.PlatformBot.SendMessage(Context.ChatId!.Value, message, replyMarkup: new ReplyKeyboardRemove());
            return;
        }

        // Signin or Signup
        int businessId;
        int businessMemberId;

        var findResponse = await businessMemberGrpcService.FindBusinessMemberByMobileAsync(new()
        {
            MobileNumber = contact.PhoneNumber
        });

        var businessMember = findResponse.BusinessMember;

        if (businessMember == null)
        {
            var signupResponse = await signUpGrpcService.SignUpBusinessAsync(new()
            {
                BusinessName = null,
                OwnerBaleUserId = from.Id,
                OwnerMobileNumber = contact.PhoneNumber,
                OwnerFirstName = contact.FirstName,
                OwnerLastName = contact.LastName,
            });

            businessId = signupResponse.BusinessId;
            businessMemberId = signupResponse.OwnerBusinessMemberId;
            message = "حساب کاربری شما ایجاد شد. لطفا دکمه پنل مدیریت را بزنید تا وارد ناحیه کاربری شوید.";
        }
        else
        {
            businessId = businessMember.BusinessId;
            businessMemberId = businessMember.Id;
            message = "خوش آمدید. لطفا دکمه پنل مدیریت را بزنید تا وارد ناحیه کاربری شوید.";
        }

        // Create a Chat
        chat = new PlatformBotChat(from.Id, Context.ChatId!.Value, contact.PhoneNumber, from.Username, from.FirstName)
        {
            BusinessId = businessId,
            BusinessMemberId = businessMemberId,
        };

        dbContext.PlatformBotChats.Add(chat);
        await dbContext.SaveChangesAsync();

        //
        await Context.PlatformBot.SendMessage(Context.ChatId!.Value, message, replyMarkup: new ReplyKeyboardRemove());
    }
}
