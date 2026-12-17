namespace VatanAI.Core.Common.ObjectMapping;

public static class AutoMapperExtensions
{
    public static IEnumerable<TDestination> MapCollection<TSource, TDestination>(this IMapper mapper, IEnumerable<TSource> enumerable)
    {
        return enumerable.Select(item => mapper.Map<TDestination>(item)).ToList();
    }

    public static DataResult<TDestination> MapDataResult<TSource, TDestination>(this IMapper mapper, DataResult<TSource> dataResult)
    {
        var entities = dataResult.Data.Select(x => mapper.Map<TDestination>(x)).ToList();
        return new DataResult<TDestination>(dataResult.Request, entities, dataResult.Total);
    }
}