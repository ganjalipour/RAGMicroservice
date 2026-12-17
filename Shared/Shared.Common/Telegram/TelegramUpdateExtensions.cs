using Telegram.Bot.Types;

namespace VatanAI.Shared.Common.Telegram;

public static class TelegramUpdateExtensions
{
    public static long? GetChatId(this Update update)
    {
        return update.Message?.Chat.Id
            ?? update.CallbackQuery?.Message?.Chat.Id
            ?? update.EditedMessage?.Chat.Id
            ?? update.ChannelPost?.Chat.Id
            ?? update.EditedChannelPost?.Chat.Id
            ?? update.MyChatMember?.Chat.Id
            ?? update.ChatMember?.Chat.Id
            ?? update.ChatJoinRequest?.Chat.Id
            ?? update.BusinessMessage?.Chat.Id
            ?? update.EditedBusinessMessage?.Chat.Id;
    }
}