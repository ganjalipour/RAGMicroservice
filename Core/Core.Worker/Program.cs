using VatanAI.Core.Service.Common;
using VatanAI.Core.Worker.Consumers;
using VatanAI.Shared.Common.Configuration;
using VatanAI.Shared.Common.Messaging;
using VatanAI.Shared.Common.VatanAIApplication;

var thisAssembly = Assembly.GetExecutingAssembly();
var serviceAssembly = typeof(CoreServiceBase<>).Assembly;

var builder = Host.CreateApplicationBuilder(args);
var services = builder.Services;
var configuration = builder.Configuration;
configuration.AddJsonSettings("global-settings.json", builder.Environment);
var globalConfiguration = builder.Configuration.GetRequiredSection("Global");
var connectionString = configuration.GetConnectionString("AppConnectionString");

services.RegisterServices(builder.Environment.EnvironmentName, [
    thisAssembly, serviceAssembly
]);
services.AddAppDbContext<CoreDbContext>(configuration);
services.AddAppAutoMapper(thisAssembly);
services.AddAppObjectStore(configuration);
services.AddHttpClient();
services.AddAppOpenTelemetry(builder, "VAI.Core.Worker");

AddMassTransit();

var app = builder.Build();
app.SetTitle("Core.Worker");

app.Run();

void AddMassTransit()
{
    var section = globalConfiguration.GetSection("RabbitMq");
    services.AddMassTransit(x =>
    {
        x.AddConsumer<OperationCompletedEventConsumer>();
        x.AddConsumer<PaymentSucceededEventConsumer>();
        x.AddConsumer<DocumentDownloadRequestEventConsumer>();

        x.SetEndpointNameFormatter(new DefaultEndpointNameFormatter(true));
        x.UsingRabbitMq((context, cfg) =>
        {

            cfg.UseMessageRetry(r => r.Interval(5, TimeSpan.FromMinutes(1)));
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
