using System;
using System.Collections.Generic;
using System.Text;

namespace FoodExpress.Core.Models.Enum
{
    public class Enums
    {
        public enum Gender
        {
            Male,
            Female,
            Other
        }

        public enum AvatarType
        {
            DefaultBoy,
            DefaultGirl,
            DefaultNeutral,
            Cat,
            Robot,
            Pizza
        }

        public enum OrderStatus
        {
            Created,
            Confirmed,
            Preparing,
            OnTheWay,
            Delivered,
            Cancelled
        }

        public enum PizzaSize { Small, Medium, Large }

        public enum DoughType { Thin, Thick }

        public enum DiscountType
        {
            Percent,
            Fixed
        }
    }
}
