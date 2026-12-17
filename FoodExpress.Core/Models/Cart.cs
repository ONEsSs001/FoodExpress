using System;
using System.Collections.Generic;
using System.Text;

namespace FoodExpress.Core.Models
{
    public class Cart
    {
        private int _customerId;
        public int CustomerId
        {
            get { return _customerId; }
            set { _customerId = value; }
        }

        private List<CartItem> _items = new List<CartItem>();
        public IReadOnlyList<CartItem> Items
        {
            get { return _items.AsReadOnly(); }
        }

        public decimal TotalPrice
        {
            get { return _items.Sum(i => i.LineTotal); }
        }
    }
}
