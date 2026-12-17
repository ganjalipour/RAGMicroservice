using System.Text;
using VatanAI.Integration.Bale.Common.Data;
using VatanAI.Integration.Bale.PlatformBot.Common;
using VatanAI.Shared.Events.Core;
namespace VatanAI.Integration.Bale.PlatformBot.UpdateHandlers;

[AutoRegister("UpdateHandler[Message.Document]", ServiceInterface = typeof(UpdateHandler))]
public class DocumentHandler(BaleDbContext db, IPublishEndpoint publishEndpoint) : PlatformBotUpdateHandler
{
    public override async Task HandleAsync()
    {
        var document = Context.Update.Message!.Document!;
        var fileId = document.FileId;

        var chat = await db.PlatformBotChats.SingleOrDefaultAsync(x => x.ChatId == Context.ChatId);

        if (chat == null || chat.BusinessId == null)
        {
            await Context.PlatformBot.DeleteMessage(Context.ChatId!.Value, Context.Update.Message!.Id);
            await Context.PlatformBot.SendMessage(Context.ChatId!.Value, "شما مجاز به ارسال فایل نیستید. لطفاً ابتدا ثبت نام کنید.");
            return;
        }

        if (!await EnsureFileTypeIsAllowed(document.FileName, document.MimeType))
        {
            return;
        }

        if (!await EnsureFileSizeIsAllowed(document.FileSize))
        {
            return;
        }

        // Make the file ready to be downloaded from Bale
        var file = await Context.PlatformBot.GetFile(fileId);

        // Publish event (core microservice will download object and put it in object store)
        var uploadRequest = new DocumentDownloadRequestEvent()
        {
            BusinessId = chat.BusinessId!.Value,
            DownloadUrl = $"https://tapi.bale.ai/file/bot{Context.PlatformBot.Token}/{file.FilePath}",
            DocumentIdentifier = fileId,
            //DocumentType = Enum.Parse<BusinessDocumentType>(type),
            MimeType = document.MimeType!,
            FileName = document.FileName,
            IsProcessedByAI = true,
            IsPublic = false,
        };

        await publishEndpoint.Publish(uploadRequest);

        //
        await Context.PlatformBot.SendMessage(Context.ChatId!.Value, "فایل ارسالی در حال پردازش است. می‌توانید به پنل مدیریت برگردید و وضعیت فایل را در آنجا مشاهده کنید.");
        //await Context.PlatformBot.DeleteMessage(Context.ChatId!.Value, uploadState.ConfirmMessageId);
    }

    private async Task<bool> EnsureFileSizeIsAllowed(long? fileSize)
    {
        const long maxFileSize = 10 * 1024 * 1024; // 10 MB

        if (!fileSize.HasValue)
        {
            await Context.PlatformBot.SendMessage(Context.ChatId!.Value, "حجم فایل ارسالی مشخص نیست.");
            await Context.PlatformBot.DeleteMessage(chatId: Context.ChatId!.Value, messageId: Context.Update.Message!.Id);
            return false;
        }

        if (fileSize > maxFileSize)
        {
            var sb = new StringBuilder();
            sb.AppendLine("❌ فایل قابل پردازش نیست.");
            sb.AppendLine("حجم فایل ارسالی نباید بیشتر از 10 مگابایت باشد.");

            await Context.PlatformBot.SendMessage(Context.ChatId!.Value, sb.ToString());
            await Context.PlatformBot.DeleteMessage(chatId: Context.ChatId!.Value, messageId: Context.Update.Message!.Id);
            return false;
        }

        return true;
    }

    private async Task<bool> EnsureFileTypeIsAllowed(string? fileName, string? mimeType)
    {
        var sb = new StringBuilder();
        sb.AppendLine("❌ فایل قابل پردازش نیست.");
        sb.AppendLine("فایل ارسالی باید یکی از فرمت‌های TXT، PDF، DOC، DOCX، XLS یا XLSX باشد.");

        var allowedFileExtensions = new[] { ".txt", ".pdf", ".doc", ".docx", ".xls", ".xlsx" };

        if (
            string.IsNullOrWhiteSpace(fileName) ||
            string.IsNullOrWhiteSpace(mimeType) ||
            !allowedFileExtensions.Contains(Path.GetExtension(fileName).ToLower())
            )
        {
            await Context.PlatformBot.SendMessage(Context.ChatId!.Value, sb.ToString());
            await Context.PlatformBot.DeleteMessage(chatId: Context.ChatId!.Value, messageId: Context.Update.Message!.Id);
            return false;
        }

        return true;
    }
}
