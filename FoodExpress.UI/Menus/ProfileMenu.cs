using FoodExpress.Aplication.Services.Interfaces;
using FoodExpress.Core.Models;
using FoodExpress.UI.Helpers;
using Spectre.Console;
using Spectre.Console.Rendering;
using System;
using System.Collections.Generic;
using System.Text;
using static FoodExpress.Core.Models.Enum.Enums;
using static FoodExpress.UI.Helpers.AvatarDrawer;

namespace FoodExpress.UI.Menus
{
    public class ProfileMenu
    {
        private readonly ICartService _cartService;
        private readonly IOrderService _orderService;
        private readonly IUserService _userService;

        public ProfileMenu(ICartService cartService, IOrderService orderService, IUserService userService)
        {
            _cartService = cartService;
            _orderService = orderService;
            _userService = userService;
        }

        // აქ გადაიტანე CustomerMenu-იდან ეს ექვსი მეთოდი უცვლელად:
        public void ShowProfileMenu(Customer customer)
        {
            while (true)
            {
                Console.Clear();

                // 1. არჩევანის კონტური (ზემოთ)
                var choicePanel = new Panel(new Markup(
"[bold]1[/] Account info\n" +
"[bold]2[/] My cart\n" +
"[bold]3[/] My orders\n" +
"[bold]4[/] Order history\n" +
"[bold]0[/] Back"))
                    .Header("Choose")
                    .Border(BoxBorder.Rounded)
                    .Expand();

                // 2. პროფილის კონტური
                var profilePanel = new Panel(new Rows(
         AvatarDrawer.GetCanvas(customer.ProfilePicture),
         new Markup(""),
         new Markup($"[bold]{Markup.Escape(customer.Username)}[/]"),
         new Markup(Markup.Escape(customer.Email)),
         new Markup(""),
         new Markup("[bold]5[/] Change username"),
         new Markup("[bold]6[/] Change avatar"),
         new Markup("[bold]7[/] [red]Delete account[/]")))
     .Header("Profile")
     .Border(BoxBorder.Rounded)
     .Padding(2, 1);

                // 3. კალათის კონტური (ჯერ ცარიელი)
                var cartPanel = BuildCartPanel(customer.Id);

                // ორი კონტური გვერდიგვერდ
                var grid = new Grid();
                grid.AddColumn();
                grid.AddColumn();
                grid.AddRow(profilePanel, cartPanel);

                AnsiConsole.Write(choicePanel);
                AnsiConsole.Write(grid);

                switch (Console.ReadLine())
                {
                    case "1": ShowAccountInfo(customer); break;
                    case "2": ShowCartMenu(customer.Id); break;
                    case "3": ShowOrders(customer.Id, true); break;
                    case "4": ShowOrders(customer.Id, false); break;
                    case "5": ChangeUsername(customer); break;
                    case "6": ChangeAvatar(customer);  break;  
                    case "7": break;
                    case "0": return;
                    default:
                        Console.WriteLine("Invalid choice.");
                        Console.ReadKey();
                        break;
                }
            }
        }
        private void ShowAccountInfo(Customer customer)
        {
            Console.Clear();
            Console.WriteLine("=== Account info ===\n");
            Console.WriteLine($"Username: {customer.Username}");
            Console.WriteLine($"Email:    {customer.Email}");
            Console.WriteLine($"Gender:   {customer.Gender}");

            Console.WriteLine("\nPress any key to go back...");
            Console.ReadKey();
        }
        private Panel BuildCartPanel(int userId)
        {
            var items = _cartService.GetCartItems(userId);

            IRenderable content;

            if (items.Count == 0)
            {
                content = new Markup("[grey]Cart is empty[/]");
            }
            else
            {
                var table = new Table().Border(TableBorder.Rounded);
                table.AddColumn("ID");
                table.AddColumn("Item");
                table.AddColumn("Qty");
                table.AddColumn("Total");

                foreach (var item in items)
                {
                    table.AddRow(
                        Markup.Escape(item.ItemID),
                        Markup.Escape(item.Name),
                        item.Quantity.ToString(),
                        $"{item.LineTotal:0.00} ₾");
                }

                content = new Rows(
                    table,
                    new Markup(""),
                    new Markup($"[bold]Total: {_cartService.GetTotal(userId):0.00} ₾[/]"));
            }

            return new Panel(content)
                .Header("Cart")
                .Border(BoxBorder.Rounded)
                .Padding(2, 1);
        }

