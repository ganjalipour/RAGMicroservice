namespace VatanAI.Shared.Common.Configuration;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

public static class WebApplicationBuilderExtensions
{
    public static IConfigurationBuilder AddJsonSettings(this IConfigurationBuilder builder, string fileName, IHostEnvironment environment)
    {
        // Add main file
        var mainFilePath = Path.Combine(AppContext.BaseDirectory, fileName);
        builder.AddJsonFile(mainFilePath, optional: false);

        // Add environment
        var environmentFileName = Path.ChangeExtension(fileName, $"{environment.EnvironmentName}.json");
        var environmentFilePath = Path.Combine(AppContext.BaseDirectory, environmentFileName);
        if (File.Exists(environmentFilePath))
        {
            builder.AddJsonFile(environmentFilePath, false, true);
        }

        return builder;
    }
}
