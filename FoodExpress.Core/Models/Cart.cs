using System;
using System.Collections.Generic;
using System.Text;

namespace FoodExpress.Core.Models
{
    public class Cart
    {
        private int _userID;
        public int UserID
        {
            get { return _userID; }
            set { _userID = value; }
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

        public void AddItem(MenuItem item, int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be a positive number.");
            if (!item.IsAvailable)
                throw new InvalidOperationException("This item is not available.");

            var existing = _items.FirstOrDefault(i => i.ItemID == item.ItemID);

            if (existing != null)
                existing.Quantity += quantity;
            else
                _items.Add(new CartItem
                {
                    ItemID = item.ItemID,
                    Name = item.Name,
                    UnitPrice = item.GetFinalPrice(),
                    Quantity = quantity
                });
        }
     
        public void Clear()
        {
            _items.Clear();
        }
        public void Restore(CartItem item)
        {
            _items.Add(item);
        }

        public void ChangeQuantity(string itemId, int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be a positive number.");

            var item = _items.FirstOrDefault(i => i.ItemID.Equals(itemId, StringComparison.OrdinalIgnoreCase));

            if (item == null)
                throw new InvalidOperationException("This item is not in the cart.");

            item.Quantity = quantity;
        }

        public void RemoveItem(string itemId)
        {
            var item = _items.FirstOrDefault(i => i.ItemID.Equals(itemId, StringComparison.OrdinalIgnoreCase));

            if (item == null)
                throw new InvalidOperationException("This item is not in the cart.");

            _items.Remove(item);
        }
    }
}
