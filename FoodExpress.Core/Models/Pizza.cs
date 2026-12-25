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

        private string _dough;
        public string Dough
        {
            get { return _dough; }
            set { _dough = value; }
        }

        public Pizza()
        {
            Type = "Pizza";
        }

        public override string Details
        {
            get { return $"{Size};{Dough}"; }
        }
    }
}
