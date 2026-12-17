using System.Text.Json;
using System.Text.Json.Serialization;
namespace VatanAI.Core.Common.Text.Json;

public class DateTimeConverter : JsonConverter<DateTime>
{
    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var epoch = reader.GetInt64();
        return DateTimeOffset.FromUnixTimeMilliseconds(epoch).UtcDateTime;
    }

    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
    {
        try
        {
            var offset = new DateTimeOffset(value);
            writer.WriteNumberValue(offset.ToUnixTimeMilliseconds());
        }
        catch
        {
            writer.WriteNumberValue(-1);
        }
    }
}


public class NullableDateTimeConverter : JsonConverter<DateTime?>
{
    public override DateTime? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var epoch = reader.GetInt64();
        return DateTimeOffset.FromUnixTimeMilliseconds(epoch).UtcDateTime;
    }

    public override void Write(Utf8JsonWriter writer, DateTime? value, JsonSerializerOptions options)
    {
        if (value == null)
        {
            writer.WriteNullValue();
            return;
        }

        try
        {
            var offset = new DateTimeOffset(value.Value);
            writer.WriteNumberValue(offset.ToUnixTimeMilliseconds());
        }
        catch
        {
            writer.WriteNumberValue(-1);
        }
    }
}
