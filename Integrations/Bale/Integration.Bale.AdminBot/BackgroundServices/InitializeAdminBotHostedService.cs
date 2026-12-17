using Dot0.TelegramBot.Listener;
using Telegram.Bot;
namespace VatanAI.Integration.Bale.PlatformBot.BackgroundServices;

/// <summary>
/// A hosted service that initializes the Bale admin bot update listener.
/// </summary>
public class InitializeAdminBotHostedService(
    IHostEnvironment environment,
    IConfiguration configuration,
    TelegramBotClient platformBotClient,
    ITelegramBotUpdateListener updateListener) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var usePolling = bool.Parse(configuration["Bots:UsePolling"]);
        if (environment.IsProduction() && usePolling)
        {
            throw new InvalidOperationException("Polling cannot be used in the Production.");
        }

        var listenUrl = configuration["Bots:AdminBot:UpdateListenUrl"]!;
        var urlSecurityToken = configuration["Bots:AdminBot:UrlSecurityToken"];
        var listenUrlWithSecurityToken = $"{listenUrl.TrimEnd('/')}?st={urlSecurityToken}";

        await updateListener.StartListenAsync(platformBotClient, listenUrlWithSecurityToken);
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}