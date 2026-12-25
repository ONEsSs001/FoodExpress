using FoodExpress.Aplication.Services.Implementations;
using FoodExpress.Aplication.Services.Interfaces;
using FoodExpress.Core.Interfaces;
using FoodExpress.Infrastructure.Repositories;
using FoodExpress.UI.Menus;
using Microsoft.Extensions.Configuration;

namespace FoodExpress.UI
{
    internal class Program
    {
    
        static void Main(string[] args)
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();
            LogRepository logRepository = new LogRepository();
            IOrderRepository orderRepository = new OrderRepository();
            IUserRepository userRepository = new UserRepository();
            IMenuItemRepository menuItemRepository = new MenuItemRepository();
            ICartRepository cartRepository = new CartRepository();
            IRestaurantRepository restaurantRepository = new RestaurantRepository();
            ICartService cartService = new CartService(cartRepository, menuItemRepository);
            IPromocodeRepository promocodeRepository = new PromocodeRepository();

            IOrderService orderService = new OrderService(orderRepository, cartRepository, menuItemRepository, promocodeRepository);

            IMenuItemService menuItemService = new MenuItemService(menuItemRepository);

           

            IRestaurantService restaurantService = new RestaurantService(restaurantRepository);
          
            IEmailService emailSevrice = new EmailService(configuration);
  

            IUserService userService = new UserService(userRepository, emailSevrice);
            ProfileMenu profileMenu = new ProfileMenu(cartService, orderService, userService);
            CustomerMenu customerMenu = new CustomerMenu(restaurantService, menuItemService, cartService, orderService, profileMenu);
            MainMenu mainMenu = new(userService, logRepository, customerMenu);

            mainMenu.ShowMenu();
        }
    }
}