        private void ShowCartMenu(int userId)
        {
            while (true)
            {
                Console.Clear();
                AnsiConsole.Write(BuildCartPanel(userId));

                Console.WriteLine();
                Console.WriteLine("  1. Change quantity");
                Console.WriteLine("  2. Remove item");
                Console.WriteLine("  3. Clear cart");
                Console.WriteLine("  4. Place order");
                Console.WriteLine("  0. Back");

                string choice = Console.ReadLine()?.Trim() ?? "";

                if (choice == "0") return;

                try
                {
                    switch (choice)
                    {
                        case "1":
                            Console.Write("Item ID: ");
                            string changeId = Console.ReadLine()?.Trim() ?? "";

                            Console.Write("New quantity: ");
                            if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity <= 0)
                                throw new ArgumentException("Quantity must be a positive whole number.");

                            _cartService.ChangeQuantity(userId, changeId, quantity);
                            Console.WriteLine("Quantity updated.");
                            break;

                        case "2":
                            Console.Write("Item ID: ");
                            _cartService.RemoveItem(userId, Console.ReadLine()?.Trim() ?? "");
                            Console.WriteLine("Item removed.");
                            break;

                        case "3":
                            Console.Write("Clear the whole cart? (y/n): ");
                            if (Console.ReadLine()?.Trim().ToLower() == "y")
                            {
                                _cartService.Clear(userId);
                                Console.WriteLine("Cart cleared.");
                            }
                            break;

                        case "4":
                            PlaceOrder(userId);
                            continue;

                        default:
                            Console.WriteLine("Invalid choice.");
                            break;
                    }
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    Console.WriteLine(ex.Message);
                }

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
        }
        private void PlaceOrder(int userId)
        {
            Console.Clear();
            var items = _cartService.GetCartItems(userId);

            if (items.Count == 0)
            {
                Console.WriteLine("Your cart is empty.");
                Console.ReadKey();
                return;
            }

            foreach (var item in items)
                Console.WriteLine(item);

            Console.WriteLine($"\nSubtotal: {_cartService.GetTotal(userId):0.00} ₾ (delivery fee will be added)");

            Console.Write("\nDelivery address (or 0 to cancel): ");
            string address = Console.ReadLine()?.Trim() ?? "";
            if (address == "0") return;

            Console.Write("Promo code (or press Enter to skip): ");
            string promo = Console.ReadLine()?.Trim() ?? "";
            Console.Write("Confirm order? (y/n): ");


            if (Console.ReadLine()?.Trim().ToLower() != "y")
            {
                Console.WriteLine("Order was not placed.");
                Console.ReadKey();
                return;
            }

            try
            {
                var order = _orderService.PlaceOrder(userId, address, promo);

                Console.WriteLine($"\nOrder {order.Id} created.");
                Console.WriteLine($"Subtotal: {order.Subtotal:0.00} ₾");
                Console.WriteLine($"Delivery: {order.DeliveryFee:0.00} ₾");
                Console.WriteLine($"Discount: {order.Discount:0.00} ₾");
                Console.WriteLine($"Total:    {order.Total:0.00} ₾");
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine("\nPress any key to go back...");
            Console.ReadKey();
        }
        private void ShowOrders(int userId, bool active)
        {
            while (true)
            {
                Console.Clear();

                var orders = _orderService.GetMyOrders(userId)
                    .Where(o => active
                        ? o.Status != OrderStatus.Delivered && o.Status != OrderStatus.Cancelled
                        : o.Status == OrderStatus.Delivered || o.Status == OrderStatus.Cancelled)
                    .ToList();

                var table = new Table().Border(TableBorder.Rounded)
                    .Title(active ? "My orders" : "Order history");
                table.AddColumn("ID");
                table.AddColumn("Date");
                table.AddColumn("Address");
                table.AddColumn("Total");
                table.AddColumn("Status");

                foreach (var o in orders)
                {
                    table.AddRow(
                        Markup.Escape(o.Id),
                        o.CreatedAt.ToString("yyyy-MM-dd HH:mm"),
                        Markup.Escape(o.Address),
                        $"{o.Total:0.00} ₾",
                        o.Status.ToString());
                }

                if (orders.Count == 0)
                    Console.WriteLine("No orders.");
                else
                    AnsiConsole.Write(table);

                if (!active)
                {
                    Console.WriteLine("\nPress any key to go back...");
                    Console.ReadKey();
                    return;
                }

                Console.Write("\nEnter order ID to cancel (or 0 to go back): ");
                string id = Console.ReadLine()?.Trim() ?? "";
                if (id == "0" || id == "") return;

                try
                {
                    _orderService.CancelOrder(userId, id);
                    Console.WriteLine("Order cancelled.");
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    Console.WriteLine(ex.Message);
                }

                Console.ReadKey();
            }


        }

        public void ChangeUsername(Customer customer)
        {
            Console.Clear();
            Console.WriteLine($"Current username: {customer.Username}");
            Console.Write("Enter new username (or 0 to cancel): ");
            string? username = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(username) || username == "0")
                return;

            customer.Username = username;
            _userService.UpdateUser(customer);

            Console.WriteLine("Username changed.");
            Console.ReadKey();
        }

        public void ChangeAvatar(Customer customer)
        {
            Console.Clear();
            Console.WriteLine($"Current Avatar: {AvatarDrawer.GetCanvas(customer.ProfilePicture)}");
            Console.WriteLine("Coose new awatar");


            Console.WriteLine("2. Pizza");
            Console.WriteLine("2. Robot");
            var choose =  Console.ReadLine();
            

            if (choose == "0")
            {
                return;

                
            }

            switch (choose)
            {
                case "2":
                    customer.ProfilePicture = AvatarType.Pizza; 
                    _userService.UpdateUser(customer);
                    break;
                case "3":
                     customer.ProfilePicture = AvatarType.Robot;
                    _userService.UpdateUser(customer);
                    break;

            }
           

            Console.WriteLine("Avatar changed.");
            Console.ReadKey();
        }

    }
}
