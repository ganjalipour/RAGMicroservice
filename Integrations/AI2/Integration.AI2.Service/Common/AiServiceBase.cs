using Amazon.S3;
using MassTransit;
namespace VatanAI.Integrations.AI2.Service.Common;

public abstract class AiServiceBase
{
    private readonly IServiceProvider serviceProvider;

    protected IPublishEndpoint PublishEndpoint => serviceProvider.GetService<IPublishEndpoint>();
    protected IAmazonS3 S3 => serviceProvider.GetService<IAmazonS3>();
    protected ObjectStorageService ObjectStorageService => serviceProvider.GetService<ObjectStorageService>();

    public AiServiceBase(IServiceProvider serviceProvider)
    {
        this.serviceProvider = serviceProvider;
    }
}
