using FoodExpress.Core.Interfaces;
using FoodExpress.Core.Models;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using static FoodExpress.Core.Models.Enum.Enums;

namespace FoodExpress.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly string _ordersPath = @"C:\Users\Home\source\repos\FoodExpress.UI\FoodExpress.Infrastructure\Data\Orders.txt";
        private readonly string _itemsPath = @"C:\Users\Home\source\repos\FoodExpress.UI\FoodExpress.Infrastructure\Data\OrderItems.txt";
        private const string DateFormat = "yyyy-MM-dd HH:mm";
        public void Add(Order order)
        {
            var orders = GetAll();
            orders.Add(order);
            WriteAll(orders);
        }

        public List<Order> GetAll()
        {
            var orders = new List<Order>();
            if (!File.Exists(_ordersPath)) return orders;

            var items = ReadItems();

            foreach (var line in File.ReadAllLines(_ordersPath))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                try
                {
                    var p = line.Split('|').Select(x => x.Trim()).ToArray();

                    var order = new Order
                    {
                        Id = p[0],
                        UserID = int.Parse(p[1]),
                        CreatedAt = DateTime.ParseExact(p[2], DateFormat, CultureInfo.InvariantCulture),
                        Address = p[3],
                        DeliveryFee = ParseMoney(p[5]),
                        Discount = ParseMoney(p[6])
                    };

                    foreach (var item in items.Where(i => i.OrderID == order.Id))
                        order.AddItem(item);

                    order.RestoreStatus(Enum.Parse<OrderStatus>(p[8]));
                    orders.Add(order);
                }
                catch (Exception ex) when (ex is FormatException or IndexOutOfRangeException or ArgumentException)
                {
                    Console.WriteLine($"Corrupted order skipped: {line}");
                }
            }

            return orders;
        }

        public void Update(Order order)
        {
            var orders = GetAll();
            int index = orders.FindIndex(o => o.Id == order.Id);

            if (index == -1)
                throw new InvalidOperationException("Order not found.");

            orders[index] = order;
            WriteAll(orders);
        }
        private List<OrderItem> ReadItems()
        {
            var items = new List<OrderItem>();
            if (!File.Exists(_itemsPath)) return items;

            foreach (var line in File.ReadAllLines(_itemsPath))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                try
                {
                    var p = line.Split('|').Select(x => x.Trim()).ToArray();

                    items.Add(new OrderItem
                    {
                        OrderID = p[0],
                        ItemID = p[1],
                        Name = p[2],
                        Quantity = int.Parse(p[3]),
                        UnitPrice = ParseMoney(p[4])
                    });
                }
                catch (Exception ex) when (ex is FormatException or IndexOutOfRangeException)
                {
                    Console.WriteLine($"Corrupted order item skipped: {line}");
                }
            }

            return items;
        }
        private void WriteAll(List<Order> orders)
        {
            Console.WriteLine($"Writing to: {_ordersPath}");
            Console.ReadKey();
            var orderLines = orders.Select(o =>
                $"{o.Id}|{o.UserID}|{o.CreatedAt.ToString(DateFormat, CultureInfo.InvariantCulture)}|{o.Address}|" +
                $"{Money(o.Subtotal)}|{Money(o.DeliveryFee)}|{Money(o.Discount)}|{Money(o.Total)}|{o.Status}");

            var itemLines = orders.SelectMany(o => o.Items).Select(i =>
                $"{i.OrderID}|{i.ItemID}|{i.Name}|{i.Quantity}|{Money(i.UnitPrice)}|{Money(i.LineTotal)}");

            File.WriteAllLines(_ordersPath, orderLines);
            File.WriteAllLines(_itemsPath, itemLines);
        }

        private static string Money(decimal value)
        {
            return value.ToString("0.00", CultureInfo.InvariantCulture) + " ₾";
        }

        private static decimal ParseMoney(string text)
        {
            return decimal.Parse(text.Replace("₾", "").Trim(), CultureInfo.InvariantCulture);
        }
    }
}
