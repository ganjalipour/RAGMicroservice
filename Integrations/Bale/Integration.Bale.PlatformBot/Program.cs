using Dot0.TelegramBot.ClientFactory;
using Dot0.TelegramBot.Extensions;
using Dot0.TelegramBot.StateManagement;
using Microsoft.AspNetCore.DataProtection;
using VatanAI.Billing.Worker.EventConsumers;
using VatanAI.Integration.Bale.Common.Data;
using VatanAI.Integration.Bale.PlatformBot.BackgroundServices;
using VatanAI.Integration.Bale.PlatformBot.Common;
using VatanAI.Shared.Common.Configuration;
using VatanAI.Shared.Common.Messaging;
using VatanAI.Shared.Common.VatanAIApplication;
using VatanAI.Shared.Grpc.Core;
using VatanAI.Shared.Grpc.Core.Plan;

var thisAssembly = Assembly.GetExecutingAssembly();
var commonAssembly = typeof(BaleDataProtector).Assembly;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var configuration = builder.Configuration;
var isProduction = builder.Environment.IsProduction();
configuration.AddJsonSettings("global-settings.json", builder.Environment);
var globalConfiguration = builder.Configuration.GetRequiredSection("Global");
var environmentName = builder.Environment.EnvironmentName;

// Add services to the container.
services.AddAppDbContext<BaleDbContext>(configuration);
services.AddAppAutoMapper(thisAssembly, commonAssembly);
services.AddAppObjectStore(configuration);
services.AddMemoryCache();
services.AddHttpClient();
services.AddAppOpenTelemetry(builder, "VAI.Integration.Bale.PltaformBot");
services.RegisterServices(environmentName, [thisAssembly, commonAssembly]);
builder.Services
    .AddDataProtection()
    .SetApplicationName("Integration.Bale")
    .PersistKeysToDbContext<BaleDbContext>();
services.AddControllers(options =>options.Filters.Add<PlatformBotExceptionFilter>());
AddGrpcClients();
AddMassTransit();
AddBaleBot();

var app = builder.Build();
app.SetTitle("Bale.PlatformBot");
await app.MigrateDatabaseAsync<BaleDbContext>();

// Configure the HTTP request pipeline.
app.MapControllers();

app.Run();

void AddGrpcClients()
{
    services.AddGrpc();
    var coreUri = new Uri(globalConfiguration["Grpc:Endpoints:Core"]);
    services.AddGrpcClient<UserGrpcService.UserGrpcServiceClient>(o => o.Address = coreUri);
    services.AddGrpcClient<BusinessMemberGrpcService.BusinessMemberGrpcServiceClient>(o => o.Address = coreUri);
    services.AddGrpcClient<BusinessGrpcService.BusinessGrpcServiceClient>(o => o.Address = coreUri);
    services.AddGrpcClient<DocumentGrpcService.DocumentGrpcServiceClient>(o => o.Address = coreUri);
    services.AddGrpcClient<SignUpGrpcService.SignUpGrpcServiceClient>(o => o.Address = coreUri);
    services.AddGrpcClient<PlanGrpcService.PlanGrpcServiceClient>(o => o.Address = coreUri);
}


void AddMassTransit()
{
    var section = globalConfiguration.GetSection("RabbitMq");

    services.AddMassTransit(x =>
    {
        x.AddConsumer<SubscriptionRenewedEventConsumer>();
        x.AddConsumer<SubscriptionExpiredEventConsumer>();

        x.SetEndpointNameFormatter(new DefaultEndpointNameFormatter(true));
        x.UsingRabbitMq((context, cfg) =>
        {
            cfg.UseConsumeFilter(typeof(MassTransitExceptionFilter<>), context);

            cfg.Host(section["Host"], "/", h =>
            {
                h.Username(section["Username"]);
                h.Password(section["Password"]);
            });

            cfg.ConfigureEndpoints(context);
        });
    });
}

void AddBaleBot()
{
    services.AddSingleton<ChatStateManager>();
    services.AddTelegram(options =>
    {
        options.ApiEndpoint = "https://tapi.bale.ai";
        options.UsePolling = configuration["Bots:UsePolling"] == "True";
    });

    // Add platform bot.
    builder.Services.AddSingleton(serviceProvider =>
    {
        var clientFactory = serviceProvider.GetRequiredService<ITelegramBotClientFactory>();
        var token = configuration["Bots:PlatformBot:Token"];
        var platformBot = clientFactory.CreateBotClient(token);
        return platformBot;
    });

    // Add hosted services
    services.AddHostedService<InitializePlatformBotHostedService>();
}
