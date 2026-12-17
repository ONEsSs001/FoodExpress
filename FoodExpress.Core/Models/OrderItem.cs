using System;
using System.Collections.Generic;
using System.Text;

namespace FoodExpress.Core.Models
{
    public class OrderItem
    {
        private string _orderId;
        public string OrderId
        {
            get { return _orderId; }
            set { _orderId = value; }
        }

        private string _menuItemId;
        public string MenuItemId
        {
            get { return _menuItemId; }
            set { _menuItemId = value; }
        }

        private string _name;
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        private int _quantity;
        public int Quantity
        {
            get { return _quantity; }
            set { _quantity = value; }
        }

        private decimal _unitPrice;
        public decimal UnitPrice
        {
            get { return _unitPrice; }
            set { _unitPrice = value; }
        }

        public decimal LineTotal
        {
            get { return UnitPrice * Quantity; }
        }
    }
}
