using MassTransit;
using System.Reflection;
using VatanAI.Integration.AI2.Worker.EventConsumers.Business;
using VatanAI.Integrations.AI2.Data;
using VatanAI.Shared.Common.Configuration;
using VatanAI.Shared.Common.Messaging;
using VatanAI.Shared.Common.VatanAIApplication;
using VatanAI.Shared.Grpc.Core.Subscription;
using VatanAI.Shared.Grpc.Core;

var thisAssembly = Assembly.GetExecutingAssembly();
var serviceassembly = typeof(DocumentService).Assembly;

var builder = Host.CreateApplicationBuilder(args);
var configuration = builder.Configuration;
var services = builder.Services;
builder.Configuration.AddJsonSettings("global-settings.json", builder.Environment);
var globalConfiguration = builder.Configuration.GetRequiredSection("Global");
var environmentName = builder.Environment.EnvironmentName;

services.AddAppDbContext<AI2DbContext>(configuration);
services.RegisterServices(environmentName, [thisAssembly, serviceassembly]);
services.AddAppObjectStore(configuration);
services.AddAppOpenTelemetry(builder, "VAI.Integration.AI2.Worker");
AddGrpcClients();
AddMassTransit();

var app = builder.Build();
app.SetTitle("AI.Worker");

app.Run();

void AddMassTransit()
{
    var section = globalConfiguration.GetSection("RabbitMq");
    services.AddMassTransit(x =>
    {
        x.AddConsumer<BusinessBasicInfoUpdatedEventConsumer>();
        x.AddConsumer<BusinessLocationUpdatedEventConsumer>();
        x.AddConsumer<BusinessSetupCompletedEventConsumer>();
        x.AddConsumer<BusinessLocationCoordinatesUpdatedEventConsumer>();
        x.AddConsumer<BusinessDataItemUpdatedEventConsumer>();
        x.AddConsumer<BusinessSocialNetworksUpdatedEventConsumer>();
        x.AddConsumer<BusinessContactsUpdatedEventConsumer>();
        x.AddConsumer<AISetupDoneEventConsumer>();
        x.AddConsumer<BusinessDocumentUploadEventConsumer>();
        x.AddConsumer<BusinessDocumentDeletedEventConsumer>();

        x.SetEndpointNameFormatter(new DefaultEndpointNameFormatter(true));
        x.UsingRabbitMq((context, cfg) =>
        {
            cfg.UseMessageRetry(r => r.Interval(3, TimeSpan.FromSeconds(5)));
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

void AddGrpcClients()
{
    var coreEndpoint = new Uri(globalConfiguration["Grpc:Endpoints:Core"]);
    services.AddGrpc();
    services.AddGrpcClient<SubscriptionGrpcService.SubscriptionGrpcServiceClient>(o => o.Address = coreEndpoint);
    services.AddGrpcClient<BusinessGrpcService.BusinessGrpcServiceClient>(o => o.Address = coreEndpoint);
}