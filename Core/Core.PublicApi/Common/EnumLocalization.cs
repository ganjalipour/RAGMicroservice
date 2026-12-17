namespace VatanAI.Core.PublicApi.Common;

//[AutoRegister(typeof(IEnumLocalization))]
//public class EnumLocalization : IEnumLocalization
//{
//    private readonly IStringLocalizer<EnumResource> _enumResources;

//    public EnumLocalization(IStringLocalizer<EnumResource> enumResources)
//    {
//        _enumResources = enumResources;
//    }

//    public ICollection<T> LocalizeEnumInCollection<T>(ICollection<T> list)
//    {
//        foreach (T t in list)
//        {
//             LocalizeEnum(t);
//        }
//        return list;
//    }

//    public T LocalizeEnum<T>(T t)
//    {
//        var type = t?.GetType();
//        IList<PropertyInfo> props = new List<PropertyInfo>(type!.GetProperties());
//        var enums = props.Where(x => x.PropertyType.IsEnum).ToList();

//        foreach(var e in enums)
//        {
//            var enumString = props.Where(x => x.Name == $"{e.Name}String").SingleOrDefault();
//            if (enumString is not null)
//            {
//                enumString.SetValue(t, _enumResources[$"{e.PropertyType.Name}.{e.GetValue(t)?.ToString()}"]?.Value);
//            }
//        }
//        return t;
//    }
//}
