using MassTransit;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using VatanAI.Integration.Email.Providers;
using VatanAI.Integration.Email.Services;
using VatanAI.Shared.Common.VatanAIApplication.Authentication;
using VatanAI.Shared.Common.VatanAIApplication.Mvc;
using VatanAI.Shared.Grpc.Core;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var configuration = builder.Configuration;
var publicApiAssembly = Assembly.GetExecutingAssembly();

// Configure Kestrel for HTTP/2 (required for gRPC)
builder.WebHost.ConfigureKestrel(options =>
{
    // Listen on port 8080 with HTTP/2 support
    options.ListenAnyIP(8080, listenOptions =>
    {
        listenOptions.Protocols = HttpProtocols.Http2;
    });
});

services.AddAppControllers();
services.AddGrpc();
AddGrpcClients();
AddAutoMapper();
AddMassTransit();
AddApplicationServices();
services.AddAppJwtAuthentication(configuration);
//services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.MapOpenApi();
//}
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.MapGrpcService<EmailGrpcService>();

app.Run();


void AddGrpcClients()
{
    //var billingAddress = new Uri(configuration["Grpc:BillingInternalAPIAddress"]);
    var coreAddress = new Uri(configuration["Grpc:CoreInternalAPIAddress"]);

    services.AddGrpcClient<IntegrationInstance.IntegrationInstanceClient>(o =>
    {
        o.Address = coreAddress;
    });
}

void AddMassTransit()
{
    var endpoint = configuration["MessageBroker:RabbitMq:Host"];
    var username = configuration["MessageBroker:RabbitMq:Username"];
    var password = configuration["MessageBroker:RabbitMq:Password"];

    services.AddMassTransit(x =>
    {
        // elided...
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

void AddApplicationServices()
{
    services.RegisterServices(builder.Environment.EnvironmentName, [
        publicApiAssembly,
    ]);

    // Register email sender - change implementation here to switch providers
    // Options: SendGridEmailSender, SmtpEmailSender (future), etc.
    services.AddSingleton<IEmailSender, SendGridEmailSender>();
}

void AddAutoMapper()
{
    services.AddAutoMapper((c) => { }, publicApiAssembly);
}