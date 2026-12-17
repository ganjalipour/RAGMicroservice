namespace VatanAI.Shared.Common.VatanAIApplication.Service;

using Dot0.Data.Extensions;
using MassTransit;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Linq;
using System.Linq.Expressions;
using VatanAI.Core.Common.Logging;
using VatanAI.Core.Common.ObjectMapping;
using VatanAI.Shared.Common;

public abstract class AppServiceBase<TEntity, TDbContext> where TEntity : AppEntity where TDbContext : DbContext
{
    public TDbContext DbContext { get; private set; }
    public DbSet<TEntity> DbSet { get; }
    public IServiceProvider ServiceProvider { get; private set; }
    public IMapper Mapper { get; private set; }
    public IConfiguration Configuration { get; private set; }
    public ILogger<AppLog> Logger => ServiceProvider.GetRequiredService<ILogger<AppLog>>();
    public bool IsProduction => ServiceProvider.GetRequiredService<IWebHostEnvironment>().IsProduction();
    public IPublishEndpoint PublishEndpoint { get; private set; }

    public AppServiceBase(IServiceProvider serviceProvider)
    {
        ServiceProvider = serviceProvider;
        DbContext = serviceProvider.GetRequiredService<TDbContext>();
        DbSet = DbContext.Set<TEntity>();
        Mapper = serviceProvider.GetRequiredService<IMapper>();
        Configuration = serviceProvider.GetRequiredService<IConfiguration>();
        PublishEndpoint = serviceProvider.GetRequiredService<IPublishEndpoint>();
    }

    #region Find
    public async Task<TDto?> FindAsync<TDto>(int id)
    {
        var entity = await DbSet.FindAsync(id);
        return entity is null ? default : Mapper.Map<TDto>(entity);
    }


    #endregion

    #region Single
    public async Task<TEntity> SingleAsync(Expression<Func<TEntity, bool>> predicate, Func<IQueryable<TEntity>, IQueryable<TEntity>>? queryModifier = null)
    {
        IQueryable<TEntity> queryable = queryModifier == null ? DbSet : queryModifier(DbSet);
        return await queryable.SingleAsync(predicate);
    }

    public async Task<TDto?> SingleAsync<TDto>(Expression<Func<TEntity, bool>> predicate, Func<IQueryable<TEntity>, IQueryable<TEntity>>? queryModifier = null)
    {
        IQueryable<TEntity> queryable = queryModifier == null ? DbSet : queryModifier(DbSet);
        var entity = await queryable.SingleAsync(predicate);
        return entity is null ? default : Mapper.Map<TDto>(entity);
    }
    #endregion

    #region SingleOrDefault
    public async Task<TDto?> SingleOrDefaultAsync<TDto>(Expression<Func<TEntity, bool>> predicate, Func<IQueryable<TEntity>, IQueryable<TEntity>>? queryModifier = null)
    {
        IQueryable<TEntity> queryable = queryModifier == null ? DbSet : queryModifier(DbSet);
        var entity = await queryable.SingleOrDefaultAsync(predicate);
        return entity is null ? default : Mapper.Map<TDto>(entity);
    }
    #endregion

    #region Read
    public async Task<IEnumerable<TEntity>> ReadAsync(Func<IQueryable<TEntity>, IQueryable<TEntity>> queryModifier)
    {
        return await queryModifier(DbSet).ToListAsync();
    }

    public async Task<IEnumerable<TDto>> ReadAsync<TDto>(Func<IQueryable<TEntity>, IQueryable<TEntity>> queryModifier)
    {
        var entities = await queryModifier(DbSet).ToListAsync();
        return entities.Select(e => Mapper.Map<TDto>(e));
    }
    #endregion

    #region ReadPage
    public async Task<DataResult<TEntity>> ReadPageAsync(DataRequest dataRequest)
    {
        return await DbSet.ToDataResultAsync(dataRequest);
    }

    public async Task<DataResult<TDto>> ReadPageAsync<TDto>(DataRequest dataRequest)
    {
        var result = await DbSet.ToDataResultAsync(dataRequest);
        return Mapper.MapDataResult<TEntity, TDto>(result);
    }

    public async Task<DataResult<TEntity>> ReadPageAsync(DataRequest dataRequest, Func<IQueryable<TEntity>, IQueryable<TEntity>> queryModifier)
    {
        return await queryModifier(DbSet).ToDataResultAsync(dataRequest);
    }

    public async Task<DataResult<TDto>> ReadPageAsync<TDto>(DataRequest dataRequest, Func<IQueryable<TEntity>, IQueryable<TEntity>> queryModifier)
    {
        var result = await queryModifier(DbSet).ToDataResultAsync(dataRequest);
        return Mapper.MapDataResult<TEntity, TDto>(result);
    }
    #endregion


    #region Insert
    public async Task<TEntity> InsertAsync<TDto>(TDto dto)
    {
        var entity = Mapper.Map<TEntity>(dto);
        DbSet.Add(entity);
        await DbContext.SaveChangesAsync();
        return entity;
    }
    #endregion

    #region Update
    public async Task UpdateAsync<TDto>(int entityId, TDto dto)
    {
        var entity = await DbSet.SingleAsync(x => x.Id == entityId);
        Mapper.Map(dto, entity);
        await DbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync<TDto>(Expression<Func<TEntity, bool>> singleEntitySelector, TDto dto)
    {
        var entity = await DbSet.SingleAsync(singleEntitySelector);
        Mapper.Map(dto, entity);
        await DbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync<TTargetProperty, TDto>(int entityId, Func<TEntity, TTargetProperty> entityPropertySelector, TDto dto)
    {
        TEntity entity = await DbSet.FindAsync(entityId);
        var target = entityPropertySelector(entity);
        Mapper.Map(dto, target);
        await DbContext.SaveChangesAsync();
    }
    #endregion


    #region Delete
    public async Task DeleteAsync(Expression<Func<TEntity, bool>> entitySelector)
    {
        await DbSet.Where(entitySelector).ExecuteDeleteAsync();
    }
    #endregion
}
