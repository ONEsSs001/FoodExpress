using FoodExpress.Aplication.DTOs;
using FoodExpress.Aplication.Services.Interfaces;
using FoodExpress.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace FoodExpress.Aplication.Services.Implementations
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepository;
        private readonly IMenuItemRepository _menuItemRepository;

        public CartService(ICartRepository cartRepository, IMenuItemRepository menuItemRepository)
        {
            _cartRepository = cartRepository;
            _menuItemRepository = menuItemRepository;
        }

        public void AddToCart(int userId, string itemId, int quantity)
        {
            var menuItem = _menuItemRepository.GetAll()
            .FirstOrDefault(m => m.ItemID == itemId);

            if (menuItem == null)
                throw new InvalidOperationException("Item not found.");

            var cart = _cartRepository.GetCart(userId);
            cart.AddItem(menuItem, quantity);
            _cartRepository.Save(cart);
        }

        public List<CartItemDTO> GetCartItems(int userId)
        {
            return _cartRepository.GetCart(userId).Items
           .Select(i => new CartItemDTO
           {
               ItemID = i.ItemID,
               Name = i.Name,
               Quantity = i.Quantity,
               UnitPrice = i.UnitPrice,
               LineTotal = i.LineTotal
           })
           .ToList();
        }

        public decimal GetTotal(int userId)
        {
            return _cartRepository.GetCart(userId).TotalPrice;
        }
        public void ChangeQuantity(int userId, string itemId, int quantity)
        {
            var cart = _cartRepository.GetCart(userId);
            cart.ChangeQuantity(itemId, quantity);
            _cartRepository.Save(cart);
        }

        public void RemoveItem(int userId, string itemId)
        {
            var cart = _cartRepository.GetCart(userId);
            cart.RemoveItem(itemId);
            _cartRepository.Save(cart);
        }

        public void Clear(int userId)
        {
            var cart = _cartRepository.GetCart(userId);
            cart.Clear();
            _cartRepository.Save(cart);
        }
    }
}
