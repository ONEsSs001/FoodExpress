using FoodExpress.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace FoodExpress.Core.Interfaces
{
    public interface IRestaurantRepository
    {
        List<Restaurant> GetAllRestaurants();
    }
}
