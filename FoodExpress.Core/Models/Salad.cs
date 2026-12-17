using System;
using System.Collections.Generic;
using System.Text;

namespace FoodExpress.Core.Models
{
    public class Salad : MenuItem
    {
        private string _dressing;
        public string Dressing
        {
            get { return _dressing; }
            set { _dressing = value; }
        }

        private bool _isVegan;
        public bool IsVegan
        {
            get { return _isVegan; }
            set { _isVegan = value; }
        }
        public override void DisplayDetails()
        {
            throw new NotImplementedException();
        }

        public override decimal GetFinalPrice()
        {
            throw new NotImplementedException();
        }
    }
}
