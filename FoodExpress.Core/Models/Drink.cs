using System;
using System.Collections.Generic;
using System.Text;

namespace FoodExpress.Core.Models
{
    public class Drink : MenuItem
    {
        private int _volumeMl;
        public int VolumeMl
        {
            get { return _volumeMl; }
            set { _volumeMl = value; }
        }

        public Drink()
        {
            Type = "Drink";
        }

        public override string Details
        {
            get { return $"{VolumeMl}"; }
        }
    }
}
