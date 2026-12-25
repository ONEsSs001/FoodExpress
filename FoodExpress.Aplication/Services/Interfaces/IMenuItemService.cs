using FoodExpress.Aplication.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace FoodExpress.Aplication.Services.Interfaces
{
    public interface IMenuItemService
    {
        List<string> GetCategories(string restaurantId);
        List<MenuItemDTO> GetByCategory(string restaurantId, string category);
    }
}
