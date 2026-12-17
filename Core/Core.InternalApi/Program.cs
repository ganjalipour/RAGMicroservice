using VatanAI.Core.InternalApi.Endpoints;
using VatanAI.Shared.Common.Configuration;
using VatanAI.Shared.Common.VatanAIApplication;
using VatanAI.Shared.Grpc.Extensions;

var thisAssembly = Assembly.GetExecutingAssembly();
var sharedCommonAssembly = typeof(ID).Assembly;
var coreDataAssembly = typeof(CoreDbContext).Assembly;
var coreServiceAssembly = typeof(CoreServiceBase<>).Assembly;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonSettings("global-settings.json", builder.Environment);
var configuration = builder.Configuration;
var globalConfiguration = builder.Configuration.GetRequiredSection("Global");
var services = builder.Services;

// Add services to the container.

AddMassTransit();
services.AddAppDbContext<CoreDbContext>(configuration);
services.AddAppAutoMapper(coreServiceAssembly, thisAssembly, sharedCommonAssembly);
services.AddAppObjectStore(configuration);
services.AddAppOpenTelemetry(builder, "VAI.Core.InternalApi");
services.AddLocalization();
services.AddAppGrpc();
services.RegisterServices(builder.Environment.EnvironmentName, [
    sharedCommonAssembly, coreDataAssembly, coreServiceAssembly, thisAssembly,
]);


var app = builder.Build();
app.SetTitle("Core.InternalApi");

// Configure the HTTP request pipeline.
app.MapGet("/", () => "OK");
MapGrpcEndpoints();

app.Run();


void AddMassTransit()
{
    var section = globalConfiguration.GetSection("RabbitMq");
    services.AddMassTransit(x =>
    {
        // elided...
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


void MapGrpcEndpoints()
{
    app.MapGrpcService<IntegrationInstanceEndpoint>();
    app.MapGrpcService<UserGrpcEndpoint>();
    app.MapGrpcService<BusinessGrpcEndpoint>();
    app.MapGrpcService<BusinessMemberGrpcEndpoint>();
    app.MapGrpcService<SubscriptionGrpcEndpoint>();
    app.MapGrpcService<DocumentGrpcEndpoint>();
    app.MapGrpcService<SignUpGrpcEndpoint>();
    app.MapGrpcService<PlanGrpcEndpoint>();
}
