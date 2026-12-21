using System.Globalization;
using System.Net;

namespace IPv4_Calculator.Library;

public static class IPv4NetworkParser
{
    public static (IPv4Network? Network, string? ErrorMessage) Parse(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return (null, "Die Netzangabe darf nicht leer sein.");

        string value = input.Trim();
        if (value.Contains('/'))
            return ParsePrefixNotation(value);

        return ParseSubnetMaskNotation(value);
    }

    private static (IPv4Network? Network, string? ErrorMessage) ParseSubnetMaskNotation(string value)
    {
        string[] parts = value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 2)
            return (null, "Bitte verwenden Sie die Schreibweise IP/Präfix oder IP Subnetzmaske.");

        IPAddress? address = ParseIPv4Address(parts[0]);
        if (address is null)
            return (null, $"'{parts[0]}' ist keine gültige IPv4-Adresse.");

        IPAddress? mask = ParseIPv4Address(parts[1]);
        if (mask is null)
            return (null, $"'{parts[1]}' ist keine gültige IPv4-Subnetzmaske.");

        int? prefixLength = GetPrefixLength(mask);
        if (prefixLength is null)
            return (null, "Die Subnetzmaske muss zusammenhängend sein und einem Präfix von /1 bis /30 entsprechen.");

        return (new IPv4Network(address, prefixLength.Value), null);
    }

    private static (IPv4Network? Network, string? ErrorMessage) ParsePrefixNotation(string value)
    {
        string[] prefixParts = value.Split('/');
        if (prefixParts.Length != 2)
            return (null, "Bitte verwenden Sie die Schreibweise IP/Präfix.");

        IPAddress? prefixAddress = ParseIPv4Address(prefixParts[0]);
        if (prefixAddress is null)
            return (null, $"'{prefixParts[0]}' ist keine gültige IPv4-Adresse.");

        if (!int.TryParse(prefixParts[1], NumberStyles.None, CultureInfo.InvariantCulture, out int slashPrefixLength)
            || slashPrefixLength < 1
            || slashPrefixLength > 30)
            return (null, "Das Präfix muss eine Zahl zwischen /1 und /30 sein.");

        return (new IPv4Network(prefixAddress, slashPrefixLength), null);
    }

    private static IPAddress? ParseIPv4Address(string value)
    {
        string[] octets = value.Split('.');
        if (octets.Length != 4)
            return null;

        byte[] bytes = new byte[4];
        for (int i = 0; i < octets.Length; i++)
        {
            byte? octet = ParseOctet(octets[i]);
            if (octet is null)
                return null;

            bytes[i] = octet.Value;
        }

        return new IPAddress(bytes);
    }

    private static byte? ParseOctet(string value)
    {
        if (value.Length == 0)
            return null;

        for (int i = 0; i < value.Length; i++)
        {
            if (!char.IsAsciiDigit(value[i]))
                return null;
        }

        if (!byte.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out byte octet))
            return null;

        return octet;
    }

    private static int? GetPrefixLength(IPAddress mask)
    {
        uint maskValue = IPv4Network.AddressToUInt32(mask);
        int prefixLength = 0;
        bool foundHostBit = false;

        for (int bit = 31; bit >= 0; bit--)
        {
            bool isSet = (maskValue & (1u << bit)) != 0;
            if (isSet && foundHostBit)
                return null;

            if (isSet)
                prefixLength++;
            else
                foundHostBit = true;
        }

        if (prefixLength < 1 || prefixLength > 30)
            return null;

        return prefixLength;
    }
}