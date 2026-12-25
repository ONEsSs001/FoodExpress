using System;
using System.Collections.Generic;
using System.Text;

namespace FoodExpress.Core.Models
{
    public class OrderItem
    {
        private string _orderID;
        public string OrderID
        {
            get { return _orderID; }
            set { _orderID = value; }
        }

        private string _itemID;
        public string ItemID
        {
            get { return _itemID; }
            set { _itemID = value; }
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
