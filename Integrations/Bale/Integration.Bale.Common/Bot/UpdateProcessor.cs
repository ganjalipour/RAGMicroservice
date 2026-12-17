using Dot0.TelegramBot.StateManagement;
using Dot0.TelegramBot.UpdateProcessing;
using Microsoft.Extensions.Logging;
using VatanAI.Shared.Common.Telegram;
namespace VatanAI.Integration.Bale.Common.App;

[AutoRegister]
public class UpdateProcessor(IServiceProvider serviceProvider, ChatStateManager chatStateManager, ILogger<UpdateProcessor> logger)
{
    public UpdateHandler GetUpdateHandler(Update update, out Command? command)
    {
        string? serviceKey = null;
        command = null;
        ChatState? chatState = null;
        var chatId = update.GetChatId();

        switch (update.Type)
        {
            case UpdateType.Message:
                chatStateManager.TryGetState(chatId!.Value, out chatState);
                string commandName = null;

                if (chatState != null)
                {
                    commandName = chatState.Command;
                    serviceKey = $"UpdateHandler[{commandName}]";
                }
                else if (update.Message?.Contact != null)
                {
                    // User has shared it's contact
                    serviceKey = $"UpdateHandler[Message.Contact]";
                }
                else if (update.Message?.Location != null)
                {
                    // User has shared it's contact
                    serviceKey = $"UpdateHandler[Message.Location]";
                }
                else if (update.Message?.SuccessfulPayment != null)
                {
                    serviceKey = $"UpdateHandler[Message.SuccessfulPayment]";
                }
                else if (update.Message!.Type == MessageType.Document)
                {
                    serviceKey = $"UpdateHandler[Message.Document]";
                }
                else if (!string.IsNullOrWhiteSpace(update.Message?.Text))
                {
                    var messageText = ConvertTextToCommandIfNeeded(update.Message?.Text);

                    // User has sent a text message
                    Command.TryParse(messageText, out command);
                    if (command != null)
                    {
                        serviceKey = $"UpdateHandler[{command!.Name}]";
                    }
                    else
                    {
                        serviceKey = $"UpdateHandler[Text]";
                    }
                }
                else
                {
                    // Fallback update handler
                    //serviceKey = $"UpdateHandler[Fallback]";
                    serviceKey = null; // we cannot process the update
                }

                break;

            case UpdateType.CallbackQuery:
                Command.TryParse(update.CallbackQuery?.Data, out command);
                if (command == null)
                {
                    throw new InvalidOperationException("Invalid action!");
                }

                serviceKey = $"UpdateHandler[{command.Name}]";
                break;

            case UpdateType.PreCheckoutQuery:
                serviceKey = $"UpdateHandler[PreCheckoutQuery]";
                break;
            default:
                break;
        }

        if (serviceKey == null)
        {
            throw new InvalidOperationException("UpdateHandler key not resolved");
        }

        var updateHandler = serviceProvider.GetKeyedService<UpdateHandler>(serviceKey);
        if (updateHandler == null)
        {
            throw new InvalidOperationException("UpdateHandler not found");
        }

        return updateHandler;
    }

    /// <summary>
    /// Converts certain user-visible text messages into canonical command strings when needed.
    /// </summary>
    /// <remarks>
    /// Some UI elements (for example non-inline keyboard buttons) send plain text messages rather than structured callback data.
    /// In those cases the received plain text should be treated as a command. This method centralizes the translation logic:
    /// - If the text already looks like a command (for example begins with '/'), it should be returned unchanged.
    /// - If the text matches a known button label (for example localized "Back", "Cancel", or "Send Contact"), map it to the
    ///   corresponding internal command name (for example "/back", "/cancel", "/contact").
    /// - If no mapping is found, return the original text so it will be parsed as free-form text by callers.
    ///
    /// The method is intentionally a single extension point for mapping UI labels to command names and is called before
    /// attempting to parse the message into a <see cref="Command"/>.
    /// Implementations should be culture-aware when matching localized labels.
    /// </remarks>
    /// <param name="text">The incoming message text from the user (may be null or whitespace).</param>
    /// <returns>
    /// The transformed text to be passed to <see cref="Command.TryParse(string, out Command?)"/>. By default this returns the
    /// input text unchanged. Add deterministic mappings here when introducing new keyboard labels that must act as commands.
    /// </returns>
    private string ConvertTextToCommandIfNeeded(string text)
    {
        return text;
    }
}
