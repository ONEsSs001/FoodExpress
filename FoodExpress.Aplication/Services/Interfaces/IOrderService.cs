using FoodExpress.Aplication.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace FoodExpress.Aplication.Services.Interfaces
{
    public interface IOrderService
    {
        OrderDTO PlaceOrder(int userId, string address, string? promoCode = null);
        List<OrderDTO> GetMyOrders(int userId);
        void CancelOrder(int userId, string orderId);
    }
}
