using System.Net;

namespace SubnetCalc_NetGen;

public static class SubnetGenerator
{
    public static List<IPv4Network> GenerateBySubnetCount(IPv4Network source, int requestedCount)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (requestedCount < 1)
            throw new ArgumentOutOfRangeException(nameof(requestedCount), "Die gewünschte Anzahl muss mindestens 1 sein.");

        int subnetBits = 0;
        ulong subnetCount = 1;
        while (subnetCount < (ulong)requestedCount)
        {
            subnetCount *= 2;
            subnetBits++;
        }

        int prefixLength = source.PrefixLength + subnetBits;
        if (prefixLength > 30)
            throw new InvalidOperationException("Die gewünschte Anzahl an Subnetzen passt nicht in das Ausgangsnetz.");

        ulong subnetSize = 1UL << (32 - prefixLength);
        ulong firstNetworkAddress = IPv4Network.AddressToUInt32(source.NetworkAddress);
        return CreateSubnets(subnetCount, firstNetworkAddress, subnetSize, prefixLength);
    }

    private static List<IPv4Network> CreateSubnets(ulong subnetCount, ulong firstNetworkAddress, ulong subnetSize, int prefixLength)
    {
        List<IPv4Network> subnets = new List<IPv4Network>();

        for (ulong i = 0; i < subnetCount; i++)
        {
            ulong subnetAddress = firstNetworkAddress + i * subnetSize;
            IPAddress address = IPv4Network.UInt32ToAddress((uint)subnetAddress);
            subnets.Add(new IPv4Network(address, prefixLength));
        }

        return subnets;
    }

    public static List<IPv4Network> GenerateByHostCount(IPv4Network source, int requiredHosts)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (requiredHosts < 1)
            throw new ArgumentOutOfRangeException(nameof(requiredHosts), "Die benötigte Hostanzahl muss mindestens 1 sein.");

        int prefixLength = 30;
        while (prefixLength >= source.PrefixLength)
        {
            ulong usableHosts = (1UL << (32 - prefixLength)) - 2;
            if (usableHosts >= (ulong)requiredHosts)
                break;

            prefixLength--;
        }

        if (prefixLength < source.PrefixLength)
            throw new InvalidOperationException("Die benötigte Hostanzahl kann im Ausgangsnetz nicht bereitgestellt werden.");

        ulong subnetCount = 1UL << (prefixLength - source.PrefixLength);
        ulong subnetSize = 1UL << (32 - prefixLength);
        ulong firstNetworkAddress = IPv4Network.AddressToUInt32(source.NetworkAddress);
        List<IPv4Network> subnets = new List<IPv4Network>();

        for (ulong i = 0; i < subnetCount; i++)
        {
            ulong subnetAddress = firstNetworkAddress + i * subnetSize;
            IPAddress address = IPv4Network.UInt32ToAddress((uint)subnetAddress);
            subnets.Add(new IPv4Network(address, prefixLength));
        }

        return subnets;
    }
}