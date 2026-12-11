namespace SubnetCalc_NetGen;

public class MenuManager
{
    private bool _isRunning = true;

    public void Run()
    {
        while (_isRunning)
        {
            PrintMenu();
            Console.Write("Auswahl: ");
            string? input = Console.ReadLine();
            if (input == null)
                break;

            if (!int.TryParse(input, out int menuOption) || menuOption < 1 || menuOption > 4)
            {
                Console.WriteLine("Bitte geben Sie eine Zahl von 1 bis 4 ein.");
                continue;
            }

            switch (menuOption)
            {
                case 1:
                    AnalyzeSingleNetwork();
                    break;
                case 2:
                    CreateSubnetsBasedOnCount();
                    break;
                case 3:
                    CreateSubnetsBasedOnHost();
                    break;
                case 4:
                    _isRunning = false;
                    break;
            }
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine("\nIPv4-Subnetz-Rechner");
        Console.WriteLine("(1) Einzelnes Netz analysieren");
        Console.WriteLine("(2) Subnetze nach Anzahl erzeugen");
        Console.WriteLine("(3) Subnetze nach Hostbedarf erzeugen");
        Console.WriteLine("(4) Beenden");
    }

    private void AnalyzeSingleNetwork()
    {
        if (TryReadNetwork(out IPv4Network? network))
            PrintNetworkDetails(network!);
    }

    private void CreateSubnetsBasedOnHost()
    {
        if (!TryReadNetwork(out IPv4Network? source)
            || !TryReadPositiveInteger("Benötigte nutzbare Hosts je Subnetz: ", out int requiredHosts))
            return;

        try
        {
            List<IPv4Network> subnets = SubnetGenerator.GenerateByHostCount(source!, requiredHosts);
            Console.WriteLine($"\n{requiredHosts} Hosts je Subnetz: /{subnets[0].PrefixLength}, {subnets.Count} Subnetz(e)");
            PrintSubnets(subnets);
        }
        catch (InvalidOperationException exception)
        {
            Console.WriteLine($"Fehler: {exception.Message}");
        }
    }

    private void CreateSubnetsBasedOnCount()
    {
        if (!TryReadNetwork(out IPv4Network? source)
            || !TryReadPositiveInteger("Gewünschte Mindestanzahl an Subnetzen: ", out int requestedCount))
            return;

        try
        {
            List<IPv4Network> subnets = SubnetGenerator.GenerateBySubnetCount(source!, requestedCount);
            Console.WriteLine($"\n{requestedCount} gewünschte Subnetze werden auf {subnets.Count} /{subnets[0].PrefixLength}-Subnetze aufgerundet:");
            PrintSubnets(subnets);
        }
        catch (InvalidOperationException exception)
        {
            Console.WriteLine($"Fehler: {exception.Message}");
        }
    }

    private bool TryReadNetwork(out IPv4Network? network)
    {
        Console.Write("Netz (IP/Präfix oder IP Subnetzmaske): ");
        string? input = Console.ReadLine();
        if (input == null)
        {
            network = null;
            _isRunning = false;
            return false;
        }

        if (!IPv4NetworkParser.TryParse(input, out network, out string? errorMessage))
        {
            Console.WriteLine($"Fehler: {errorMessage}");
            return false;
        }

        return true;
    }

    private bool TryReadPositiveInteger(string prompt, out int value)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        if (input == null)
        {
            value = 0;
            _isRunning = false;
            return false;
        }

        if (!int.TryParse(input, out value) || value < 1)
        {
            Console.WriteLine("Fehler: Bitte geben Sie eine positive ganze Zahl ein.");
            return false;
        }

        return true;
    }

    private static void PrintNetworkDetails(IPv4Network network)
    {
        Console.WriteLine($"\nEingegebene IP-Adresse: {network.Address}");
        Console.WriteLine($"Präfix: /{network.PrefixLength}");
        Console.WriteLine($"Subnetzmaske: {network.SubnetMask}");
        Console.WriteLine($"Netzwerkadresse: {network.NetworkAddress}");
        Console.WriteLine($"Broadcast-Adresse: {network.BroadcastAddress}");
        Console.WriteLine($"Erste nutzbare Hostadresse: {network.FirstHostAddress}");
        Console.WriteLine($"Letzte nutzbare Hostadresse: {network.LastHostAddress}");
        Console.WriteLine($"Anzahl nutzbarer Hosts: {network.UsableHostCount}");
    }

    private static void PrintSubnets(List<IPv4Network> subnets)
    {
        for (int i = 0; i < subnets.Count; i++)
        {
            Console.WriteLine($"\nSubnetz {i + 1}:");
            PrintNetworkDetails(subnets[i]);
        }
    }
}