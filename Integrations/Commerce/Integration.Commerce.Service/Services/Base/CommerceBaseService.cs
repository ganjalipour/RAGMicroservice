namespace VatanAI.Integrations.Commerce.Service.Services.Base;

public abstract class CommerceBaseService<TEntity> where TEntity : AppEntity
{
    protected CommerceDbContext DbContext { get; private set; }
    public DbSet<TEntity> DbSet { get; }
    protected IServiceProvider ServiceProvider { get; private set; }
    protected IMapper Mapper { get; private set; }
    protected IConfiguration Configuration { get; private set; }

    public CommerceBaseService(IServiceProvider serviceProvider)
    {
        ServiceProvider = serviceProvider;
        DbContext = serviceProvider.GetRequiredService<CommerceDbContext>();
        DbSet = DbContext.Set<TEntity>();
        Mapper = serviceProvider.GetRequiredService<IMapper>();
        Configuration = serviceProvider.GetRequiredService<IConfiguration>();
    }
}
