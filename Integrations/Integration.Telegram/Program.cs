using Telegram.Bot;
using VatanAI.Integration.Telegram.Common;
using VatanAI.Integration.Telegram.Models;
using VatanAI.Integration.Telegram.Startup;
using VatanAI.Shared.Common.VatanAIApplication;
using VatanAI.Shared.Grpc.Core;
using VatanAI.Shared.Grpc.Integrations.AI;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var configuration = builder.Configuration;

AddGrpcClients();
AddControllers();
AddTelegram();
AddMassTransit();
AddHttpClient();
AddObjectStorage();
builder.Services.AddTemplateEngine();
//builder.Services.AddOpenApi();
builder.Services.AddHostedService<AppInitializer>();

var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.MapOpenApi();
//}
//app.UseHttpsRedirection(); // Disabled. We should be strictly using HTTPs via reverse proxy
app.UseAuthorization(); // We should implement authorization filters for controllers
app.MapControllers();

app.Run();

void AddGrpcClients()
{
    var coreUrl = configuration["GrpcServices:Core"] ?? "http://core:80";
    var aiUrl = configuration["GrpcServices:AI"] ?? "http://ai:8080";

    builder.Services.AddGrpcClient<IntegrationInstance.IntegrationInstanceClient>(o =>
    {
        o.Address = new Uri(coreUrl);
    });

    builder.Services.AddGrpcClient<ChatHistory.ChatHistoryClient>(o =>
    {
        o.Address = new Uri(aiUrl);
    });

    builder.Services.AddGrpcClient<AIService.AIServiceClient>(o =>
    {
        o.Address = new Uri(aiUrl);
    });
}

void AddControllers()
{
    builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Configure System.Text.Json for Telegram Bot API
        Telegram.Bot.JsonBotAPI.Configure(options.JsonSerializerOptions);
    });
}

void AddTelegram()
{
    builder.Services.AddScoped<ITelegramBotService, TelegramBotService>();
    builder.Services.AddScoped<ITelegramConfigService, TelegramConfigService>();

    // Session tracking for lead capture
    builder.Services.AddSingleton<ISessionTrackingService, SessionTrackingService>();
    builder.Services.AddHostedService<SessionTimeoutBackgroundService>();

    var telegramSettings = configuration.GetSection(TelegramSettings.SectionName).Get<TelegramSettings>()
    ?? throw new InvalidOperationException("Telegram settings are not configured");
    builder.Services.AddSingleton(telegramSettings);
}

void AddObjectStorage()
{
    var section = configuration.GetSection("ObjectStorage");

    services.AddAppObjectStore(configuration);
}

void AddMassTransit()
{
    var endpoint = configuration["MessageBroker:RabbitMq:Host"];
    var username = configuration["MessageBroker:RabbitMq:Username"];
    var password = configuration["MessageBroker:RabbitMq:Password"];

    if (string.IsNullOrEmpty(endpoint) || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
    {
        throw new InvalidOperationException("RabbitMQ settings are not configured");
    }

    services.AddMassTransit(x =>
    {
        x.AddConsumers(typeof(Program).Assembly);

        x.UsingRabbitMq((context, cfg) =>
        {
            cfg.Host(endpoint, "/", h =>
            {
                h.Username(username);
                h.Password(password);
            });

            cfg.ConfigureEndpoints(context);
        });
    });
}

void AddHttpClient()
{
    builder.Services.AddHttpClient("telegram")
    .AddTypedClient<ITelegramBotClient>((httpClient, sp) =>
    {
        var settings = sp.GetRequiredService<TelegramSettings>();
        return new TelegramBotClient(settings.BotToken, httpClient);
    });
}
