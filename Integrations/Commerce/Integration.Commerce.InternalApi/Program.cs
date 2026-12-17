using MassTransit;
using Microsoft.EntityFrameworkCore;
using Quartz;
using VatanAI.Integrations.Commerce.Data;
using VatanAI.Integrations.Commerce.InternalApi.Jobs;
using VatanAI.Integrations.Commerce.InternalApi.Services;
using VatanAI.Integrations.Commerce.Service.Services;
using VatanAI.Shared.Grpc.Core;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;
var services = builder.Services;

// Add services to the container.
services.AddGrpc();
AddDbContext();
AddApplicationServices();
AddGrpcClients();
AddMassTransit();
AddQuartzJobs();

var app = builder.Build();

// Configure the HTTP request pipeline.
//app.MapGrpcService<BookingGrpcService>();
//app.MapGrpcService<TimeSlotGrpcService>();
app.MapGrpcService<BookableServiceGrpcService>();
app.MapGet("/", () => "Integration.Commerce is running");

app.Run();

void AddDbContext()
{
    var connectionString = configuration.GetConnectionString("CommerceConnectionString");
    services.AddDbContext<CommerceDbContext>(options =>
        options.UseNpgsql(connectionString));
}

void AddApplicationServices()
{
    services.AddScoped<ServiceCatalogService>();
    services.AddScoped<AppointmentService>();
    //services.AddScoped<AvailabilityService>();
    //services.AddScoped<TimeSlotService>();
}

void AddGrpcClients()
{
    // Core service clients (for integration config and business hours)
    //services.AddGrpcClient<BusinessHoursService.BusinessHoursServiceClient>(o =>
    //{
    //    o.Address = new Uri(configuration["Grpc:CoreInternalAPIAddress"]!);
    //});

    services.AddGrpcClient<IntegrationInstance.IntegrationInstanceClient>(o =>
    {
        o.Address = new Uri(configuration["Grpc:CoreInternalAPIAddress"]!);
    });

    // CRM service client (for customer lookup)
    services.AddGrpcClient<CustomerService.CustomerServiceClient>(o =>
    {
        o.Address = new Uri(configuration["Grpc:CrmInternalAPIAddress"]!);
    });
}

void AddMassTransit()
{
    var rabbitMqHost = configuration["RabbitMQ:Host"];
    var rabbitMqUsername = configuration["RabbitMQ:Username"];
    var rabbitMqPassword = configuration["RabbitMQ:Password"];

    services.AddMassTransit(x =>
    {
        x.UsingRabbitMq((context, cfg) =>
        {
            cfg.Host(rabbitMqHost, "/", h =>
            {
                h.Username(rabbitMqUsername);
                h.Password(rabbitMqPassword);
            });

            cfg.ConfigureEndpoints(context);
        });
    });
}

void AddQuartzJobs()
{
    // Add Quartz scheduler
    services.AddQuartz(q =>
    {
        // Register the appointment reminder job
        var jobKey = new JobKey("appointment-reminder-job");
        q.AddJob<AppointmentReminderJob>(opts => opts.WithIdentity(jobKey));

        // Run every 15 minutes
        q.AddTrigger(opts => opts
            .ForJob(jobKey)
            .WithIdentity("appointment-reminder-trigger")
            .WithCronSchedule("0 */15 * * * ?")); // Every 15 minutes
    });

    // Add the Quartz hosted service
    services.AddQuartzHostedService(q =>
    {
        q.WaitForJobsToComplete = true;
    });
}
