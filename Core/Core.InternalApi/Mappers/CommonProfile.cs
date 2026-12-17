using Google.Protobuf.WellKnownTypes;
namespace VatanAI.Core.InternalApi.Mappers;

public class CommonProfile : Profile
{
    public CommonProfile()
    {
        // DateTime → Timestamp
        CreateMap<DateTime, Timestamp>()
            .ConvertUsing(dt => dt.ToUniversalTime().ToTimestamp());

        // Timestamp → DateTime
        CreateMap<Timestamp, DateTime>()
            .ConvertUsing(ts => ts.ToDateTime());  // Returns UTC DateTime

        // DateTime? → Timestamp (Nullable)
        CreateMap<DateTime?, Timestamp>()
            .ConvertUsing(dt => dt.HasValue
                ? dt.Value.ToUniversalTime().ToTimestamp()
                : null);

        // Timestamp → DateTime? (Nullable)
        CreateMap<Timestamp, DateTime?>()
            .ConvertUsing(ts => ts == null ? null : ts.ToDateTime());
    }
}

