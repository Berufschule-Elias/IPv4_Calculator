using IPv4_Calculator.Library;

namespace IPv4_Calculator.ConsoleUI;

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

            HandleMenuOption(menuOption);
        }
    }

    private void HandleMenuOption(int menuOption)
    {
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
        IPv4Network? network = ReadNetwork();
        if (network is not null)
            PrintNetworkDetails(network);
    }

    private void CreateSubnetsBasedOnHost()
    {
        IPv4Network? source = ReadNetwork();
        if (source is null)
            return;

        int? requiredHosts = ReadPositiveInteger("Benötigte nutzbare Hosts je Subnetz: ");
        if (requiredHosts is null)
            return;

        try
        {
            var subnets = SubnetGenerator.GenerateByHostCount(source, requiredHosts.Value);
            Console.WriteLine(
                $"\n{requiredHosts.Value} Hosts je Subnetz: /{subnets[0].PrefixLength}, {subnets.Count} Subnetz(e)");
            PrintSubnets(subnets);
        }
        catch (InvalidOperationException exception)
        {
            Console.WriteLine($"Fehler: {exception.Message}");
        }
    }

    private void CreateSubnetsBasedOnCount()
    {
        IPv4Network? source = ReadNetwork();
        if (source is null)
            return;

        int? requestedCount = ReadPositiveInteger("Gewünschte Mindestanzahl an Subnetzen: ");
        if (requestedCount is null)
            return;

        try
        {
            var subnets = SubnetGenerator.GenerateBySubnetCount(source, requestedCount.Value);
            Console.WriteLine(
                $"\n{requestedCount.Value} gewünschte Subnetze werden auf {subnets.Count} /{subnets[0].PrefixLength}-Subnetze aufgerundet:");
            PrintSubnets(subnets);
        }
        catch (InvalidOperationException exception)
        {
            Console.WriteLine($"Fehler: {exception.Message}");
        }
    }

    private IPv4Network? ReadNetwork()
    {
        Console.Write("Netz (IP/Präfix oder IP Subnetzmaske): ");
        string? input = Console.ReadLine();
        if (input == null)
        {
            _isRunning = false;
            return null;
        }

        (IPv4Network? network, string? errorMessage) = IPv4NetworkParser.Parse(input);
        if (network is null)
        {
            Console.WriteLine($"Fehler: {errorMessage}");
        }

        return network;
    }

    private int? ReadPositiveInteger(string prompt)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        if (input == null)
        {
            _isRunning = false;
            return null;
        }

        if (!int.TryParse(input, out int value) || value < 1)
        {
            Console.WriteLine("Fehler: Bitte geben Sie eine positive ganze Zahl ein.");
            return null;
        }

        return value;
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