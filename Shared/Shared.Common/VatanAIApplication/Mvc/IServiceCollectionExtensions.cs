using System.Text.Json.Serialization;
using VatanAI.Core.Common.Text.Json;
namespace VatanAI.Shared.Common.VatanAIApplication.Mvc;

public static class IServiceCollectionExtensions
{
    public static void AddAppControllers(this IServiceCollection services)
    {
        services.AddControllers(options =>
        {
            //options.Filters.Add<CacheBinderFilter>();
            options.Filters.Add<AppExceptionFilter>();
        }).AddJsonOptions(options =>
        {
            var enumConverter = new JsonStringEnumConverter();
            options.JsonSerializerOptions.Converters.Add(enumConverter);
            //options.JsonSerializerOptions.Converters.Add(new DateTimeConverter());
            //options.JsonSerializerOptions.Converters.Add(new NullableDateTimeConverter());
            options.JsonSerializerOptions.Converters.Add(new IPNetworkJsonConverter());
            //options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
            //options.JsonSerializerOptions.MaxDepth = 50;
            //options.JsonSerializerOptions.WriteIndented = true;
        });
    }

}