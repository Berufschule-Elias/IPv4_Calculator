using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;

namespace SubnetCalc_NetGen;

public sealed class IPv4Network
{
    public IPv4Network(IPAddress address, int prefixLength)
    {
        ArgumentNullException.ThrowIfNull(address);
        if (address.AddressFamily != AddressFamily.InterNetwork)
            throw new ArgumentException("Es wird eine IPv4-Adresse benötigt.", nameof(address));
        if (prefixLength < 1 || prefixLength > 30)
            throw new ArgumentOutOfRangeException(nameof(prefixLength), "Das Präfix muss zwischen /1 und /30 liegen.");

        Address = address;
        PrefixLength = prefixLength;
    }

    public IPAddress Address { get; }
    public int PrefixLength { get; }
    public byte[] AddressAsBytes => Address.GetAddressBytes();

    // A prefix such as /24 means the first 24 bits belong to the network.
    private uint SubnetMaskValue => uint.MaxValue << (32 - PrefixLength);

    public IPAddress SubnetMask
    {
        get
        {
            return UInt32ToAddress(SubnetMaskValue);
        }
    }

    public IPAddress NetworkAddress
    {
        get
        {
            uint address = AddressToUInt32(Address);
            uint networkAddress = address & SubnetMaskValue;
            return UInt32ToAddress(networkAddress);
        }
    }

    public IPAddress BroadcastAddress
    {
        get
        {
            uint networkAddress = AddressToUInt32(NetworkAddress);
            // Inverting the mask sets every host bit to 1.
            uint hostBits = ~SubnetMaskValue;
            uint broadcastAddress = networkAddress | hostBits;
            return UInt32ToAddress(broadcastAddress);
        }
    }

    public IPAddress FirstHostAddress
    {
        get
        {
            uint networkAddress = AddressToUInt32(NetworkAddress);
            uint firstHostAddress = networkAddress + 1;
            return UInt32ToAddress(firstHostAddress);
        }
    }

    public IPAddress LastHostAddress
    {
        get
        {
            uint broadcastAddress = AddressToUInt32(BroadcastAddress);
            uint lastHostAddress = broadcastAddress - 1;
            return UInt32ToAddress(lastHostAddress);
        }
    }

    public ulong UsableHostCount
    {
        get
        {
            // Every IPv4 address has 32 bits; the prefix identifies the network bits.
            ulong addressCount = 1UL << (32 - PrefixLength);
            // The network and broadcast addresses cannot be assigned to hosts.
            return addressCount - 2;
        }
    }

    internal static uint AddressToUInt32(IPAddress address)
    {
        byte[] bytes = address.GetAddressBytes();
        return BinaryPrimitives.ReadUInt32BigEndian(bytes);
    }

    internal static IPAddress UInt32ToAddress(uint address)
    {
        byte[] bytes = new byte[4];
        BinaryPrimitives.WriteUInt32BigEndian(bytes, address);
        return new IPAddress(bytes);
    }
}