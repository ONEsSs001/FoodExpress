using FoodExpress.Aplication.Services.Implementations;
using FoodExpress.Aplication.Services.Interfaces;
using FoodExpress.Core.Models;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace FoodExpress.UI.Menus
{


    internal class MainMenu
    {
        private readonly IUserService _userService;

        // ადმინად რეგისტრაციისთვის საჭირო საიდუმლო კოდი.
        // რეალურ პროექტში გადაიტანე appsettings-ში / გარემოს ცვლადში.
        private const string AdminAccessCode = "ADMIN-2026";

        public MainMenu(IUserService userService)
        {
            _userService = userService;
        }

        public void ShowMenu()
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("Welcome to the Cinema Application!");
                Console.WriteLine("Please select an option:");
                Console.WriteLine("1. Register");
                Console.WriteLine("2. Login");
                Console.WriteLine("3. Verify");
                Console.WriteLine("0. Exit");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        RegisterUser();
                        break;
                    case "2":
                        Console.WriteLine("Login selected.");
                        break;
                    case "3":
                        Console.WriteLine("Verification selected.");
                        break;
                    case "0":
                        Console.WriteLine("Exiting the application. Goodbye!");
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }

        // ---------- რეგისტრაცია: ჯერ როლის არჩევა ----------

        private void RegisterUser()
        {
            bool back = false;

            while (!back)
            {
                Console.WriteLine();
                Console.WriteLine("Register as:");
                Console.WriteLine("1. Register as User");
                Console.WriteLine("2. Register as Admin");
                Console.WriteLine("0. Back");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        RegisterAsCustomer();
                        back = true;
                        break;
                    case "2":
                        RegisterAsAdmin();
                        back = true;
                        break;
                    case "0":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }



        private void RegisterAsCustomer()
        {
            
            Customer customer = new();
            Console.WriteLine("Enter user name");
            customer.Username = Console.ReadLine();
            Console.WriteLine("Enter user password");
          
            customer.Password = BCrypt.Net.BCrypt.HashPassword(Console.ReadLine());
            Console.WriteLine("Enter user email");
            customer.Email = Console.ReadLine();
           
            customer.IsActive = true;
            string code = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();

            customer.VerificationCode = code;
            customer.IsVerified = false;
          
            customer.Role = UserRole.Customer;

           

            _userService.Registration(customer);
        }

        private void RegisterAsAdmin()
        {
           
        }

       
        }
    }
