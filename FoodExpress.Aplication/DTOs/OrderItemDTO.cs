using System;
using System.Collections.Generic;
using System.Text;

namespace FoodExpress.Aplication.DTOs
{
    public class OrderItemDTO
    {
        public string Name { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
    }
}
