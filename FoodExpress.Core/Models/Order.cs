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

        private int _userID;
        public int UserID
        {
            get { return _userID; }
            set { _userID = value; }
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

        private OrderStatus _status = OrderStatus.Created;
        public OrderStatus Status
        {
            get { return _status; }
            private set { _status = value; }
        }

        public void AddItem(OrderItem item)
        {
            _items.Add(item);
        }
        public void RestoreStatus(OrderStatus status)
        {
            Status = status;
        }
        public void Confirm() => ChangeStatus(OrderStatus.Created, OrderStatus.Confirmed);
        public void StartPreparing() => ChangeStatus(OrderStatus.Confirmed, OrderStatus.Preparing);
        public void SendForDelivery() => ChangeStatus(OrderStatus.Preparing, OrderStatus.OnTheWay);
        public void CompleteDelivery() => ChangeStatus(OrderStatus.OnTheWay, OrderStatus.Delivered);

        public void Cancel()
        {
            if (Status != OrderStatus.Created && Status != OrderStatus.Confirmed)
                throw new InvalidOperationException("Order can be cancelled only when Created or Confirmed.");

            Status = OrderStatus.Cancelled;
        }

        private void ChangeStatus(OrderStatus from, OrderStatus to)
        {
            if (Status != from)
                throw new InvalidOperationException($"Cannot change status from {Status} to {to}.");

            Status = to;
        }
    }
}
