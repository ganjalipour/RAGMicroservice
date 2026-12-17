//namespace PNext.Common.Network;
//using System.Text.Json;
//using System.Text.Json.Serialization;

//public class CidrJsonConverter : JsonConverter<Cidr>
//{
//    public override Cidr Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
//    {
//        return new Cidr(reader.GetString());
//    }

//    public override void Write(Utf8JsonWriter writer, Cidr value, JsonSerializerOptions options)
//    {
//        writer.WriteStringValue(value.ToString());
//    }
//}