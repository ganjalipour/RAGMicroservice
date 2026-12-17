using Telegram.Bot;
using VatanAI.Integration.Bale.Common.Data;
using VatanAI.Integration.Bale.PlatformBot.Common;
using VatanAI.Shared.Grpc.Core;
namespace VatanAI.Integration.Bale.PlatformBot.UpdateHandlers;


[AutoRegister("UpdateHandler[Message.Location]", ServiceInterface = typeof(UpdateHandler))]
public class LocationHandler(
    BaleDbContext dbContext,
    BusinessGrpcService.BusinessGrpcServiceClient businessGrpc) : PlatformBotUpdateHandler
{
    public override async Task HandleAsync()
    {
        string message;
        var location = Context.Update.Message!.Location!;

        var chat = await dbContext.PlatformBotChats.SingleAsync(x => x.BaleUserId == Context.MessageFromId);

        if (!chat.BusinessId.HasValue)
        {
            message = "لطفا ابتدا ثبت نام کنید";
            await Context.PlatformBot.SendMessage(Context.ChatId!.Value, message);
            return;
        }

        await businessGrpc.UpdateLocationCoordinatesAsync(new()
        {
            BusinessId = chat.BusinessId.Value,
            Longitude = location.Longitude,
            Latitude = location.Latitude,
        });

        message = "موقعیت کسب و کار شما بروزرسانی شد.";
        await Context.PlatformBot.SendMessage(Context.ChatId!.Value, message);
    }
}
