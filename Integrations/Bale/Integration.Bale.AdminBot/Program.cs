using Dot0.TelegramBot.ClientFactory;
using Dot0.TelegramBot.Extensions;
using Dot0.TelegramBot.StateManagement;
using Microsoft.AspNetCore.DataProtection;
using VatanAI.Integration.Bale.AdminBot.Common;
using VatanAI.Integration.Bale.AdminBot.Consumers;
using VatanAI.Integration.Bale.Common.Data;
using VatanAI.Integration.Bale.PlatformBot.BackgroundServices;
using VatanAI.Shared.Common.Configuration;
using VatanAI.Shared.Common.Messaging;
using VatanAI.Shared.Common.VatanAIApplication;
using VatanAI.Shared.Grpc.Core;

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
services.AddMemoryCache();
services.AddHttpClient();
services.AddAppAutoMapper(thisAssembly, commonAssembly);
services.RegisterServices(environmentName, [thisAssembly, commonAssembly]);
builder.Services
    .AddDataProtection()
    .SetApplicationName("Integration.Bale")
    .PersistKeysToDbContext<BaleDbContext>();
services.AddControllers(options =>options.Filters.Add<AdminBotExceptionFilter>());
AddBaleBot();
AddMassTransit();
AddGrpcClients();

var app = builder.Build();
app.SetTitle("Bale.AdminBot");

// Configure the HTTP request pipeline.
app.MapControllers();
app.Run();

void AddMassTransit()
{
    var section = globalConfiguration.GetSection("RabbitMq");

    services.AddMassTransit(x =>
    {
        x.AddConsumer<BusinessCreatedEventConsumer>();
        x.AddConsumer<BusinessSetupCompletedEventConsumer>();
        x.AddConsumer<PaymentSucceededEventConsumer>();
        x.AddConsumer<UserStartedBalePlatformBotEventConsumer>();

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

    // Add admin bot.
    builder.Services.AddSingleton(serviceProvider =>
    {
        var clientFactory = serviceProvider.GetRequiredService<ITelegramBotClientFactory>();
        var token = configuration["Bots:AdminBot:Token"];
        var adminBot = clientFactory.CreateBotClient(token);
        return adminBot;
    });

    // Add hosted services
    services.AddHostedService<InitializeAdminBotHostedService>();
}

void AddGrpcClients()
{
    services.AddGrpc();
    var coreUri = new Uri(globalConfiguration["Grpc:Endpoints:Core"]);
    services.AddGrpcClient<UserGrpcService.UserGrpcServiceClient>(o => o.Address = coreUri);
    services.AddGrpcClient<SignUpGrpcService.SignUpGrpcServiceClient>(o => o.Address = coreUri);
}