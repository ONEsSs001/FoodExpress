using FoodExpress.Aplication.DTOs;
using FoodExpress.Aplication.Services.Interfaces;
using FoodExpress.Core.Interfaces;
using FoodExpress.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace FoodExpress.Aplication.Services.Implementations
{
    public class MenuItemService : IMenuItemService    {
        private readonly IMenuItemRepository _menuItemRepository;

        public MenuItemService(IMenuItemRepository menuItem)
        {
            _menuItemRepository = menuItem;
        }

        public List<string> GetCategories(string restaurantId)
        {
            return _menuItemRepository.GetAll()
                .Where(m => m.RestaurantID == restaurantId)
                .Select(m => m.Category)
                .Distinct()
                .ToList();
        }

        public List<MenuItemDTO> GetByCategory(string restaurantId, string category)
        {
            return _menuItemRepository.GetAll()
                .Where(m => m.RestaurantID == restaurantId && m.Category == category)
                .Select(m => new MenuItemDTO
                {
                    Id = m.ItemID,
                    Name = m.Name,
                    Price = m.GetFinalPrice(),
                    IsAvailable = m.IsAvailable,
                    Details = m.DisplayDetails()
                })
                .ToList();
        }
    }
}
