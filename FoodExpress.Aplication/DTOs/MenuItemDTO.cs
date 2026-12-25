using System;
using System.Collections.Generic;
using System.Text;

namespace FoodExpress.Aplication.DTOs
{
    public class MenuItemDTO
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public bool IsAvailable { get; set; }
        public string Details { get; set; } = string.Empty;

        public override string ToString()
        {
            return Details;
        }
    }
}
