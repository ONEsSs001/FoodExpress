using FoodExpress.Aplication.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace FoodExpress.Aplication.Services.Interfaces
{
    public interface ICartService
    {
        void AddToCart(int userId, string itemId, int quantity);
        List<CartItemDTO> GetCartItems(int userId);
        decimal GetTotal(int userId);
        void ChangeQuantity(int userId, string itemId, int quantity);
        void RemoveItem(int userId, string itemId);
        void Clear(int userId);
    }
}
