using MassTransit;
using Microsoft.AspNetCore.HttpLogging;
using Microsoft.EntityFrameworkCore;
using VatanAI.Integration.WhatsApp.Data;
using VatanAI.Integration.WhatsApp.MessageBroker.Consumers;
using VatanAI.Integration.WhatsApp.Services;
using VatanAI.Shared.Grpc.Core;
using VatanAI.Shared.Grpc.Integrations.AI;
using VatanAI.Shared.Grpc.Integrations.Booking;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;
var services = builder.Services;

// Add controllers
services.AddControllers();

if (builder.Environment.IsDevelopment())
{
    services.AddHttpLogging(options =>
    {
        options.LoggingFields =
            HttpLoggingFields.RequestMethod
            | HttpLoggingFields.RequestPath
            | HttpLoggingFields.ResponseStatusCode;
    });
}

// Configure WhatsApp API settings
services.Configure<WhatsAppApiSettings>(configuration.GetSection("WhatsApp"));

// Add HTTP client for WhatsApp API
services.AddHttpClient<IWhatsAppApiClient, WhatsAppApiClient>();

// Add database context
services.AddDbContext<WhatsAppDbContext>(options =>
    options.UseNpgsql(configuration.GetConnectionString("WhatsApp")));

// Add memory cache for configuration caching
services.AddMemoryCache();

// Register services
services.AddScoped<IWhatsAppConfigService, WhatsAppConfigService>();
services.AddScoped<IWhatsAppBotService, WhatsAppBotService>();
services.AddScoped<IInteractiveMessageService, InteractiveMessageService>();
services.AddScoped<IInboxService, InboxService>();
services.AddSingleton<ISessionTrackingService, SessionTrackingService>();

// Add background services
services.AddHostedService<SessionTimeoutBackgroundService>();

// Configure gRPC clients
services.AddGrpcClient<IntegrationInstance.IntegrationInstanceClient>(o =>
{
    o.Address = new Uri(configuration["GrpcServices:Core"]!);
});

services.AddGrpcClient<CustomerService.CustomerServiceClient>(o =>
{
    o.Address = new Uri(configuration["GrpcServices:Core"]!);
});

services.AddGrpcClient<AIService.AIServiceClient>(o =>
{
    o.Address = new Uri(configuration["GrpcServices:AI"]!);
});

services.AddGrpcClient<ChatHistory.ChatHistoryClient>(o =>
{
    o.Address = new Uri(configuration["GrpcServices:AI"]!);
});

services.AddGrpcClient<BookableServiceGrpc.BookableServiceGrpcClient>(o =>
{
    o.Address = new Uri(configuration["GrpcServices:Commerce"]!);
});

services.AddGrpcClient<TimeSlotService.TimeSlotServiceClient>(o =>
{
    o.Address = new Uri(configuration["GrpcServices:Commerce"]!);
});

// Configure MassTransit with RabbitMQ
services.AddMassTransit(x =>
{
    // Register consumers
    x.AddConsumer<AppointmentReminderConsumer>();
    x.AddConsumer<AppointmentCreatedConsumer>();
    x.AddConsumer<HandOffRequestedConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(configuration["RabbitMQ:Host"], configuration["RabbitMQ:VirtualHost"], h =>
        {
            h.Username(configuration["RabbitMQ:Username"]!);
            h.Password(configuration["RabbitMQ:Password"]!);
        });

        // Configure receive endpoints
        cfg.ReceiveEndpoint("whatsapp-appointment-reminders", e =>
        {
            e.ConfigureConsumer<AppointmentReminderConsumer>(context);
            e.UseMessageRetry(r => r.Intervals(100, 500, 1000, 5000));
        });

        cfg.ReceiveEndpoint("whatsapp-appointment-created", e =>
        {
            e.ConfigureConsumer<AppointmentCreatedConsumer>(context);
            e.UseMessageRetry(r => r.Intervals(100, 500, 1000));
        });

        cfg.ReceiveEndpoint("whatsapp-handoff-requests", e =>
        {
            e.ConfigureConsumer<HandOffRequestedConsumer>(context);
            e.UseMessageRetry(r => r.Intervals(100, 500, 1000));
        });

        cfg.ConfigureEndpoints(context);
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
//if (app.Environment.IsDevelopment())
//{
//    app.UseHttpLogging();
//}

app.UseAuthorization();
app.MapControllers();

// Run database migrations on startup (development only)
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<WhatsAppDbContext>();
    try
    {
        await db.Database.MigrateAsync();
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogWarning(ex, "Database migration failed - database may not be ready yet");
    }
}

app.Run();
