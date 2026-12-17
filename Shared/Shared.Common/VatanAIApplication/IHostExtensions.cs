namespace VatanAI.Shared.Common.VatanAIApplication;

using Microsoft.Extensions.Hosting;

public static class IHostExtensions
{
    public static void SetTitle(this IHost host, string title)
    {
        var env = host.Services.GetRequiredService<IHostEnvironment>();

        if (env.IsDevelopment())
        {
            Console.Title = title;
        }
    }
}