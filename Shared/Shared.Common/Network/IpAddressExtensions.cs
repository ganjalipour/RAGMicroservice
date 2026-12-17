using System.Net;
namespace VatanAI.Core.Common.Network;

public static class IpAddressExtensions
{
    public static uint ToUint(this IPAddress ipAddress)
    {
        if (ipAddress.AddressFamily != System.Net.Sockets.AddressFamily.InterNetwork)
            throw new InvalidOperationException("Only IPV4 can be converted to UINT.");

        byte[] bytes = ipAddress.GetAddressBytes();
        return (uint)(bytes[0] << 24 | bytes[1] << 16 | bytes[2] << 8 | bytes[3]);
    }

    public static IPAddress Add(this IPAddress ipv4Address, int units)
    {
        if (ipv4Address.AddressFamily != System.Net.Sockets.AddressFamily.InterNetwork)
            throw new InvalidOperationException("Only IPv4 is supported.");

        uint result = ((uint)(ipv4Address.ToUint() + units));
        return result.ToIPAddress();
    }

    public static IPAddress ToIPAddress(this uint ipAddress)
    {
        byte[] bytes = new byte[4];
        bytes[0] = (byte)(ipAddress >> 24);
        bytes[1] = (byte)(ipAddress >> 16);
        bytes[2] = (byte)(ipAddress >> 8);
        bytes[3] = (byte)ipAddress;
        return new IPAddress(bytes);
    }

    public static uint GetCidrSubnetAsUint(string cidr)
    {
        string[] parts = cidr.Split('/');
        string ipString = parts[0];
        int prefix = int.Parse(parts[1]);

        uint ip = IPAddress.Parse(ipString).ToUint();

        uint mask = ~(uint.MaxValue >> prefix);
        uint networkAddress = ip & mask;

        return networkAddress;
    }

}
