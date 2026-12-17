using System.Text.Json;
using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;
namespace VatanAI.Core.Entity.Entities;

public class SystemConfiguration : AppEntity
{
    public ConfigurationKey Key { get; set; }

    /// <summary>
    /// Json Value of this configuration.
    /// Should not be accessed directly. Use Set and ReadAs methods.
    /// </summary>
    public string? Value { get; set; }

    public SystemConfiguration()
    {
    }

    public SystemConfiguration(ConfigurationKey key, object? value)
    {
        Key = key;
        Set(value);
    }

    public void Set(object value)
    {
        Value = value == null ? null : JsonSerializer.Serialize(value);
    }

    public T? ReadAs<T>() where T : class
    {
        return Value == null ? null : JsonSerializer.Deserialize<T>(Value);
    }
}
