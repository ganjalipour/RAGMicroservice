namespace VatanAI.Shared.Grpc.Extensions;

using VatanAI.Shared.Grpc.Interceptors;

public static class IServiceCollectionExtensions
{
    public static void AddAppGrpc(this IServiceCollection services)
    {
        services.AddGrpc(options =>
        {
            options.Interceptors.Add<AppGrpcExceptionInterceptor>();
        });
    }

    //public static void RegisterGrpcClient<TClient>(this IServiceCollection services, string address = null) where TClient : class
    //{
    //    services.AddGrpcClient<TClient>(o =>
    //    {
    //        if (address != null)
    //        {
    //            o.Address = new Uri(address);
    //        }
    //    });
    //}

}