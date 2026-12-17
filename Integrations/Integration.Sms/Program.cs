using VatanAI.Shared.Common.VatanAIApplication.Mvc;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var configuration = builder.Configuration;
var publicApiAssembly = Assembly.GetExecutingAssembly();

services.AddAppControllers();
AddGrpcClients();
AddAutoMapper();
AddMassTransit();
AddApplicationServices();
//services.AddJwtAuthentication();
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
app.Run();


void AddGrpcClients()
{
    var billingAddress = new Uri(configuration["Grpc:BillingInternalAPIAddress"]);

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
    //services.RegisterServices(builder.Environment.EnvironmentName, [
    //    serviceAssembly,
    //    publicApiAssembly,
    //]);
}

void AddAutoMapper()
{
    //services.AddAutoMapper((c) => { }, publicApiAssembly, serviceAssembly);
}