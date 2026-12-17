using System.Net;
namespace VatanAI.Core.Common.Network;

public static class IpNetworkExtensions
{
    public static IPNetwork AddToNetworkAddress(this IPNetwork network, int increment)
    {
        // Convert the network's base address to byte array
        var addressBytes = network.BaseAddress.GetAddressBytes();
        int prefixBytes = network.PrefixLength / 8;

        if (BitConverter.IsLittleEndian)
            Array.Reverse(addressBytes);

        uint baseInt = BitConverter.ToUInt32(addressBytes, 0);

        // Calculate how much the network size should increment for the given prefix length
        int hostBits = 32 - network.PrefixLength;
        uint subnetSize = (uint)(1 << hostBits);

        // Increment the base address by the increment to get the next network
        uint newBaseInt = baseInt + (subnetSize * (uint)increment);

        // Convert back to byte array
        byte[] newBytes = BitConverter.GetBytes(newBaseInt);
        if (BitConverter.IsLittleEndian)
            Array.Reverse(newBytes);

        var newAddress = new IPAddress(newBytes);

        // Return the new IPNetwork with the same prefix length
        return new IPNetwork(newAddress, network.PrefixLength);
    }

}