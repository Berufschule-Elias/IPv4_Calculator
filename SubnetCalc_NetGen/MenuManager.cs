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
    /// <summary>
    /// Prints all available menu options from the MenuItems array,
    /// assigning each option a corresponding number starting at 1.
    /// </summary>
    public void PrintMenu()
    {
        for (int i = 0; i < MenuItems.Length; i++)
        {
            Console.WriteLine($"({i + 1}) {MenuItems[i].MenuName}");
        }
    }

    /// <summary>
    /// Prompts the user to enter a valid menu option between 1 and MenuItems.Length.
    /// </summary>
    /// <returns>
    /// IsValid indicates whether the entered menu option is valid.
    /// ErrorMessage contains an explanation if the input is invalid; otherwise, it is null.
    /// MenuOption contains the selected menu option if the input is valid; otherwise, it is null.
    /// </returns>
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

    /// <summary>
    /// Handles the selected menu option by executing its associated action.
    /// If the menu option is invalid, displays the corresponding error message instead.
    /// </summary>
    /// <param name="menuOption">
    /// Contains the validation result, an optional error message, and the selected menu option.
    /// </param>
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