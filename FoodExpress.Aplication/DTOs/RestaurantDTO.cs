using System;
using System.Collections.Generic;
using System.Text;

namespace FoodExpress.Aplication.DTOs
{
    public class RestaurantDTO
    {


        public string Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public bool IsOpen { get; set; }

        public override string? ToString()
        {
            return $"Restaurant: {Name}, Category: {Category}, Status: {(IsOpen ? "open" : "closed")}";
        }
    }
}
