using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Routing;
using System.Globalization;
namespace VatanAI.Core.Common.Network.Http;

public static class HttpContextExtensions
{
    public static async Task<T?> ReadAsFormAsync<T>(this HttpContext httpContext) where T : class
    {
        var request = httpContext.Request;

        if (!request.HasFormContentType)
            throw new InvalidOperationException("Request does not contain form data.");

        var services = httpContext.RequestServices;
        var modelMetadataProvider = services.GetRequiredService<IModelMetadataProvider>();
        var modelBinderFactory = services.GetRequiredService<IModelBinderFactory>();

        var modelMetadata = modelMetadataProvider.GetMetadataForType(typeof(T));

        var modelBinder = modelBinderFactory.CreateBinder(new ModelBinderFactoryContext
        {
            Metadata = modelMetadata,
            BindingInfo = new BindingInfo
            {
                BindingSource = BindingSource.Form
            }
        });

        var valueProvider = new FormValueProvider(
            BindingSource.Form,
            await request.ReadFormAsync(),
            CultureInfo.InvariantCulture
        );

        var actionContext = new ActionContext(httpContext, httpContext.GetRouteData(), new ActionDescriptor());
        var bindingContext = DefaultModelBindingContext.CreateBindingContext(
            actionContext,
            valueProvider,
            modelMetadata,
            bindingInfo: null,
            modelName: string.Empty
        );

        await modelBinder.BindModelAsync(bindingContext);

        return bindingContext.Result.IsModelSet ? (T)bindingContext.Result.Model! : null;
    }
}
