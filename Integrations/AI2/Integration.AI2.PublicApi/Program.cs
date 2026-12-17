using VatanAI.Integration.AI2.Service.DocumentParser;
using VatanAI.Integrations.AI2.Data;
using VatanAI.Shared.Common.Configuration;
using VatanAI.Shared.Common.Data;
using VatanAI.Shared.Common.VatanAIApplication.Authentication;
using VatanAI.Shared.Common.VatanAIApplication.Mvc;
using VatanAI.Shared.Grpc.Core.Subscription;

var thisAssembly = Assembly.GetExecutingAssembly();
var serviceAssembly = typeof(DocumentService).Assembly;
var parserAssembly = typeof(AIModelBasedParser).Assembly;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;
var services = builder.Services;
builder.Configuration.AddJsonSettings("global-settings.json", builder.Environment);
var globalConfiguration = builder.Configuration.GetRequiredSection("Global");

// Add services to the container.
services.AddAppControllers();
services.AddAppDbContext<AI2DbContext>(configuration);
services.AddAppJwtAuthentication(configuration);
services.AddAppAutoMapper(serviceAssembly, thisAssembly);
services.AddAppOpenTelemetry(builder, "VAI.Integration.AI2.PublicApi");
services.AddAppObjectStore(configuration);
services.RegisterServices(builder.Environment.EnvironmentName, [
    thisAssembly, serviceAssembly, parserAssembly
]);
AddGrpcClients();
AddMassTransit();

// Build
var app = builder.Build();
app.SetTitle("AI.PublicApi");

await app.MigrateDatabaseAsync<AI2DbContext>();

// Configure the HTTP request pipeline.
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

void AddMassTransit()
{
    var section = globalConfiguration.GetSection("RabbitMq");
    services.AddMassTransit(x =>
    {
        x.SetEndpointNameFormatter(new KebabCaseEndpointNameFormatter(true));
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
}
