using System;
using System.Collections.Generic;
using System.Text;

namespace FoodExpress.Aplication.DTOs
{
    public class CartItemDTO
    {
        public string ItemID { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }

        public override string ToString()
        {
            return $"[{ItemID}] {Name}: {Quantity} x {UnitPrice:0.00} = {LineTotal:0.00} ₾";
        }
    }
}
