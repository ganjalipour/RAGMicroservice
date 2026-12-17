using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace VatanAI.Core.Common.Text.Json;

public class IPNetworkJsonConverter : JsonConverter<IPNetwork>
{
    public override IPNetwork Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var cidrString = reader.GetString();
        return IPNetwork.Parse(cidrString);
    }

    public override void Write(Utf8JsonWriter writer, IPNetwork value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString());
    }
}