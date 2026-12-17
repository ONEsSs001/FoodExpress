using FoodExpress.Aplication.DTOs;
using FoodExpress.Aplication.Services.Interfaces;
using FoodExpress.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace FoodExpress.UI.Menus
{

    public class CustomerMenu
    {
        private readonly IRestaurantService _restaurantService;
        public CustomerMenu(IRestaurantService restaurantService)
        {
            _restaurantService = restaurantService;
        }

        public void ShowCustomerMenu()
        {
            bool running = true;

            while (running)
            {
                
                Console.WriteLine();
                Console.WriteLine("=== Customer Menu ===");
                Console.WriteLine("1. View Restaurants");
                Console.WriteLine("2.My Cart");
                Console.WriteLine("3. My orders");
                Console.WriteLine("0. Logout");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ViewRestaurants();
                        break;
                    case "2":
                        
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




        public void ViewRestaurants()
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

                ShowRestaurantMenu(all[choice - 1]);
            }
        }

        private void ShowRestaurantMenu(RestaurantDTO restaurant)
        {
            Console.Clear();
            Console.WriteLine($"=== {restaurant.Name} ===");

            // აქ მოგვიანებით გამოიტან კერძებს restaurant.Id-ის მიხედვით

            Console.WriteLine("\nPress any key to go back...");
            Console.ReadKey();
        }

    }
}