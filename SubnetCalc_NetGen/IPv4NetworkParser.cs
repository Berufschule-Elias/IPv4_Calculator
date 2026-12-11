using System.Globalization;
using System.Net;

namespace SubnetCalc_NetGen;

public static class IPv4NetworkParser
{
    public static bool TryParse(string? input, out IPv4Network? network, out string? errorMessage)
    {
        network = null;
        errorMessage = null;

        if (string.IsNullOrWhiteSpace(input))
        {
            errorMessage = "Die Netzangabe darf nicht leer sein.";
            return false;
        }

        string value = input.Trim();
        if (value.Contains('/'))
        {
            return TryParsePrefixNotation(ref network, ref errorMessage, value);
        }

        string[] parts = value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 2)
        {
            errorMessage = "Bitte verwenden Sie die Schreibweise IP/Präfix oder IP Subnetzmaske.";
            return false;
        }

        if (!TryParseIPv4Address(parts[0], out IPAddress? address))
        {
            errorMessage = $"'{parts[0]}' ist keine gültige IPv4-Adresse.";
            return false;
        }

        if (!TryParseIPv4Address(parts[1], out IPAddress? mask))
        {
            errorMessage = $"'{parts[1]}' ist keine gültige IPv4-Subnetzmaske.";
            return false;
        }

        if (!TryGetPrefixLength(mask!, out int prefixLength))
        {
            errorMessage = "Die Subnetzmaske muss zusammenhängend sein und einem Präfix von /1 bis /30 entsprechen.";
            return false;
        }

        network = new IPv4Network(address!, prefixLength);
        return true;
    }

    private static bool TryParsePrefixNotation(ref IPv4Network? network, ref string? errorMessage, string value)
    {
        string[] prefixParts = value.Split('/');
        if (prefixParts.Length != 2)
        {
            errorMessage = "Bitte verwenden Sie die Schreibweise IP/Präfix.";
            return false;
        }

        if (!TryParseIPv4Address(prefixParts[0], out IPAddress? prefixAddress))
        {
            errorMessage = $"'{prefixParts[0]}' ist keine gültige IPv4-Adresse.";
            return false;
        }

        if (!int.TryParse(prefixParts[1], NumberStyles.None, CultureInfo.InvariantCulture, out int slashPrefixLength)
            || slashPrefixLength < 1
            || slashPrefixLength > 30)
        {
            errorMessage = "Das Präfix muss eine Zahl zwischen /1 und /30 sein.";
            return false;
        }

        network = new IPv4Network(prefixAddress!, slashPrefixLength);
        return true;
    }

    private static bool TryParseIPv4Address(string value, out IPAddress? address)
    {
        address = null;
        string[] octets = value.Split('.');
        if (octets.Length != 4)
            return false;

        byte[] bytes = new byte[4];
        for (int i = 0; i < octets.Length; i++)
        {
            if (octets[i].Length == 0)
                return false;

            for (int digitIndex = 0; digitIndex < octets[i].Length; digitIndex++)
            {
                if (!char.IsAsciiDigit(octets[i][digitIndex]))
                    return false;
            }

            if (!byte.TryParse(octets[i], NumberStyles.None, CultureInfo.InvariantCulture, out bytes[i]))
                return false;
        }

        address = new IPAddress(bytes);
        return true;
    }

    private static bool TryGetPrefixLength(IPAddress mask, out int prefixLength)
    {
        uint maskValue = IPv4Network.AddressToUInt32(mask);
        prefixLength = 0;
        bool foundZero = false;

        for (int bit = 31; bit >= 0; bit--)
        {
            bool isSet = (maskValue & (1u << bit)) != 0;
            if (isSet && foundZero)
                return false;

            if (isSet)
                prefixLength++;
            else
                foundZero = true;
        }

        return prefixLength >= 1 && prefixLength <= 30;
    }
}