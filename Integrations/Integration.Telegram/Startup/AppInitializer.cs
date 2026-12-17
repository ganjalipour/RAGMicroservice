using VatanAI.Integration.Telegram.Common;
using VatanAI.Integration.Telegram.Models;

namespace VatanAI.Integration.Telegram.Startup;

public class AppInitializer(IServiceProvider serviceProvider, TelegramSettings settings, ILogger<AppInitializer> logger) : IHostedService
{
    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        // We should use scoped services within the hosted service.
        using var scope = serviceProvider.CreateScope();

        await SetAdminBotWebhookAsync(scope.ServiceProvider, cancellationToken);
    }

    /// <summary>
    /// Sets the webhook for the admin bot on startup.
    /// Uses BotToken and WebhookUrl from appsettings.json Telegram section.
    /// </summary>
    private async Task SetAdminBotWebhookAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(settings.BotToken) || string.IsNullOrEmpty(settings.WebhookUrl))
        {
            logger.LogWarning("Telegram BotToken or WebhookUrl not configured. Skipping webhook setup.");
            return;
        }

        try
        {
            var botService = serviceProvider.GetRequiredService<ITelegramBotService>();
            await botService.SetWebhookAsync(cancellationToken);
            logger.LogInformation("Admin bot webhook set to {WebhookUrl}", settings.WebhookUrl);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to set admin bot webhook");
        }
    }
}