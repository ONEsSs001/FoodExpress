using FoodExpress.Aplication.DTOs;
using FoodExpress.Aplication.Services.Implementations;
using FoodExpress.Aplication.Services.Interfaces;
using FoodExpress.Core.Interfaces;
using FoodExpress.Core.Models;
using Spectre.Console;
using Spectre.Console.Rendering;
using System;
using System.Collections.Generic;
using System.Text;
using static FoodExpress.Core.Models.Enum.Enums;
using static FoodExpress.UI.Helpers.AvatarDrawer;

namespace FoodExpress.UI.Menus
{

    public class CustomerMenu
    {
        private readonly IRestaurantService _restaurantService;
        private readonly IMenuItemService _menuItemService;
        private readonly ICartService _cartService;
        private readonly ProfileMenu _profileMenu;
        private readonly IOrderService _orderService;
        
        public CustomerMenu(IRestaurantService restaurantService, IMenuItemService menuItemService,
                            ICartService cartService, IOrderService orderService, ProfileMenu profileMenu)
        {
            _restaurantService = restaurantService;
            _menuItemService = menuItemService;
            _cartService = cartService;
            _orderService = orderService;
            _profileMenu = profileMenu;
        }
        public void ShowCustomerMenu(Customer customer)
        {
            bool running = true;

            while (running)
            {
                
                Console.WriteLine();
                Console.WriteLine("=== Customer Menu ===");
                Console.WriteLine("1. View Restaurants");
                Console.WriteLine("2.View Profile");
                Console.WriteLine("3. My orders");
                Console.WriteLine("0. Logout");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ViewRestaurants(customer.Id);
                        break;
                    case "2":
                        _profileMenu.ShowProfileMenu(customer);
                        break;
                    case "3":

                        break;
                    case "0":
                        running = false;  
                        break;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }




        public void ViewRestaurants(int UserId)
        {
            while (true)
            {
                Console.Clear();
                var all = _restaurantService.GetAll();

                for (int i = 0; i < all.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {all[i]}");
                }
                Console.WriteLine("0. Back");

                if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 0 || choice > all.Count)
                {
                    Console.WriteLine("Invalid choice.");
                    Console.ReadKey();
                    continue;
                }

                if (choice == 0) return;

                ShowRestaurantMenu(all[choice - 1], UserId);
            }
        }

        private void ShowRestaurantMenu(RestaurantDTO restaurant, int UserId)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"=== {restaurant.Name} ===\n");

                var categories = _menuItemService.GetCategories(restaurant.Id);

                for (int i = 0; i < categories.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {categories[i]}");
                }
                Console.WriteLine("0. Back");

                if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 0 || choice > categories.Count)
                {
                    Console.WriteLine("Invalid choice.");
                    Console.ReadKey();
                    continue;
                }

                if (choice == 0) return;

                ShowCategoryItems(restaurant, categories[choice - 1], UserId);
            }
        }


        private void ShowCategoryItems(RestaurantDTO restaurant, string category, int userId)
        {
            Console.Clear();
            Console.WriteLine($"=== {restaurant.Name} / {category} ===\n");

            var items = _menuItemService.GetByCategory(restaurant.Id, category);

            foreach (var item in items)
            {
                Console.WriteLine(item);
            }

            Console.Write("\nEnter item ID to add to cart (or 0 to go back): ");
            string itemId = Console.ReadLine()?.Trim() ?? "";

            if (itemId == "0" || itemId == "") return;

            Console.Write("Quantity: ");
            if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity <= 0)
            {
                Console.WriteLine("Quantity must be a positive whole number.");
                Console.ReadKey();
                return;
            }

            try
            {
                _cartService.AddToCart(userId, itemId, quantity);
                Console.WriteLine("Added to cart.");
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine("\nPress any key to go back...");
            Console.ReadKey();
        }
    
       
     
      
      
      
    }
}