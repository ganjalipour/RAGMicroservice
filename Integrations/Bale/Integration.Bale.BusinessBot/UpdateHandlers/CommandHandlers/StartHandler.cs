namespace Integration.Bale.BusinessBot.UpdateHandlers.CommandHandlers;

using Dot0.TelegramBot;
using Dot0.TelegramBot.Keyboard;
using System.Collections;
using Telegram.Bot;
using Telegram.Bot.Types.ReplyMarkups;
using VatanAI.Integration.Bale.Common.Data;
using VatanAI.Shared.Common.Telegram;
using VatanAI.Shared.Common.VatanAIApplication.Enums;
using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;
using VatanAI.Shared.Grpc.Core;
using VatanAI.Shared.Grpc.Core.Common.Messages;

[AutoRegister("UpdateHandler[/start]", ServiceInterface = typeof(UpdateHandler))]
public class StartHandler(BaleDbContext db, BusinessGrpcService.BusinessGrpcServiceClient businessGrpcService)
    : BusinessBotUpdateHandler
{
    public override async Task HandleAsync()
    {
        // Update conuters
        var businessConfiguration = await db.BusinessConfigurations.SingleAsync(x => x.BusinessId == Context.BusinessId);
        businessConfiguration.BotVisits++;
        await db.SaveChangesAsync();

        var biz = await businessGrpcService.GetBusinessWithAllDataItemsAsync(new() { BusinessId = Context.BusinessId });
        var about = GetDataItem(biz, BusinessDataItemType.About);

        // Create message
        var sb = new StringBuilder();
        sb.AppendLine($" *{biz.Name}* ");
        sb.AppendLineIfNotNull(biz.Headline, x => $"{x}");
        sb.AppendLineIfNotNull(about, x => $"\n*درباره ما:* \n{x}");
        AppendContacts(biz.Contacts, sb);
        AppendSocialNetworks(biz.SocialNetworks, sb);
        AppendLocation(biz.Location, sb);
        AppendAi(biz, sb);

        // Keyboard
        var replyMarkup = GetKeyboardButtons(biz);


        if (Context.Update.CallbackQuery != null)
        {
            await Context.BusinessBot.EditMessageText(
                chatId: Context.Update.GetChatId(),
                messageId: Context.Update.CallbackQuery!.Message!.MessageId,
                text: sb.ToString(),
                replyMarkup: replyMarkup);
        }
        else
        {
            await Context.BusinessBot.SendMessage(Context.Update.GetChatId(), sb.ToString(), replyMarkup: replyMarkup);
        }
    }



    void AppendContacts(BusinessContactsMessage contacts, StringBuilder sb)
    {
        var items = new string[] {
            contacts.Email,
            contacts.MobileNumber,
            contacts.PrimaryPhone,
            contacts.SecondaryPhone,
            contacts.Website,
        };

        var noData = items.All(x => string.IsNullOrWhiteSpace(x));
        if (noData) return;

        sb.AppendLine();
        sb.AppendLine("*اطلاعات تماس*");
        sb.AppendLineIfNotNull(contacts.MobileNumber, x => $"موبایل: {x}");
        sb.AppendLineIfNotNull(contacts.PrimaryPhone, x => $"تلفن: {x}");
        sb.AppendLineIfNotNull(contacts.SecondaryPhone, x => $"تلفن دوم: {x}");
        sb.AppendLineIfNotNull(contacts.Email, x => $"ایمیل: {x}");
        sb.AppendLineIfNotNull(contacts.Website, x => $"وبسایت: {x}");
    }

    void AppendLocation(BusinessLocationMessage location, StringBuilder sb)
    {
        var hasCoordinates = location.Longitude.HasValue && location.Latitude.HasValue;

        if (!string.IsNullOrWhiteSpace(location.Address))
        {
            sb.AppendLine();
            sb.AppendLine("*آدرس:*");
            sb.AppendLine(location.Address);
        }
    }


    void AppendSocialNetworks(BusinessSocialNetworksMessage socialNetworks, StringBuilder sb)
    {
        var items = new string[] {
            socialNetworks.BaleChannel,
            socialNetworks.BaleSupport,
            socialNetworks.Instagram,
            socialNetworks.LinkedIn,
            socialNetworks.TelegramChannel,
            socialNetworks.TelegramSupport,
            socialNetworks.WhatsAppChannel,
            socialNetworks.WhatsAppSupport,
            socialNetworks.X,
            socialNetworks.YouTube,
        };

        var noData = items.All(x => string.IsNullOrWhiteSpace(x));
        if (noData) return;

        sb.AppendLine();
        sb.AppendLine("*شبکه‌های اجتماعی:*");
        sb.AppendLineIfNotNull(socialNetworks.BaleChannel, x => $"کانال بله: @{x}");
        sb.AppendLineIfNotNull(socialNetworks.BaleSupport, x => $"پشتیبانی بله: @{x}");
        sb.AppendLineIfNotNull(socialNetworks.Instagram, x => $"اینستاگرام: {x}");
        sb.AppendLineIfNotNull(socialNetworks.LinkedIn, x => $"لینکدین: {x}");
        sb.AppendLineIfNotNull(socialNetworks.TelegramChannel, x => $"کانال تلگرام: {x}");
        sb.AppendLineIfNotNull(socialNetworks.TelegramSupport, x => $"پشتیبانی تلگرام: {x}");
        sb.AppendLineIfNotNull(socialNetworks.WhatsAppChannel, x => $"کانال واتساپ: {x}");
        sb.AppendLineIfNotNull(socialNetworks.WhatsAppSupport, x => $"پشتیبانی واتساپ: {x}");
        sb.AppendLineIfNotNull(socialNetworks.X, x => $":توییتر (X): {x}");
        sb.AppendLineIfNotNull(socialNetworks.YouTube, x => $"یوتیوب: {x}");
    }

    private void AppendAi(BusinessMessage2 biz, StringBuilder sb)
    {
        if (biz.Subscription.IsAiFeatureAvailable)
        {
            sb.AppendLine();
            sb.AppendLine("*✨ سوالی دارید؟*");
            sb.AppendLine("اگر سوالی درباره محصولات یا خدمات دارید همینجا بنویسد و ارسال کنید.");
        }
    }

    private InlineKeyboardButton[][] GetKeyboardButtons(BusinessMessage2 biz)
    {
        var buttons = new List<InlineKeyboardButton>();

        var about = GetDataItem(biz, BusinessDataItemType.About);
        var services = GetDataItem(biz, BusinessDataItemType.Services);
        var Products = GetDataItem(biz, BusinessDataItemType.Products);
        var termsAndConditions = GetDataItem(biz, BusinessDataItemType.TermsAndConditions);
        var cancellationPolicy = GetDataItem(biz, BusinessDataItemType.CancellationPolicy);
        var privacyPolicy = GetDataItem(biz, BusinessDataItemType.PrivacyPolicy);
        var deliveryPolicy = GetDataItem(biz, BusinessDataItemType.DeliveryPolicy);

        //if (!string.IsNullOrWhiteSpace(services))
        //{
        //    buttons.Add(new("کالا و محصولات")
        //    {
        //        CallbackData = new Command("/products").Serialize(),
        //    });
        //}

        //if (!string.IsNullOrWhiteSpace(services))
        //{
        //    buttons.Add(new("خدمات")
        //    {
        //        CallbackData = new Command("/services").Serialize(),
        //    });
        //}

        //if (!string.IsNullOrWhiteSpace(deliveryPolicy))
        //{
        //    buttons.Add(new("ارسال کالا")
        //    {
        //        CallbackData = new Command("/delivery_policy").Serialize(),
        //    });
        //}

        //if (!string.IsNullOrWhiteSpace(cancellationPolicy))
        //{
        //    buttons.Add(new("لغو سفارش")
        //    {
        //        CallbackData = new Command("/cancellation_policy").Serialize(),
        //    });
        //}

        //if (!string.IsNullOrWhiteSpace(privacyPolicy))
        //{
        //    buttons.Add(new("حریم شخصی")
        //    {
        //        CallbackData = new Command("/privacy_policy").Serialize(),
        //    });
        //}

        //if (!string.IsNullOrWhiteSpace(termsAndConditions))
        //{
        //    buttons.Add(new("قوانین و مقررات")
        //    {
        //        CallbackData = new Command("/terms").Serialize(),
        //    });
        //}

        if (biz.Subscription.IsAiFeatureAvailable)
        {
            buttons.Add(new("✨ دستیار هوش مصنوعی")
            {
                CallbackData = new Command("/ai").Serialize(),
            });
        }

        var hasLocation = biz.Location.Longitude.HasValue && biz.Location.Latitude.HasValue;
        if (hasLocation)
        {
            buttons.Add(new("آدرس روی نقشه")
            {
                CallbackData = new Command("/location").Serialize(),
            });
        }

        return buttons.Chunk(1).ToArray();
    }

    private string? GetDataItem(BusinessMessage2 business, BusinessDataItemType businessDataItem)
    {
        return business.BusinessDataItems.SingleOrDefault(x => x.Type == (int)businessDataItem)?.Value;
    }
}
