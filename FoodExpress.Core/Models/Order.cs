using System;
using System.Collections.Generic;
using System.Text;
using static FoodExpress.Core.Models.Enum.Enums;

namespace FoodExpress.Core.Models
{
    public class Order
    {
        private string _id;
        public string Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private int _customerId;
        public int CustomerId
        {
            get { return _customerId; }
            set { _customerId = value; }
        }

        private DateTime _createdAt;
        public DateTime CreatedAt
        {
            get { return _createdAt; }
            set { _createdAt = value; }
        }

        private string _address;
        public string Address
        {
            get { return _address; }
            set { _address = value; }
        }

        private List<OrderItem> _items = new List<OrderItem>();
        public IReadOnlyList<OrderItem> Items
        {
            get { return _items.AsReadOnly(); }
        }

        public decimal Subtotal
        {
            get { return _items.Sum(i => i.LineTotal); }
        }

        private decimal _deliveryFee;
        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            set { _deliveryFee = value; }
        }

        private decimal _discount;
        public decimal Discount
        {
            get { return _discount; }
            set { _discount = value; }
        }

        public decimal Total
        {
            get { return Subtotal + DeliveryFee - Discount; }
        }

        private OrderStatus _status;
        public OrderStatus Status
        {
            get { return _status; }
            private set { _status = value; }
        }
    }
}
