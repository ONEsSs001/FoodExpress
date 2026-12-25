using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace FoodExpress.Core.Models
{
    public abstract class MenuItem
    {
		private string _itemID;

		public string ItemID
		{
			get { return _itemID; }
			set { _itemID = value; }
		}

		private string _restaurantID;

        public string RestaurantID
        {
			get { return _restaurantID; }
			set { _restaurantID = value; }
		}

		private string _type;

		public string Type
        {
			get { return _type; }
			set { _type = value; }
		}

		private string _name;

		public string Name
		{
			get { return _name; }
			set { _name = value; }
		}

		private string _category;

		public string Category
        {
			get { return _category; }
			set { _category = value; }
		}



		private decimal _price;

		public decimal Price
        {
			get { return _price; }
			set { _price = value; }
		}

		private bool _isAvailable;

		public bool IsAvailable
        {
			get { return _isAvailable; }
			set { _isAvailable = value; }
		}


        public virtual decimal GetFinalPrice()
		{
			return Price;
		}

		public abstract string Details { get; }
        public virtual string DisplayDetails()
        {
            return $"[{ItemID}] {Name} | {Category} | {GetFinalPrice():0.00} ₾ | {(IsAvailable ? "Available" : "Unavailable")}";
        }
        public override string ToString()
        {
            return $"{ItemID}|{RestaurantID}|{Type}|{Name}|{Category}|{Details}|{Price.ToString("0.00", CultureInfo.InvariantCulture)}|{IsAvailable}";
        }
    }
}
