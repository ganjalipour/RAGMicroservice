using Amazon.S3;
using VatanAI.Integration.Bale.Common.Data;
using VatanAI.Shared.Common.ObjectStorage;
using VatanAI.Shared.Common.VatanAIApplication.Service;
namespace VatanAI.Integration.Bale.Common.Service;

public abstract class BaleServiceBase<TEntity> : AppServiceBase<TEntity, BaleDbContext> where TEntity : AppEntity
{
    private readonly IServiceProvider _sp;

    protected IAmazonS3 S3 => _sp.GetRequiredService<IAmazonS3>();
    protected ObjectStorageService ObjectStorageService => _sp.GetRequiredService<ObjectStorageService>();


    public BaleServiceBase(IServiceProvider serviceProvider) : base(serviceProvider)
    {
        _sp = serviceProvider;
    }


}
