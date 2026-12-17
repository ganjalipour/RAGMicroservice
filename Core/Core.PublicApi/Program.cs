using VatanAI.Shared.Common.Configuration;
using VatanAI.Shared.Common.VatanAIApplication;
using VatanAI.Shared.Common.VatanAIApplication.Authentication;
using VatanAI.Shared.Common.VatanAIApplication.Mvc;

var thisAssembly = Assembly.GetExecutingAssembly();
var sharedCommonAssembly = typeof(ID).Assembly;
var dataAssembly = typeof(CoreDbContext).Assembly;
var serviceAssembly = typeof(CoreServiceBase<>).Assembly;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;
var services = builder.Services;
configuration.AddJsonSettings("global-settings.json", builder.Environment);
var globalConfiguration = builder.Configuration.GetRequiredSection("Global");

services.AddAppDbContext<CoreDbContext>(configuration);
services.AddAppObjectStore(configuration);
services.AddAppJwtAuthentication(configuration);
services.AddAppOpenTelemetry(builder, "VAI.Core.PublicApi");
services.AddAppControllers();
services.AddHttpContextAccessor();
services.AddLocalization();
services.AddHttpClient();
services.AddAppAutoMapper(serviceAssembly, thisAssembly);
services.RegisterServices(builder.Environment.EnvironmentName, [
    thisAssembly, sharedCommonAssembly, dataAssembly, serviceAssembly,
]);
AddDataProtection();
AddMassTransit();
AddAuthorization();
// services.UseAspCache();

var app = builder.Build();
//app.UseAppExceptionMiddleware();
app.SetTitle("Core.PublicApi");

await app.MigrateDatabaseAsync<CoreDbContext>();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

//Microsoft.IdentityModel.Logging.IdentityModelEventSource.ShowPII = true; // Is required to decode google JWT tokens
app.Run();

void AddMassTransit()
{
    var section = globalConfiguration.GetSection("RabbitMq");
    services.AddMassTransit(x =>
    {
        // elided...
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


void AddDataProtection()
{
    services.AddDataProtection()
        .SetApplicationName("VatanAI")
        .PersistKeysToDbContext<CoreDbContext>();
}

void AddAuthorization()
{
    services.AddAuthorization(options =>
    {
        //options.AddPolicy(AuthorizationPolicies.Admin, policy => policy.RequireRole(RoleNames.SystemAdmin));
        //options.AddPolicy(AuthorizationPolicies.Business, policy => policy.RequireRole(RoleNames.BusinessOwner));
        //options.AddPolicy(AuthorizationPolicies.Customer, policy => policy.RequireAuthenticatedUser());
    });
}
