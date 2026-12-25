using FoodExpress.Core.Interfaces;
using FoodExpress.Core.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace FoodExpress.Infrastructure.Repositories
{
    public class CartRepository : ICartRepository
    {

        private readonly string _path = @"C:\Users\Home\source\repos\FoodExpress.UI\FoodExpress.Infrastructure\Data\Cart.txt";
        public Cart GetCart(int userId)
        {
            var cart = new Cart { UserID = userId };


            foreach (var line in File.ReadAllLines(_path))
            {


                var p = line.Split('|').Select(x => x.Trim()).ToArray();



                cart.Restore(new CartItem
                {
                    ItemID = p[1],
                    Name = p[2],
                    Quantity = int.Parse(p[3]),
                    UnitPrice = decimal.Parse(p[4], CultureInfo.InvariantCulture)
                });
            }
            return cart;
        }

        public void Save(Cart cart)
        {

            var lines = new List<string>();

  
            if (File.Exists(_path))
            {
                foreach (var line in File.ReadAllLines(_path))
                {
                    

                    if (int.Parse(line.Split('|')[0].Trim()) != cart.UserID)
                        lines.Add(line);
                }
            }

            foreach (var item in cart.Items)
            {
                lines.Add($"{cart.UserID}|{item.ItemID}|{item.Name}|{item.Quantity}|{item.UnitPrice.ToString("0.00", CultureInfo.InvariantCulture)}");
            }

            File.WriteAllLines(_path, lines);
        }
    }
}

