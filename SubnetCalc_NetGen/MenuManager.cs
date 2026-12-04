namespace SubnetCalc_NetGen;

public class MenuManager
{
    private string[] MenuItems { get; set; } =
    [
        "einzelnes Netz analysieren", "Subnetze nach Anzahl erzeugen", "Subnetze nach Anzahl erzeugen", "beenden"
    ];

    public void PrintMenu()
    {
        for (int i = 0; i < MenuItems.Length; i++)
        {
            Console.WriteLine($"({i + 1}) {MenuItems[i]}");
        }
    }

    public (bool IsValid, string? ErrorMessage) GetMenuOption()
    {
        Console.Write("Enter Menu Option: ");
        string? enteredLine = Console.ReadLine();
        if (enteredLine == null)
            return (IsValid: false, ErrorMessage: "Menu Option cant be empty!");
        
        bool isEnteredLineValidInt = int.TryParse(enteredLine, out int menuOption);
        if (!isEnteredLineValidInt || menuOption < 0 || menuOption > MenuItems.Length)
            return (IsValid: false, ErrorMessage: $"Menu Option must be 1 to {MenuItems.Length}!");

        return (IsValid: true, ErrorMessage: null);
    }
}