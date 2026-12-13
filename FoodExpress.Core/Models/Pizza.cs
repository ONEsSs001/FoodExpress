using System;
using System.Collections.Generic;
using System.Text;

namespace FoodExpress.Core.Models
{
    public class Pizza : MenuItem
    {
        private string _size;

        public string Size
        {
            get { return _size; }
            set { _size = value; }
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
