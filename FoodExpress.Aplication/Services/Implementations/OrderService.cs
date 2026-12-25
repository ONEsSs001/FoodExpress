using FoodExpress.Aplication.DTOs;
using FoodExpress.Aplication.Services.Interfaces;
using FoodExpress.Core.Interfaces;
using FoodExpress.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace FoodExpress.Aplication.Services.Implementations
{
    public class OrderService : IOrderService
    {
        private const decimal DeliveryFee = 4.00m;

        private readonly IOrderRepository _orderRepository;
        private readonly ICartRepository _cartRepository;
        private readonly IPromocodeRepository _promoCodeRepository;
        private readonly IMenuItemRepository _menuItemRepository;

        public OrderService(IOrderRepository orderRepository, ICartRepository cartRepository,
                     IMenuItemRepository menuItemRepository, IPromocodeRepository promoCodeRepository)
        {
            _orderRepository = orderRepository;
            _cartRepository = cartRepository;
            _menuItemRepository = menuItemRepository;
            _promoCodeRepository = promoCodeRepository;
        }
        public OrderDTO PlaceOrder(int userId, string address, string? promoCode = null)
        {
            // 1. მისამართის შემოწმება
            if (string.IsNullOrWhiteSpace(address))
                throw new ArgumentException("Address cannot be empty.");
            if (address.Contains('|'))
                throw new ArgumentException("Address cannot contain the '|' symbol.");

            // 2. კალათა არ უნდა იყოს ცარიელი
            var cart = _cartRepository.GetCart(userId);

            if (cart.Items.Count == 0)
                throw new InvalidOperationException("Cart is empty.");

            // 3. კერძები ისევ ხელმისაწვდომია?
            var menu = _menuItemRepository.GetAll();
            foreach (var cartItem in cart.Items)
            {
                var menuItem = menu.FirstOrDefault(m => m.ItemID == cartItem.ItemID);
                if (menuItem == null || !menuItem.IsAvailable)
                    throw new InvalidOperationException($"{cartItem.Name} is no longer available.");
            }

            // 4. პრომოკოდი (არასავალდებულო)
            decimal discount = 0;

            if (!string.IsNullOrWhiteSpace(promoCode))
            {
                var promo = _promoCodeRepository.GetAll()
                    .FirstOrDefault(p => p.Code.Equals(promoCode.Trim(), StringComparison.OrdinalIgnoreCase));

                if (promo == null)
                    throw new InvalidOperationException("Promo code not found.");

                discount = promo.CalculateDiscount(cart.TotalPrice);
            }

            // 5. ახალი ID: O901, O902...
            var orders = _orderRepository.GetAll();
            int nextNumber = orders.Any()
                ? orders.Max(o => int.Parse(o.Id.Substring(1))) + 1
                : 901;

            // 6. შეკვეთის აწყობა
            var order = new Order
            {
                Id = "O" + nextNumber,
                UserID = userId,
                CreatedAt = DateTime.Now,
                Address = address.Trim(),
                DeliveryFee = DeliveryFee,
                Discount = discount
            };

            foreach (var cartItem in cart.Items)
            {
                order.AddItem(new OrderItem
                {
                    OrderID = order.Id,
                    ItemID = cartItem.ItemID,
                    Name = cartItem.Name,
                    Quantity = cartItem.Quantity,
                    UnitPrice = cartItem.UnitPrice
                });
            }

            // 7. შენახვა და კალათის გასუფთავება
            _orderRepository.Add(order);

            cart.Clear();
            _cartRepository.Save(cart);

            return ToDto(order);
        }

        public List<OrderDTO> GetMyOrders(int userId)
        {
            return _orderRepository.GetAll()
                .Where(o => o.UserID == userId)
                .OrderByDescending(o => o.CreatedAt)
                .Select(ToDto)
                .ToList();
        }

        public void CancelOrder(int userId, string orderId)
        {
            var order = _orderRepository.GetAll()
                .FirstOrDefault(o => o.Id.Equals(orderId, StringComparison.OrdinalIgnoreCase));

            if (order == null)
                throw new InvalidOperationException("Order not found.");

            if (order.UserID != userId)
                throw new InvalidOperationException("You cannot change someone else's order.");

            order.Cancel();
            _orderRepository.Update(order);
        }

        private static OrderDTO ToDto(Order order)
        {
            return new OrderDTO
            {
                Id = order.Id,
                CreatedAt = order.CreatedAt,
                Address = order.Address,
                Items = order.Items.Select(i => new OrderItemDTO
                {
                    Name = i.Name,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    LineTotal = i.LineTotal
                }).ToList(),
                Subtotal = order.Subtotal,
                DeliveryFee = order.DeliveryFee,
                Discount = order.Discount,
                Total = order.Total,
                Status = order.Status
            };
        }
    }
}
