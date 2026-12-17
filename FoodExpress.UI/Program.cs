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
            IRestaurantRepository restaurantRepository = new RestaurantRepository();
            IRestaurantService restaurantService = new RestaurantService(restaurantRepository);
            LogRepository logRepository = new LogRepository();
            IUserRepository userRepository = new UserRepository();
            IEmailService emailSevrice = new EmailService();
            CustomerMenu customerMenu = new CustomerMenu(restaurantService);

            IUserService userService = new UserService(userRepository, emailSevrice);
            MainMenu mainMenu = new(userService, logRepository, customerMenu);

            mainMenu.ShowMenu();
        }
    }
}
