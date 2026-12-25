using System;
using System.Collections.Generic;
using System.Text;

namespace FoodExpress.Core.Models
{
    public class Burger : MenuItem
    {
        private string _meatType;
        public string MeatType
        {
            get { return _meatType; }
            set { _meatType = value; }
        }

        private bool _hasCheese;
        public bool HasCheese
        {
            get { return _hasCheese; }
            set { _hasCheese = value; }
        }

        public Burger()
        {
            Type = "Burger";
        }

        public override string Details
        {
            get { return $"{MeatType};{HasCheese}"; }
        }
    }
}
