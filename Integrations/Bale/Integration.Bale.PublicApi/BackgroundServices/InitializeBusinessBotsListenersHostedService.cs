using Dot0.TelegramBot.ClientFactory;
using Dot0.TelegramBot.Listener;
using VatanAI.Integration.Bale.Common.App;
using VatanAI.Integration.Bale.Common.Data;
namespace Integration.Bale.PublicApi.BackgroundServices;

/// <summary>
/// A hosted service that initializes the Bale bot update listeners.
/// </summary>
public class InitializeBusinessBotsListenersHostedService(
    IServiceScopeFactory scopeFactory,
    IHostEnvironment environment,
    ITelegramBotClientFactory telegramBotClientFactory,
    IConfiguration configuration,
    BaleDataProtector baleDataProtector,
    ITelegramBotUpdateListener updateListener) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var usePolling = bool.Parse(configuration["Bots:UsePolling"]);

        if (usePolling)
        {
            if (environment.IsProduction())
            {
                throw new InvalidOperationException("Polling cannot be used in the Production.");
            }

            await StartBusinessBotUpdateListeners();
        }
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }


    private async Task StartBusinessBotUpdateListeners()
    {
        var webhookUrl = configuration["Bots:BusinessBots:UpdateListenUrl"]!;

        /// Note: IHostedService instances are registered as singletons. So we need to create a scope to get the DbContext instance.
        using var scope = scopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<BaleDbContext>();
        var integrationConfigurations = await dbContext.BusinessConfigurations
            //.Where(x => x.IsStarted)
            .ToListAsync();

        foreach (var item in integrationConfigurations)
        {
            var businessBotClient = telegramBotClientFactory.CreateBotClient(item.BotToken);
            var secret = baleDataProtector.GetBusinessEncryptedSecretToken(item.BusinessId, item.BotToken);
            var webhookUrlWithSecret = $"{webhookUrl.TrimEnd('/')}?st={secret}";

            await updateListener.StartListenAsync(businessBotClient, webhookUrlWithSecret);
        }
    }
}