using System;
using System.Collections.Generic;
using System.Text;

namespace FoodExpress.Core.Models
{
    public class Soup : MenuItem
    {
        private int _volumeMl;
        public int VolumeMl
        {
            get { return _volumeMl; }
            set { _volumeMl = value; }
        }

        private bool _isSpicy;
        public bool IsSpicy
        {
            get { return _isSpicy; }
            set { _isSpicy = value; }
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
