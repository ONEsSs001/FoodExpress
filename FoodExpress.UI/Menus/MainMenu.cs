using FoodExpress.Aplication.Services.Implementations;
using FoodExpress.Aplication.Services.Interfaces;
using FoodExpress.Core.Models;
using FoodExpress.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using static FoodExpress.Core.Models.Enum.Enums;

namespace FoodExpress.UI.Menus
{


    public class MainMenu
    {
        private readonly IUserService _userService;
        private readonly LogRepository _logRepository;
        private readonly CustomerMenu _customerMenu;
        public MainMenu(IUserService userService, LogRepository logRepository, CustomerMenu customerMenu)
        {
            _userService = userService;
            _logRepository = logRepository;
            _customerMenu = customerMenu;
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
                        Console.Clear();
                        break;
                    case "2":
                        LoginUser();

                     
                        break;
                    case "3":
                        VerifyUser();
                        Console.Clear();

                        break;
                    case "0":
                     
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

        private Gender ReadGender()
        {
            while (true)
            {
                Console.WriteLine("Choose gender:");
                Console.WriteLine("1. Male");
                Console.WriteLine("2. Female");
                Console.WriteLine("3. Other");

                switch (Console.ReadLine())
                {
                    case "1": return Gender.Male;
                    case "2": return Gender.Female;
                    case "3": return Gender.Other;
                    default:
                        Console.WriteLine("Invalid choice. Try again.\n");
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

            customer.Gender = ReadGender();

            customer.Role = UserRole.Customer;
      
            _userService.Registration(customer);
        }

        private void RegisterAsAdmin()
        {
            Customer customer = new();
            Console.WriteLine("Enter user name");
            customer.Username = Console.ReadLine();
            Console.WriteLine("Enter user password");

            customer.Password = BCrypt.Net.BCrypt.HashPassword(Console.ReadLine());
            Console.WriteLine("Enter user email");
            customer.Email = Console.ReadLine();

           
            customer.Role = UserRole.Admin;



            _userService.Registration(customer);
        }


        private void LoginUser()
        {
            Console.WriteLine("Enter user email");
            string email = Console.ReadLine();
            Console.WriteLine("Enter user password");
            string password = Console.ReadLine();
            _userService.LogIn(email, password);

            _logRepository.Log($"User {email} logged in.");

            var user = _userService.FindUserByEmail(email);

            if (user is Customer customer && BCrypt.Net.BCrypt.Verify(password, user.Password))
            {
                _customerMenu.ShowCustomerMenu(customer);
            }
            else
            {
                
            }
        }


        private void VerifyUser()
        {
            Console.WriteLine("Enter email");
            string email = Console.ReadLine();
            Console.WriteLine("Enter verification code");
            string code = Console.ReadLine();

            var user = _userService.FindUserByEmail(email);

            if (user.VerificationCode == code)
            {
                user.IsVerified = true;
                _userService.UpdateUser(user);
                Console.WriteLine("User verified successfully");
                _logRepository.Log($"User {email} verified successfully.");
            }
            else
            {
                Console.WriteLine("Invalid verification code");
                _logRepository.Log($"User {email} Invalid verification code {code}");
            }
         
        }
    }
    }
