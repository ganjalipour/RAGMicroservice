using Dot0.TelegramBot.Extensions;
using Dot0.TelegramBot.StateManagement;
using Microsoft.AspNetCore.DataProtection;
using VatanAI.Integration.Bale.BusinessBot.Common;
using VatanAI.Integration.Bale.Common.Data;
using VatanAI.Integration.Bale.Common.Service;
using VatanAI.Shared.Common.Configuration;
using VatanAI.Shared.Common.VatanAIApplication;
using VatanAI.Shared.Grpc.Core;

var thisAssembly = Assembly.GetExecutingAssembly();
var serviceAssembly = typeof(BusinessConfigurationService).Assembly;
var commonAssembly = typeof(BaleDataProtector).Assembly;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;
configuration.AddJsonSettings("global-settings.json", builder.Environment);
var isProduction = builder.Environment.IsProduction();
var services = builder.Services;
var globalConfiguration = builder.Configuration.GetRequiredSection("Global");
var environmentName = builder.Environment.EnvironmentName;

// Add services to the container.

services.AddMemoryCache();
services.AddAppDbContext<BaleDbContext>(configuration);
services.AddMemoryCache();
services.AddHttpClient();
services.AddAppOpenTelemetry(builder, "VAI.Integration.Bale.BusinessBot");
services.RegisterServices(environmentName, [thisAssembly, commonAssembly]);
services.AddControllers(options => options.Filters.Add<BusinessBotExceptionFilter>());
AddGrpcClients();
AddDataProtection();
AddMassTransit();
AddBale();

var app = builder.Build();
app.SetTitle("Bale.BusinessBot");

// Configure the HTTP request pipeline.
app.MapControllers();

app.Run();

void AddGrpcClients()
{
    services.AddGrpc();
    var coreInternalApiUri = new Uri(globalConfiguration["Grpc:Endpoints:Core"]);
    services.AddGrpcClient<UserGrpcService.UserGrpcServiceClient>(o => o.Address = coreInternalApiUri);
    services.AddGrpcClient<BusinessGrpcService.BusinessGrpcServiceClient>(o => o.Address = coreInternalApiUri);

    var aiInternalApiUri = new Uri(globalConfiguration["Grpc:Endpoints:Integration.Ai2"]);
    services.AddGrpcClient<VatanAI.Shared.Grpc.Integrations.AI2.Conversation.ConversationClient>(o => o.Address = aiInternalApiUri);
}

void AddDataProtection()
{
    builder.Services.AddDataProtection()
        .SetApplicationName("Integration.Bale")
        .PersistKeysToDbContext<BaleDbContext>();
}

void AddMassTransit()
{
    var section = globalConfiguration.GetSection("RabbitMq");
    services.AddMassTransit(x =>
    {
        x.SetEndpointNameFormatter(new DefaultEndpointNameFormatter(true));
        x.UsingRabbitMq((context, cfg) =>
        {
            cfg.Host(section["Host"], "/", h =>
            {
                h.Username(section["Username"]);
                h.Password(section["Password"]);
            });

            cfg.ConfigureEndpoints(context);
        });
    });
}


void AddBale()
{
    services.AddSingleton<ChatStateManager>();
    services.AddTelegram(options =>
    {
        options.ApiEndpoint = "https://tapi.bale.ai";
        options.UsePolling = !isProduction;
    });
}