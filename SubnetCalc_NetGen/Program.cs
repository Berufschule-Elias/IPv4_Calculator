namespace SubnetCalc_NetGen;

class Program
{
    static void Main(string[] args)
    {
        MenuManager menuManager = new MenuManager();

        while (true)
        {
            menuManager.PrintMenu();
            menuManager.HandleMenuOption(menuManager.GetMenuOption());   
        }
    }
}