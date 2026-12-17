using FoodExpress.Core.Interfaces;
using FoodExpress.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace FoodExpress.Infrastructure.Repositories
{
    public class RestaurantRepository : IRestaurantRepository
    {
        private readonly string _path = @"C:\Users\Home\source\repos\FoodExpress.UI\FoodExpress.Infrastructure\Data\Restaurant.txt";
       public List<Restaurant> GetAllRestaurants()
        {
            List<Restaurant> restaurants = [];

            foreach (var line in File.ReadAllLines(_path))
            {
                var p = line.Split('|');

                Restaurant restaurant = new Restaurant();

                restaurant.Id = p[0];
                restaurant.Name = p[1];
                restaurant.Category = p[2];
                restaurant.IsOpen = bool.Parse(p[3]);

                restaurants.Add(restaurant);

                

            }

            return restaurants;
        }
    }
}
