using FoodExpress.Aplication.DTOs;
using FoodExpress.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace FoodExpress.Aplication.Services.Interfaces
{
    public interface IRestaurantService
    {
        List<RestaurantDTO> GetAll();
    }
}
