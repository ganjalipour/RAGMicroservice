using MassTransit;
using System.Reflection;
using VatanAI.Integrations.AI2.Data;
using VatanAI.Integrations.AI2.InternalApi.GrpcServices;
using VatanAI.Shared.Common.Configuration;
using VatanAI.Shared.Common.VatanAIApplication;
using VatanAI.Shared.Grpc.Core;
using VatanAI.Shared.Grpc.Core.Subscription;

var thisAssembly = Assembly.GetExecutingAssembly();
var serviceAssembly = typeof(DocumentService).Assembly;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;
var services = builder.Services;
builder.Configuration.AddJsonSettings("global-settings.json", builder.Environment);
var globalConfiguration = builder.Configuration.GetRequiredSection("Global");

// Add services to the container.
services.AddAppDbContext<AI2DbContext>(configuration);
services.AddAppObjectStore(configuration);
services.AddAppOpenTelemetry(builder, "VAI.Integration.AI2.InternalApi");
services.RegisterServices(builder.Environment.EnvironmentName, [
    thisAssembly, serviceAssembly
]);
AddMassTransit();
AddGrpcClients();

var app = builder.Build();
app.SetTitle("AI.InternalApi");

// Configure the HTTP request pipeline.
app.MapGet("/", () => "");
MapGrpcServices();

app.Run();

void MapGrpcServices()
{
    app.MapGrpcService<ConversationGrpcService>();
}

void AddMassTransit()
{
    var section = globalConfiguration.GetSection("RabbitMq");
    services.AddMassTransit(x =>
    {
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

void AddGrpcClients()
{
    var coreEndpoint = new Uri(globalConfiguration["Grpc:Endpoints:Core"]);
    services.AddGrpc();
    services.AddGrpcClient<SubscriptionGrpcService.SubscriptionGrpcServiceClient>(o => o.Address = coreEndpoint);
    services.AddGrpcClient<BusinessGrpcService.BusinessGrpcServiceClient>(o => o.Address = coreEndpoint);
}

