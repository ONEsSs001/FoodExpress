using System;
using System.Collections.Generic;
using System.Text;
using static FoodExpress.Core.Models.Enum.Enums;

namespace FoodExpress.Core.Models
{
    public class Promocode
    {
        private string _code;
        public string Code
        {
            get { return _code; }
            set { _code = value; }
        }

        private DiscountType _type;
        public DiscountType Type
        {
            get { return _type; }
            set { _type = value; }
        }

        private decimal _value;
        public decimal Value
        {
            get { return _value; }
            set { _value = value; }
        }

        private DateTime _expiresAt;
        public DateTime ExpiresAt
        {
            get { return _expiresAt; }
            set { _expiresAt = value; }
        }

        public decimal CalculateDiscount(decimal subtotal)
        {
            if (DateTime.Now > ExpiresAt)
                throw new InvalidOperationException("This promo code has expired.");

            decimal discount = Type == DiscountType.Percent
                ? subtotal * Value / 100
                : Value;

            // ფასდაკლება შეკვეთის ჯამს ვერ გადააჭარბებს
            if (discount > subtotal)
                discount = subtotal;

            return Math.Round(discount, 2);
        }
    }
}
