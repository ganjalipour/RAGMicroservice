using Amazon.S3;
using MassTransit;
using VatanAI.Shared.Common.VatanAIApplication.Service;
namespace VatanAI.Core.Service.Common;

public abstract class CoreServiceBase<TEntity> : AppServiceBase<TEntity, CoreDbContext> where TEntity : AppEntity
{
    protected IPublishEndpoint PublishEndpoint { get; private set; }
    protected IAmazonS3 S3 { get; private set; }
    protected ObjectStorageService ObjectStorageService { get; private set; }
    //public string Translate(string key) => StringLocalizer.GetString(key);
    //public string Translate(string key, object[]? parameters = null) => StringLocalizer.GetString(key, parameters);
    //public BusinessException BizException(string key) => new BusinessException(StringLocalizer.GetString(key));
    //public BusinessException BizException(string key, object[]? parameters = null) => new BusinessException(StringLocalizer.GetString(key, parameters));

    public CoreServiceBase(IServiceProvider serviceProvider) : base(serviceProvider)
    {
        PublishEndpoint = serviceProvider.GetRequiredService<IPublishEndpoint>();
        S3 = serviceProvider.GetRequiredService<IAmazonS3>();
        ObjectStorageService = serviceProvider.GetRequiredService<ObjectStorageService>();
    }
}
