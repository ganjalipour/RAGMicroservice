using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Net;
namespace VatanAI.Core.Data.Common.Converters;

public class IPNetworkConverter : ValueConverter<IPNetwork, string>
{
    public IPNetworkConverter()
        : base(
            v => v.ToString(),
            v => IPNetwork.Parse(v))
    {
    }
}