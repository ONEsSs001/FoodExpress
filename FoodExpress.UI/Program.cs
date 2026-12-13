using FoodExpress.Aplication.Services.Implementations;
using FoodExpress.Aplication.Services.Interfaces;
using FoodExpress.Core.Interfaces;
using FoodExpress.Infrastructure.Repositories;
using FoodExpress.UI.Menus;

namespace FoodExpress.UI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IUserRepository userRepository = new UserRepository();
            IEmailService emailSevrice = new EmailService();

            IUserService userService = new UserService(userRepository, emailSevrice);
            MainMenu mainMenu = new(userService);

            mainMenu.ShowMenu();
        }
    }
}
