namespace VatanAI.Shared.Common.VatanAIApplication;

using Amazon.Runtime;
using Amazon.S3;
using global::VatanAI.Shared.Common.ObjectStorage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OpenTelemetry.Logs;
using OpenTelemetry.Resources;
using System.Reflection;

public static class GeneralIServiceCollectionExtensions
{
    public static void AddAppOpenTelemetry(
        this IServiceCollection services, IHostApplicationBuilder builder, string serviceName, string? serviceVersion = null)
    {
        var seqEndpoint = builder.Configuration["Global:Observability:Seq:EndPoint"];

        var resourceBuilder = ResourceBuilder
            .CreateDefault()
            .AddService(
                serviceName: serviceName,
                serviceVersion: serviceVersion
        );


        builder.Logging.ClearProviders();
        builder.Logging.AddConsole();

        builder.Logging.AddOpenTelemetry(options =>
        {
            options.SetResourceBuilder(resourceBuilder);
            options.IncludeFormattedMessage = true;
            options.IncludeScopes = true;
            options.ParseStateValues = true;
            options.AddOtlpExporter(exporter =>
            {
                //exporter.Endpoint = new Uri("http://seq:5341/ingest/otlp");
                exporter.Endpoint = new Uri(seqEndpoint);
                exporter.Protocol = OpenTelemetry.Exporter.OtlpExportProtocol.HttpProtobuf;
            });
        });
    }


    public static void AddAppDbContext<T>(this IServiceCollection services, IConfiguration configuration) where T : DbContext
    {
        var connectionString = configuration.GetConnectionString("AppConnectionString");

        services.AddDbContext<T>(options =>
        {
            options.UseNpgsql(connectionString, o =>
            {
                o.UseNetTopologySuite();
                o.UseVector();
            });
        });
    }

    public static void AddAppObjectStore(this IServiceCollection services, IConfiguration configuration)
    {
        var os = configuration.GetSection("Global:ObjectStorage");

        var credentials = new BasicAWSCredentials(os["AccessKey"], os["SecretKey"]);
        var s3Config = new AmazonS3Config
        {
            ServiceURL = os["Endpoint"],
            ForcePathStyle = true,
            UseHttp = true,
        };

        // Temp, will be removeed
        services.AddSingleton(new ObjectStorageService("", "", ""));

        var s3Client = new AmazonS3Client(credentials, s3Config);

        services.AddSingleton<IAmazonS3>(s3Client);
    }

    public static void AddAppAutoMapper(this IServiceCollection services, params Assembly[] assemblies)
    {
        services.AddAutoMapper((c) => { }, assemblies);
    }


}