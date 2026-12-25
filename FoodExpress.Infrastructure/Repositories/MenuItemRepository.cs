using FoodExpress.Core.Interfaces;
using FoodExpress.Core.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace FoodExpress.Infrastructure.Repositories
{
    public class MenuItemRepository : IMenuItemRepository
    {
        private readonly string _path = @"C:\Users\Home\source\repos\FoodExpress.UI\FoodExpress.Infrastructure\Data\MenuItem.txt";
        public List<MenuItem> GetAll()
        {
            List<MenuItem> items = [];

            foreach (var line in File.ReadAllLines(_path))
            {
               

                var p = line.Split('|');       
                var d = p[5].Split(';');   

                MenuItem item;

                switch (p[2])
                {
                    case "Pizza":
                        item = new Pizza { Size = d[0], Dough = d[1] };
                        break;
                    case "Drink":
                        item = new Drink { VolumeMl = int.Parse(d[0]) };
                        break;
                    case "Dessert":
                        item = new Dessert { PortionSize = d[0] };
                        break;
                    case "Burger":
                        item = new Burger { MeatType = d[0], HasCheese = bool.Parse(d[1]) };
                        break;
                    case "Salad":
                        item = new Salad { Dressing = d[0], IsVegan = bool.Parse(d[1]) };
                        break;
                    case "Soup":
                        item = new Soup { VolumeMl = int.Parse(d[0]), IsSpicy = bool.Parse(d[1]) };
                        break;
                    default:
                        continue;
                }

                item.ItemID = p[0];
                item.RestaurantID = p[1];
                item.Name = p[3];
                item.Category = p[4];
                item.Price = decimal.Parse(p[6], CultureInfo.InvariantCulture);
                item.IsAvailable = bool.Parse(p[7]);

                items.Add(item);
            }

            return items;
        }
    }
}
