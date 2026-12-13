using FoodExpress.UI.Menus;

namespace FoodExpress.UI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MainMenu mainMenu = new();

            mainMenu.ShowMenu();
        }
    }
}
