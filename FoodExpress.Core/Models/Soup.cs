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

        public Soup()
        {
            Type = "Soup";
        }

        public override string Details
        {
            get { return $"{VolumeMl};{IsSpicy}"; }
        }
    }
}
