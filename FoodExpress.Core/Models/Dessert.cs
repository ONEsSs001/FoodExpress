using System;
using System.Collections.Generic;
using System.Text;

namespace FoodExpress.Core.Models
{
    public class Dessert : MenuItem
    {
        private string _portionSize;
        public string PortionSize
        {
            get { return _portionSize; }
            set { _portionSize = value; }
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
