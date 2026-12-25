using FoodExpress.Aplication.DTOs;
using FoodExpress.Aplication.Services.Interfaces;
using FoodExpress.Core.Interfaces;
using FoodExpress.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace FoodExpress.Aplication.Services.Implementations
{
    public class RestaurantService : IRestaurantService
    {
        private readonly IRestaurantRepository _restaurantRepository;

        public RestaurantService(IRestaurantRepository restaurantRepository)
        {
            _restaurantRepository = restaurantRepository;
        }


        public List<RestaurantDTO> GetAll()
        {
            return _restaurantRepository.GetAllRestaurants()
                .Select(r => new RestaurantDTO
                {
                    Id = r.Id,
                    Name = r.Name,
                    Category = r.Category,
                    IsOpen = r.IsOpen
                })
                .ToList();
        }
    }
}
