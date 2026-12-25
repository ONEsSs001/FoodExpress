using System;
using System.Collections.Generic;
using System.Text;
using static FoodExpress.Core.Models.Enum.Enums;

namespace FoodExpress.Aplication.DTOs
{
    public class OrderDTO
    {
        public string Id { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string Address { get; set; } = string.Empty;
        public List<OrderItemDTO> Items { get; set; } = new();
        public decimal Subtotal { get; set; }
        public decimal DeliveryFee { get; set; }
        public decimal Discount { get; set; }
        public decimal Total { get; set; }
        public OrderStatus Status { get; set; }

        public override string ToString()
        {
            return $"{Id} | {CreatedAt:yyyy-MM-dd HH:mm} | {Address} | {Total:0.00} ₾ | {Status}";
        }
    }
}
