using Microsoft.Extensions.Localization;
namespace VatanAI.Shared.Common.Localization;

public static class IStringLocalizerExtensions
{
    public static string LocalizeEnum(this IStringLocalizer localizer, Enum e)
    {
        var key = $"{e.GetType().Name}.{e}";
        return localizer.GetString(key);
    }

    //public string LocalizeDataSize(long bytes)
    //{
    //    return bytes switch
    //    {
    //        < DataSizeUtil.BytesPerKB => $"{bytes} بایت",
    //        < DataSizeUtil.BytesPerMB => $"{DataSizeUtil.ToKilloByte(bytes):N0} کیلوبایت",
    //        < DataSizeUtil.BytesPerGB => $"{DataSizeUtil.ToMegaByte(bytes):N0} مگابایت",
    //        < DataSizeUtil.BytesPerTB => $"{DataSizeUtil.ToGigaByte(bytes):N1} گیگابایت",
    //        _ => $"{DataSizeUtil.ToTeraByte(bytes):N3} ترابایت"
    //    };
    //}
}