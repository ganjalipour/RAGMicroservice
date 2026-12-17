namespace VatanAI.Integration.Bale.Common.Service;


using Dot0.TelegramBot.ClientFactory;
using Dot0.TelegramBot.Listener;
using Microsoft.AspNetCore.DataProtection;
using Newtonsoft.Json.Linq;
using RTools_NTS.Util;
using VatanAI.Integration.Bale.Common.App;
using VatanAI.Integration.Bale.Common.Entities;
using VatanAI.Integration.Bale.Common.Service.Models;


[AutoRegister]
public class BusinessConfigurationService : BaleServiceBase<BusinessConfiguration>
{
    private readonly BaleDataProtector baleDataProtector;
    private readonly ITelegramBotUpdateListener telegramBotUpdateListener;
    private readonly ITelegramBotClientFactory telegramBotClientFactory;

    public BusinessConfigurationService(
        IServiceProvider serviceProvider,
        BaleDataProtector baleDataProtector,
        ITelegramBotUpdateListener telegramBotUpdateListener,
        ITelegramBotClientFactory telegramBotClientFactory) : base(serviceProvider)
    {
        this.baleDataProtector = baleDataProtector;
        this.telegramBotUpdateListener = telegramBotUpdateListener;
        this.telegramBotClientFactory = telegramBotClientFactory;
    }

    public async Task<BusinessConfiguration> GetBusinessConfigurationAsync(int businessId)
    {
        return await DbContext.BusinessConfigurations
            .SingleOrDefaultAsync(x => x.BusinessId == businessId);
    }

    public async Task SetupBusinessBotAsync(int businessId, BusinessBotSetupModel model)
    {
        var tokenOrBusinessExist = await DbContext.BusinessConfigurations.AnyAsync(x => x.BotToken == model.Token || x.BusinessId == businessId);
        if (tokenOrBusinessExist)
        {
            throw new BusinessException("امکان ثبت این توکن وجود ندارد");
        }

        await StartListenToUpdatesAsync(businessId, model.Token);
        var config = new BusinessConfiguration(businessId, model.Token, isStarted: true);
        DbContext.BusinessConfigurations.Add(config);
        await DbContext.SaveChangesAsync();
    }

    public async Task StartBusinessBotAsync(int businessId)
    {
        var config = await DbContext.BusinessConfigurations.SingleAsync(x => x.BusinessId == businessId);

        if (config.IsStarted)
        {
            throw new BusinessException("ربات در حال حاضر روشن است");
        }

        config.IsStarted = true;
        config.BotStatusChangedAt = DateTime.UtcNow;
        await DbContext.SaveChangesAsync();
    }

    public async Task StopBusinessBotAsync(int businessId)
    {
        var integrationConfig = await DbContext.BusinessConfigurations.SingleAsync(x => x.BusinessId == businessId);
        var businessBot = telegramBotClientFactory.CreateBotClient(integrationConfig.BotToken);

        //await telegramBotUpdateListener.StopListenAsync(businessBot);
        integrationConfig.IsStarted = false;
        integrationConfig.BotStatusChangedAt = DateTime.UtcNow;
        await DbContext.SaveChangesAsync();
    }

    public async Task UpdateTokenAsync(int businessId, string token)
    {
        await EnsureTokenIsValidAsync(token);

        var config = await DbContext.BusinessConfigurations.SingleAsync(x => x.BusinessId == businessId);
        if (config.IsStarted)
        {
            throw new BusinessException("ابتدا ربات را غیر فعال کنید.");
        }

        var tokenExist = await DbContext.BusinessConfigurations.AnyAsync(x => x.BotToken == token);
        if (tokenExist)
        {
            throw new BusinessException("امکان ثبت این توکن وجود ندارد");
        }

        config.BotToken = token;
        await DbContext.SaveChangesAsync();
    }

    public async Task EnsureTokenIsValidAsync(string botToken)
    {
        try
        {
            var botClient = telegramBotClientFactory.CreateBotClient(botToken);
            var me = await botClient.GetMe();
        }
        catch
        {
            throw new BusinessException("توکن نامعتبر است.");
        }
    }

    private async Task StartListenToUpdatesAsync(int businessId, string botToken)
    {
        var webhookUrl = Configuration["Bots:BusinessBots:UpdateListenUrl"]!;
        var encryptedSecretToken = baleDataProtector.GetBusinessEncryptedSecretToken(businessId, botToken);
        var webhookUrlWithSecret = $"{webhookUrl.TrimEnd('/')}?st={encryptedSecretToken}";
        var businessBot = telegramBotClientFactory.CreateBotClient(botToken);
        await telegramBotUpdateListener.StartListenAsync(businessBot, webhookUrlWithSecret);
    }
}

