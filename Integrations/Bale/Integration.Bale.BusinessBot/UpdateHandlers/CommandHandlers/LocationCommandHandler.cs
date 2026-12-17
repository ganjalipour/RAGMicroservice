using VatanAI.Shared.Common.Telegram;
using VatanAI.Shared.Grpc.Core;

namespace Integration.Bale.BusinessBot.UpdateHandlers.CommandHandlers;

[AutoRegister("UpdateHandler[/location]", ServiceInterface = typeof(UpdateHandler))]
public class LocationCommandHandler(BusinessGrpcService.BusinessGrpcServiceClient businessGrpcService)
    : BusinessBotUpdateHandler
{
    public override async Task HandleAsync()
    {
        var biz = await businessGrpcService.GetBusinessWithAllDataItemsAsync(new() { BusinessId = Context.BusinessId });

        var hasLocation = biz.Location.Longitude.HasValue && biz.Location.Latitude.HasValue;

        if (!hasLocation)
        {
            var sb = new StringBuilder();
            sb.AppendLine("آدرس روی نقشه مشخص نشده است. جهت دریافت جزئیات آدرس، تماس بگیرید.");
            await Context.BusinessBot.SendMessage(Context.Update.GetChatId(), sb.ToString());
            return;
        }

        await Context.BusinessBot.AnswerCallbackQuery(Context.Update.CallbackQuery!.Id);
        await Context.BusinessBot.SendLocation(
            chatId: Context.Update.GetChatId(),
            longitude: biz.Location.Longitude!.Value,
            latitude: biz.Location.Latitude!.Value);

    }
}
