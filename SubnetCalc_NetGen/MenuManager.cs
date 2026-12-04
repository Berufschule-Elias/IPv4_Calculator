namespace SubnetCalc_NetGen;

public class MenuManager
{
    #region properties
    private (string MenuName, Action MenuAction)[] MenuItems { get; set; }
    #endregion properties
    
    #region ctor
    public MenuManager()
    {
        MenuItems = [
            (MenuName: "einzelnes Netz analysieren", MenuAction: AnalyseSingleNetwork),
            (MenuName: "Subnetze nach Anzahl erzeugen", MenuAction: CreateSubnetsBasedOnCount), 
            (MenuName: "Subnetze nach Hostbedarf erzeugen", MenuAction: CreateSubetsBasedOnHost),
            (MenuName: "beenden", MenuAction: ExitProgram)
        ];
    }
    #endregion ctor

    #region methods
    public void PrintMenu()
    {
        for (int i = 0; i < MenuItems.Length; i++)
        {
            Console.WriteLine($"({i + 1}) {MenuItems[i].MenuName}");
        }
    }

    public (bool IsValid, string? ErrorMessage) GetMenuOption()
    public (bool IsValid, string? ErrorMessage, int? MenuOption) GetMenuOption()
    {
        Console.Write("Enter Menu Option: ");
        string? enteredLine = Console.ReadLine();
        if (enteredLine == null)
            return (IsValid: false, ErrorMessage: "Menu Option cant be empty!", MenuOption: null);
        
        bool isEnteredLineValidInt = int.TryParse(enteredLine, out int menuOption);
        if (!isEnteredLineValidInt || menuOption < 1 || menuOption > MenuItems.Length)
            return (IsValid: false, ErrorMessage: $"Menu Option must be 1 to {MenuItems.Length}!", MenuOption: null);

        return (IsValid: true, ErrorMessage: null, MenuOption: menuOption);
    }

        return (IsValid: true, ErrorMessage: null);
    public void HandleMenuOption((bool IsValid, string? ErrorMessage, int? MenuOption) menuOption)
    {
        if (!menuOption.IsValid)
        {
            Console.WriteLine(menuOption.ErrorMessage);
            return;
        }
        MenuItems[menuOption.MenuOption!.Value - 1].MenuAction();
    }
    }
    private void ExitProgram()
    {
        Environment.Exit(0);
    }
    #endregion methods
}